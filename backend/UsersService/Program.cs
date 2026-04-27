using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using UsersService.Infrastructure.Data;
using UsersService.Infrastructure.Data.Migrations;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using UsersService.Application.Services;
using UsersService.Infrastructure.Filters;
using System.Text.Json;
using UsersService.Infrastructure.Auth;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using MassTransit;
using Contracts;
using Contracts.Constants;



DotNetEnv.Env.Load();


var builder = WebApplication.CreateBuilder(args);

var AppConf = new AppConfig();
builder.Services.AddSingleton<JwtKeyProvider>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddSingleton(AppConf);

Cloudinary cloud = new(AppConf.CloudinaryURL);
cloud.Api.Secure = true;
builder.Services.AddSingleton(cloud);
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

var publicKeyPem = AppConf.PublicKey;
if (string.IsNullOrEmpty(publicKeyPem)) throw new Exception("Public Key missing!");

var rsa = RSA.Create();
rsa.ImportFromPem(publicKeyPem);
var rsaKey = new RsaSecurityKey(rsa);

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
                context.Token = context.Request.Cookies["short_lived_token"];
                return Task.CompletedTask;
            },
            OnChallenge = async context =>
        {
            context.HandleResponse();

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var result = JsonSerializer.Serialize(new OutputDTO(false, ErrorCodes.UNAUTHORIZED), jsonOptions);

            await context.Response.WriteAsync(result);
        }
        };
    });

builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("rabbitmq", h =>
        {
            h.Username("user");
            h.Password("password");
        });
    });
});


builder.Services.AddSwaggerGen();

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
}).AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });
builder.Services.AddOpenApi();




builder.Services.AddAuthorization();


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(AppConf.DefaultConnection));


var app = builder.Build();
app.UseCors("FrontendPolicy");

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}




app.Migrate();
app.MapControllers();
app.Run();