using IQTestProject.Entities;
using IQTestProject.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;


namespace DataContext
{
    public partial class IQTestContext : DbContext, IContext
    {
        public IQTestContext() { }

        public IQTestContext(DbContextOptions<IQTestContext> options)
            : base(options)
        {
        }

        //public IQTestContext(){  }
        //public IQTestContext(DbContextOptions<IQTestContext> options)
        //: base(options){  }

        //private readonly string _connection;
        //public IQTestContext(string connectionString)
        //{
        //    _connection = connectionString;
        //}
        public virtual DbSet<User> Users { set; get; }
        public virtual DbSet<QuestionTemplate> QuestionTemplates { set; get; }
        public virtual DbSet<Test> Tests { set; get; }
        public virtual DbSet<Answer> Answers { set; get; }
        public async Task Save()
        {
            await SaveChangesAsync();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=RACHEL\\SQLEXPRESS;Database=IQTest;Trusted_Connection=True;TrustServerCertificate=True"
                );
            }
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            // User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();

                entity.Property(e => e.Username)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.Email)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.Password)
                    .HasMaxLength(255)
                    .IsRequired();

                entity.HasMany(e => e.Tests)
                    .WithOne(t => t.User)
                    .HasForeignKey(t => t.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Test
            modelBuilder.Entity<Test>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.UserId).IsRequired();
                entity.Property(e => e.StartedAt).IsRequired();
                entity.Property(e => e.Duration).IsRequired();
                entity.Property(e => e.Level).IsRequired();

                entity.HasMany(e => e.Answers)
                    .WithOne(a => a.Test)
                    .HasForeignKey(a => a.TestId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.Property(t => t.TotalScore)
                    .HasConversion(
                        v => JsonSerializer.Serialize(v, new JsonSerializerOptions()),
                        v => JsonSerializer.Deserialize<Dictionary<Test.eSubject, int>>(v, new JsonSerializerOptions())!);

                entity.Property(t => t.Subjects)
                    .HasConversion(
                        v => JsonSerializer.Serialize(v, new JsonSerializerOptions()),
                        v => JsonSerializer.Deserialize<List<Test.eSubject>>(v, new JsonSerializerOptions())!);
            });

            // Answer
            modelBuilder.Entity<Answer>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.TestId).IsRequired();
                entity.Property(e => e.IsCorrect).IsRequired();
                entity.Property(e => e.Score).IsRequired();
                entity.Property(e => e.TimeSpentSeconds).IsRequired();
                entity.Property(e => e.UserAnswerJson);

                entity.HasOne(a => a.Test)
                    .WithMany(t => t.Answers)
                    .HasForeignKey(a => a.TestId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // QuestionTemplate
            modelBuilder.Entity<QuestionTemplate>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Type).IsRequired();
                entity.Property(e => e.Difficulty).IsRequired();
                entity.Property(e => e.Time).IsRequired();

                entity.HasIndex(e => new { e.Type, e.Difficulty });
            });

            OnModelCreatingPartial(modelBuilder);

        }
    
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    } 
}
