using Microsoft.EntityFrameworkCore;
using RNT.Comunicacao.Models;

namespace RNT.Comunicacao.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        
        public DbSet<User> Users { get; set; }
        public DbSet<Survey> Surveys { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<SurveySubmission> SurveySubmissions { get; set; }
        public DbSet<SubmissionAnswer> SubmissionAnswers { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Role).HasDefaultValue("user");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });
            
            // Configure Survey entity
            modelBuilder.Entity<Survey>(entity =>
            {
                entity.HasKey(e => e.SurveyId);
                entity.HasOne(e => e.Creator)
                      .WithMany()
                      .HasForeignKey(e => e.CreatedBy)
                      .OnDelete(DeleteBehavior.Restrict);
            });
            
            // Configure Question entity
            modelBuilder.Entity<Question>(entity =>
            {
                entity.HasKey(e => e.QuestionId);
                entity.HasOne(e => e.Survey)
                      .WithMany(e => e.Questions)
                      .HasForeignKey(e => e.SurveyId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.Property(e => e.QuestionType).HasDefaultValue("likert");
                entity.Property(e => e.IsRequired).HasDefaultValue(true);
            });
            
            // Configure SurveySubmission entity
            modelBuilder.Entity<SurveySubmission>(entity =>
            {
                entity.HasKey(e => e.SubmissionId);
                entity.HasOne(e => e.Survey)
                      .WithMany(e => e.Submissions)
                      .HasForeignKey(e => e.SurveyId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            
            // Configure SubmissionAnswer entity
            modelBuilder.Entity<SubmissionAnswer>(entity =>
            {
                entity.HasKey(e => e.AnswerId);
                entity.HasOne(e => e.Submission)
                      .WithMany(e => e.Answers)
                      .HasForeignKey(e => e.SubmissionId)
                      .OnDelete(DeleteBehavior.ClientSetNull);
                entity.HasOne(e => e.Question)
                      .WithMany()
                      .HasForeignKey(e => e.QuestionId)
                      .OnDelete(DeleteBehavior.ClientSetNull);
            });
        }
    }
}