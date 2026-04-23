using Microsoft.EntityFrameworkCore;
using CommunicationService.Domain.Models;


namespace CommunicationService.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ChatMember> ChatMembers => Set<ChatMember>();
    public DbSet<Chat> Chat => Set<Chat>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<UsersSimplified> UsersSimplified => Set<UsersSimplified>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UsersSimplified>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Username).IsUnique();
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.Property(m => m.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(m => m.UpdatedAt).HasDefaultValueSql("now()");

            entity.HasOne(m => m.Chat)
                .WithMany()
                .HasForeignKey(m => m.ChatId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(m => m.Author)
                .WithMany()
                .HasForeignKey(m => m.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);


        });

        modelBuilder.Entity<Chat>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.CreatedAt).HasDefaultValueSql("now()");
            entity.HasOne<Message>()
                .WithMany()
                .HasForeignKey(c => c.LastMessageId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ChatMember>(entity =>
            {
                entity.HasKey(cm => new { cm.ChatId, cm.UserId });

                entity.HasOne(cm => cm.Chat)
                    .WithMany()
                    .HasForeignKey(cm => cm.ChatId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.Property(cm => cm.Role)
                      .HasConversion<string>();

                entity.Property(cm => cm.JoinedAt).HasDefaultValueSql("now()");

                entity.HasOne(cm => cm.User)
                    .WithMany()
                    .HasForeignKey(cm => cm.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });



    }

};