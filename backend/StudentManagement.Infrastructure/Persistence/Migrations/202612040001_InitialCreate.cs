using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using StudentManagement.Infrastructure.Persistence;
namespace StudentManagement.Infrastructure.Persistence.Migrations;
[DbContext(typeof(AppDbContext))]
[Migration("202612040001_InitialCreate")]
public sealed partial class InitialCreate:Migration
{
 protected override void Up(MigrationBuilder m)
 {
  m.CreateTable("UserAccounts",t=>new{Id=t.Column<long>(type:"bigint",nullable:false).Annotation("SqlServer:Identity","1, 1"),Name=t.Column<string>(type:"nvarchar(100)",maxLength:100,nullable:false),DateOfBirth=t.Column<DateOnly>(type:"date",nullable:false),Designation=t.Column<string>(type:"nvarchar(20)",maxLength:20,nullable:false),Email=t.Column<string>(type:"nvarchar(254)",maxLength:254,nullable:false),NormalizedEmail=t.Column<string>(type:"nvarchar(254)",maxLength:254,nullable:false),PasswordHash=t.Column<string>(type:"nvarchar(512)",maxLength:512,nullable:false),IsActive=t.Column<bool>(type:"bit",nullable:false),CreatedAtUtc=t.Column<DateTime>(type:"datetime2",nullable:false),UpdatedAtUtc=t.Column<DateTime>(type:"datetime2",nullable:false)},constraints:t=>{t.PrimaryKey("PK_UserAccounts",x=>x.Id);t.CheckConstraint("CK_UserAccounts_Designation","[Designation] IN ('Student','Teacher')");});
  m.CreateTable("TeacherInvitations",t=>new{Id=t.Column<long>(type:"bigint",nullable:false).Annotation("SqlServer:Identity","1, 1"),TokenHash=t.Column<byte[]>(type:"varbinary(32)",maxLength:32,nullable:false),CreatedByUserId=t.Column<long>(type:"bigint",nullable:false),CreatedAtUtc=t.Column<DateTime>(type:"datetime2",nullable:false),ExpiresAtUtc=t.Column<DateTime>(type:"datetime2",nullable:false),ConsumedAtUtc=t.Column<DateTime>(type:"datetime2",nullable:true),RevokedAtUtc=t.Column<DateTime>(type:"datetime2",nullable:true)},constraints:t=>{t.PrimaryKey("PK_TeacherInvitations",x=>x.Id);t.ForeignKey("FK_TeacherInvitations_UserAccounts_CreatedByUserId",x=>x.CreatedByUserId,"UserAccounts","Id",onDelete:Microsoft.EntityFrameworkCore.Migrations.ReferentialAction.Restrict);});
  m.CreateTable("StudentRecords",t=>new{Id=t.Column<long>(type:"bigint",nullable:false).Annotation("SqlServer:Identity","1, 1"),UserAccountId=t.Column<long>(type:"bigint",nullable:false),StudentNumber=t.Column<string>(type:"nvarchar(30)",maxLength:30,nullable:false),NormalizedStudentNumber=t.Column<string>(type:"nvarchar(30)",maxLength:30,nullable:false),Department=t.Column<string>(type:"nvarchar(100)",maxLength:100,nullable:false),Program=t.Column<string>(type:"nvarchar(100)",maxLength:100,nullable:false),YearOfStudy=t.Column<int>(type:"int",nullable:false),CreatedAtUtc=t.Column<DateTime>(type:"datetime2",nullable:false),UpdatedAtUtc=t.Column<DateTime>(type:"datetime2",nullable:false)},constraints:t=>{t.PrimaryKey("PK_StudentRecords",x=>x.Id);t.ForeignKey("FK_StudentRecords_UserAccounts_UserAccountId",x=>x.UserAccountId,"UserAccounts","Id",onDelete:Microsoft.EntityFrameworkCore.Migrations.ReferentialAction.Restrict);t.CheckConstraint("CK_StudentRecords_YearOfStudy","[YearOfStudy] BETWEEN 1 AND 20");});
  m.CreateTable("RevokedSessions",t=>new{Id=t.Column<long>(type:"bigint",nullable:false).Annotation("SqlServer:Identity","1, 1"),Jti=t.Column<string>(type:"nvarchar(64)",maxLength:64,nullable:false),UserAccountId=t.Column<long>(type:"bigint",nullable:false),ExpiresAtUtc=t.Column<DateTime>(type:"datetime2",nullable:false),RevokedAtUtc=t.Column<DateTime>(type:"datetime2",nullable:false)},constraints:t=>{t.PrimaryKey("PK_RevokedSessions",x=>x.Id);t.ForeignKey("FK_RevokedSessions_UserAccounts_UserAccountId",x=>x.UserAccountId,"UserAccounts","Id",onDelete:Microsoft.EntityFrameworkCore.Migrations.ReferentialAction.Restrict);});
  m.CreateIndex("IX_UserAccounts_NormalizedEmail","UserAccounts","NormalizedEmail",unique:true);
  m.CreateIndex("IX_TeacherInvitations_CreatedByUserId","TeacherInvitations","CreatedByUserId");
  m.CreateIndex("IX_TeacherInvitations_TokenHash","TeacherInvitations","TokenHash",unique:true);
  m.CreateIndex("IX_StudentRecords_UserAccountId","StudentRecords","UserAccountId",unique:true);
  m.CreateIndex("IX_StudentRecords_NormalizedStudentNumber","StudentRecords","NormalizedStudentNumber",unique:true);
  m.CreateIndex("IX_RevokedSessions_UserAccountId","RevokedSessions","UserAccountId");
  m.CreateIndex("IX_RevokedSessions_Jti","RevokedSessions","Jti",unique:true);
  m.CreateIndex("IX_RevokedSessions_ExpiresAtUtc","RevokedSessions","ExpiresAtUtc");
 }
 protected override void Down(MigrationBuilder m){m.DropTable("RevokedSessions");m.DropTable("StudentRecords");m.DropTable("TeacherInvitations");m.DropTable("UserAccounts");}
}
