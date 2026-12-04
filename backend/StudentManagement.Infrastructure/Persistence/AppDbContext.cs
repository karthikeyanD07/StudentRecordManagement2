using Microsoft.EntityFrameworkCore;
using StudentManagement.Domain;
namespace StudentManagement.Infrastructure.Persistence;
public sealed class AppDbContext(DbContextOptions<AppDbContext> options):DbContext(options)
{
 public DbSet<UserAccount> Users=>Set<UserAccount>();
 public DbSet<StudentRecord> StudentRecords=>Set<StudentRecord>();
 public DbSet<TeacherInvitation> TeacherInvitations=>Set<TeacherInvitation>();
 public DbSet<RevokedSession> RevokedSessions=>Set<RevokedSession>();
 protected override void OnModelCreating(ModelBuilder b)
 {
  b.Entity<UserAccount>(e=>{e.ToTable("UserAccounts",t=>t.HasCheckConstraint("CK_UserAccounts_Designation","[Designation] IN ('Student','Teacher')"));e.HasKey(x=>x.Id);e.Property(x=>x.Name).HasMaxLength(100).IsRequired();e.Property(x=>x.Designation).HasMaxLength(20).IsRequired();e.Property(x=>x.Email).HasMaxLength(254).IsRequired();e.Property(x=>x.NormalizedEmail).HasMaxLength(254).IsRequired();e.Property(x=>x.PasswordHash).HasMaxLength(512).IsRequired();e.HasIndex(x=>x.NormalizedEmail).IsUnique();e.HasOne(x=>x.StudentRecord).WithOne(x=>x.UserAccount).HasForeignKey<StudentRecord>(x=>x.UserAccountId).OnDelete(DeleteBehavior.Restrict);});
  b.Entity<StudentRecord>(e=>{e.ToTable("StudentRecords",t=>t.HasCheckConstraint("CK_StudentRecords_YearOfStudy","[YearOfStudy] BETWEEN 1 AND 20"));e.HasKey(x=>x.Id);e.Property(x=>x.StudentNumber).HasMaxLength(30).IsRequired();e.Property(x=>x.NormalizedStudentNumber).HasMaxLength(30).IsRequired();e.Property(x=>x.Department).HasMaxLength(100).IsRequired();e.Property(x=>x.Program).HasMaxLength(100).IsRequired();e.HasIndex(x=>x.UserAccountId).IsUnique();e.HasIndex(x=>x.NormalizedStudentNumber).IsUnique();});
  b.Entity<TeacherInvitation>(e=>{e.ToTable("TeacherInvitations");e.HasKey(x=>x.Id);e.Property(x=>x.TokenHash).HasMaxLength(32).IsRequired();e.HasIndex(x=>x.TokenHash).IsUnique();e.HasOne(x=>x.CreatedBy).WithMany().HasForeignKey(x=>x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);});
  b.Entity<RevokedSession>(e=>{e.ToTable("RevokedSessions");e.HasKey(x=>x.Id);e.Property(x=>x.Jti).HasMaxLength(64).IsRequired();e.HasIndex(x=>x.Jti).IsUnique();e.HasIndex(x=>x.ExpiresAtUtc);e.HasOne(x=>x.UserAccount).WithMany(x=>x.RevokedSessions).HasForeignKey(x=>x.UserAccountId).OnDelete(DeleteBehavior.Restrict);});
 }
}
