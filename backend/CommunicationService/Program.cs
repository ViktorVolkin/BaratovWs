using CommunicationService.Consumers;
using CommunicationService.Infrastructure.Data.Migrations;
using CommunicationService.Infrastructure.Data;
using MassTransit;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using CommunicationService.Infrastructure.Filters;
using System.Text.Json;
using Contracts;
using Contracts.Constants;
using CommunicationService.Application.Services.Chats;
using Microsoft.AspNetCore.SignalR;
using CommunicationService.Infrastructure.SignalR;
using CommunicationService.Application.Hubs;


var builder = WebApplication.CreateBuilder(args);

var AppConf = new AppConfig();

builder.Services.AddSingleton(AppConf);


var publicKeyPem = AppConf.PublicKey;

var rsa = RSA.Create();
rsa.ImportFromPem(publicKeyPem);
var rsaKey = new RsaSecurityKey(rsa);

builder.Services.AddSignalR();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = rsaKey,
            ValidateIssuer = true,
            ValidIssuer = "UsersService",
            ValidateAudience = false,
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                // 👇 МАКСИМАЛЬНОЕ ЛОГИРОВАНИЕ
                var cookieToken = context.Request.Cookies["short_lived_token"];
                var queryToken = context.Request.Query["access_token"].FirstOrDefault();
                var hasCookieHeader = context.Request.Headers.ContainsKey("Cookie");

                Console.WriteLine($"[🔐 SignalR Auth Debug]");
                Console.WriteLine($"  Path: {context.Request.Path}");
                Console.WriteLine($"  Has Cookie header: {hasCookieHeader}");
                Console.WriteLine($"  Cookie token present: {!string.IsNullOrEmpty(cookieToken)}");
                Console.WriteLine($"  Query token present: {!string.IsNullOrEmpty(queryToken)}");
                Console.WriteLine($"  Origin: {context.Request.Headers.Origin}");

                var token = cookieToken;
                if (string.IsNullOrEmpty(token) && !string.IsNullOrEmpty(queryToken) && context.Request.Path.StartsWithSegments("/chat-hub"))
                {
                    token = queryToken;
                    Console.WriteLine($"  👉 Using token from query param");
                }

                context.Token = token;
                return Task.CompletedTask;
            },

            OnChallenge = async context =>
            {
                Console.WriteLine($"[🔐 SignalR Auth Challenge] {context.Error}, {context.ErrorDescription}");
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                var result = JsonSerializer.Serialize(new OutputDTO(false, ErrorCodes.UNAUTHORIZED), jsonOptions);
                await context.Response.WriteAsync(result);
            },

            OnAuthenticationFailed = context =>
            {
                Console.WriteLine($"[🔐 SignalR Auth Failed] {context.Exception.Message}");
                return Task.CompletedTask;
            },
            OnTokenValidated = context =>
            {
                var userId = context.Principal?.FindFirst("id")?.Value;
                Console.WriteLine($"[🔐 SignalR Token Validated] UserId: {userId ?? "NULL"}");
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddSingleton<IUserIdProvider, CustomUserIdProvider>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(AppConf.ConnectionString));


builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173", "http://localhost:5143")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});


builder.Services.AddMassTransit(x =>
{

    x.AddConsumer<UserCreatedConsumer>();
    x.AddConsumer<UserUpdatedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("rabbitmq", h =>
        {
            h.Username("user");
            h.Password("password");
        });

        cfg.ConfigureEndpoints(context);
    });
});


builder.Services.AddScoped<IChats, Chats>();

builder.Services.AddOpenApi();

builder.Services.AddControllers(options =>
{
    options.Filters.Add<Validate>();
}).AddJsonOptions(opt => { opt.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase; });

var app = builder.Build();

app.UseCors("FrontendPolicy");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers().RequireAuthorization();
app.MapHub<ChatHub>("/chat-hub").RequireAuthorization();

app.Migrate();

app.Run();
