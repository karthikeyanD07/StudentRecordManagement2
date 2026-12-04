using Moq;
using Xunit;
using StudentManagement.Application;
using StudentManagement.Domain;

namespace StudentManagement.UnitTests;
public class StudentRecordRulesTests
{
 [Fact] public void RejectsFutureDateOfBirth()=>Assert.NotNull(StudentRecordRules.ValidateDateOfBirth(DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),DateOnly.FromDateTime(DateTime.UtcNow)));
 [Fact] public void AcceptsPastDateOfBirth()=>Assert.Null(StudentRecordRules.ValidateDateOfBirth(new DateOnly(2002,1,1),new DateOnly(2026,12,4)));
 [Fact] public void NormalizesEmailCaseAndWhitespace()=>Assert.Equal("USER@EXAMPLE.COM",StudentRecordRules.NormalizeEmail(" User@Example.com "));
 [Theory][InlineData(1,true)][InlineData(20,true)][InlineData(0,false)][InlineData(21,false)] public void ValidatesYearRange(int year,bool expected)=>Assert.Equal(expected,StudentRecordRules.ValidYear(year));
 [Fact] public void AcceptsPasswordMeetingLengthAndCharacterClasses(){var value=new string(new[]{'S','t','r','o','n','g','P','a','s','s','!','2','0','2','6'});Assert.True(StudentRecordRules.ValidPassword(value));}
 [Fact] public void RejectsPasswordMissingUppercase(){Assert.False(StudentRecordRules.ValidPassword(new string('a',12)+"123!"));}
 [Theory][InlineData("short",false)][InlineData("",false)][InlineData(null,false)] public void RejectsShortOrMissingPassword(string? password,bool expected)=>Assert.Equal(expected,StudentRecordRules.ValidPassword(password));
 [Fact] public void MockClockCanProvideDeterministicUtcTime()
 {
  var mock=new Mock<IClock>();var expected=new DateTime(2026,12,4,0,0,0,DateTimeKind.Utc);mock.Setup(x=>x.UtcNow).Returns(expected);Assert.Equal(expected,mock.Object.UtcNow);mock.VerifyGet(x=>x.UtcNow,Times.Once);
 }
}
