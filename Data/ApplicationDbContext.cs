using Fapanese.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fapanese.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // Users & Auth
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Lecturer> Lecturers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<InvalidatedToken> InvalidatedTokens { get; set; }
        public DbSet<OtpToken> OtpTokens { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        // Courses & Lessons
        public DbSet<Course> Courses { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<LessonPart> LessonParts { get; set; }
        public DbSet<LessonSubPart> LessonSubParts { get; set; }
        public DbSet<Vocabulary> Vocabularies { get; set; }
        public DbSet<Grammar> Grammars { get; set; }
        public DbSet<GrammarDetail> GrammarDetails { get; set; }
        public DbSet<Question> Questions { get; set; }

        // Overview & Exams
        public DbSet<Overview> Overviews { get; set; }
        public DbSet<OverviewPart> OverviewParts { get; set; }
        public DbSet<FinalExam> FinalExams { get; set; }
        public DbSet<MiddleExam> MiddleExams { get; set; }

        // Speaking
        public DbSet<SpeakingExam> SpeakingExams { get; set; }
        public DbSet<Speaking> Speakings { get; set; }
        public DbSet<SpeakingQuestion> SpeakingQuestions { get; set; }

        // Classes & Materials
        public DbSet<ClassCourse> ClassCourses { get; set; }
        public DbSet<ClassSchedule> ClassSchedules { get; set; }
        public DbSet<ClassMaterial> ClassMaterials { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<MaterialSubmission> MaterialSubmissions { get; set; }

        // Student Relations
        public DbSet<StudentClass> StudentClasses { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }
        public DbSet<Progress> Progresses { get; set; }

        // Reference
        public DbSet<CharacterEntity> CharacterEntities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── User ──────────────────────────────────────────────────────
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // One-to-One: User <-> Lecturer
            modelBuilder.Entity<Lecturer>()
                .HasOne(l => l.User)
                .WithOne(u => u.Teacher)
                .HasForeignKey<Lecturer>(l => l.Id)
                .OnDelete(DeleteBehavior.Cascade);

            // One-to-One: User <-> Student
            modelBuilder.Entity<Student>()
                .HasOne(s => s.User)
                .WithOne(u => u.Student)
                .HasForeignKey<Student>(s => s.Id)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Many-to-Many: User <-> Role ───────────────────────────────
            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleName });

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleName)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Many-to-Many: Role <-> Permission ─────────────────────────
            modelBuilder.Entity<Role>()
                .HasMany(r => r.Permissions)
                .WithMany(p => p.Roles)
                .UsingEntity(j => j.ToTable("role_permissions"));

            // ── Course ──────────────────────────────────────────────────
            modelBuilder.Entity<Course>()
                .HasIndex(c => c.Code)
                .IsUnique();

            // ── ClassMaterial composite key ─────────────────────────────
            modelBuilder.Entity<ClassMaterial>()
                .HasKey(cm => new { cm.ClassCourseId, cm.MaterialId });

            modelBuilder.Entity<ClassSchedule>()
                .HasOne(cs => cs.ClassCourse)
                .WithMany(cc => cc.Schedules)
                .HasForeignKey(cs => cs.ClassCourseId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ClassMaterial>()
                .HasOne(cm => cm.ClassCourse)
                .WithMany(cc => cc.ClassMaterials)
                .HasForeignKey(cm => cm.ClassCourseId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ClassMaterial>()
                .HasOne(cm => cm.Material)
                .WithMany(m => m.ClassMaterials)
                .HasForeignKey(cm => cm.MaterialId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── StudentClass composite key ──────────────────────────────
            modelBuilder.Entity<StudentClass>()
                .HasKey(sc => new { sc.StudentId, sc.ClassCourseId });

            modelBuilder.Entity<StudentClass>()
                .HasOne(sc => sc.Student)
                .WithMany(s => s.StudentClasses)
                .HasForeignKey(sc => sc.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentClass>()
                .HasOne(sc => sc.ClassCourse)
                .WithMany(cc => cc.StudentClasses)
                .HasForeignKey(sc => sc.ClassCourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── StudentCourse composite key ─────────────────────────────
            modelBuilder.Entity<StudentCourse>()
                .HasKey(sc => new { sc.StudentId, sc.CourseId });

            modelBuilder.Entity<StudentCourse>()
                .HasOne(sc => sc.Student)
                .WithMany(s => s.StudentCourses)
                .HasForeignKey(sc => sc.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentCourse>()
                .HasOne(sc => sc.Course)
                .WithMany(c => c.StudentCourses)
                .HasForeignKey(sc => sc.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Progress composite key ──────────────────────────────────
            modelBuilder.Entity<Progress>()
                .HasKey(p => new { p.StudentId, p.LessonId });

            modelBuilder.Entity<Progress>()
                .HasOne(p => p.Student)
                .WithMany(s => s.Progresses)
                .HasForeignKey(p => p.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Progress>()
                .HasOne(p => p.Lesson)
                .WithMany(l => l.Progresses)
                .HasForeignKey(p => p.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── FinalExam Many-to-Many with Question ─────────────────────
            modelBuilder.Entity<FinalExam>()
                .HasMany(fe => fe.Questions)
                .WithMany(q => q.FinalExams)
                .UsingEntity(j => j.ToTable("FinalExamQuestion"));

            // ── MiddleExam Many-to-Many with Question ────────────────────
            modelBuilder.Entity<MiddleExam>()
                .HasMany(me => me.Questions)
                .WithMany(q => q.MiddleExams)
                .UsingEntity(j => j.ToTable("MiddleExamQuestion"));

            // ── Cascade rules for Lesson/LessonPart to avoid multiple cascade paths
            modelBuilder.Entity<LessonPart>()
                .HasOne(lp => lp.Lesson)
                .WithMany(l => l.LessonParts)
                .HasForeignKey(lp => lp.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LessonSubPart>()
                .HasOne(ls => ls.LessonPart)
                .WithMany(lp => lp.LessonSubParts)
                .HasForeignKey(ls => ls.LessonPartId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Vocabulary>()
                .HasOne(v => v.LessonPart)
                .WithMany(lp => lp.Vocabularies)
                .HasForeignKey(v => v.LessonPartId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Grammar>()
                .HasOne(g => g.LessonPart)
                .WithMany(lp => lp.Grammars)
                .HasForeignKey(g => g.LessonPartId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Question>()
                .HasOne(q => q.LessonPart)
                .WithMany(lp => lp.Questions)
                .HasForeignKey(q => q.LessonPartId)
                .OnDelete(DeleteBehavior.SetNull);

            // ── MaterialSubmission ────────────────────────────────────────
            modelBuilder.Entity<MaterialSubmission>()
                .HasOne(ms => ms.Student)
                .WithMany(s => s.MaterialSubmissions)
                .HasForeignKey(ms => ms.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MaterialSubmission>()
                .HasOne(ms => ms.Material)
                .WithMany(m => m.MaterialSubmissions)
                .HasForeignKey(ms => ms.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MaterialSubmission>()
                .HasOne(ms => ms.ClassCourse)
                .WithMany()
                .HasForeignKey(ms => ms.ClassCourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // ── Convert enums to string in DB ────────────────────────────
            // LessonPart and LessonSubPart still use enums
            modelBuilder.Entity<LessonPart>()
                .Property(lp => lp.Type)
                .HasConversion<string>();

            modelBuilder.Entity<LessonSubPart>()
                .Property(ls => ls.Type)
                .HasConversion<string>();

            modelBuilder.Entity<OverviewPart>()
                .Property(op => op.Type)
                .HasConversion<string>();

            // Note: Question.Category, Question.QuestionType, SpeakingExam.Type,
            // Speaking.Type, FinalExam.Type, MiddleExam.Type are now string? properties
            // — no HasConversion needed.
        }
    }
}
