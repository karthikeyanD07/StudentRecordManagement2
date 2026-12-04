using Microsoft.EntityFrameworkCore;
using StudentManagement.Domain;
using StudentManagement.Infrastructure.Persistence;
using Xunit;
namespace StudentManagement.IntegrationTests;
public class ModelPersistenceTests
{
 [Fact] public async Task StudentRecordPersistsWithAccountLink()
 {
  var options=new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
  await using var db=new AppDbContext(options);var user=new UserAccount{Name="Synthetic Student",DateOfBirth=new DateOnly(2000,1,1),Designation="Student",Email="student@example.test",NormalizedEmail="STUDENT@EXAMPLE.TEST",PasswordHash="not-a-real-secret",CreatedAtUtc=DateTime.UtcNow,UpdatedAtUtc=DateTime.UtcNow};
  user.StudentRecord=new StudentRecord{StudentNumber="STU-TEST",NormalizedStudentNumber="STU-TEST",Department="Computing",Program="B.E.",YearOfStudy=1,CreatedAtUtc=DateTime.UtcNow,UpdatedAtUtc=DateTime.UtcNow};
  db.Users.Add(user);await db.SaveChangesAsync();Assert.Equal(user.Id,(await db.StudentRecords.SingleAsync()).UserAccountId);
 }
 [Fact] public void ModelDeclaresUniqueOneToOneAndNormalizedEmailIndexes()
 {
  var options=new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;using var db=new AppDbContext(options);
  var user=db.Model.FindEntityType(typeof(UserAccount))!;Assert.Contains(user.GetIndexes(),x=>x.IsUnique&&x.Properties.Any(p=>p.Name=="NormalizedEmail"));
  var record=db.Model.FindEntityType(typeof(StudentRecord))!;Assert.Contains(record.GetIndexes(),x=>x.IsUnique&&x.Properties.Any(p=>p.Name=="UserAccountId"));
 }
}
