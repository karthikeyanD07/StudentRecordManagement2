using System.ComponentModel.DataAnnotations;
namespace StudentManagement.Application;

public sealed record RegisterStudentRequest([Required, StringLength(100,MinimumLength=2)] string Name,
    DateOnly DateOfBirth,[Required, StringLength(100)] string Designation,
    [Required,EmailAddress, StringLength(254)] string Email,[Required, StringLength(128,MinimumLength=12)] string Password);
public sealed record RegisterTeacherRequest([Required,StringLength(100,MinimumLength=2)] string Name,
    DateOnly DateOfBirth,[Required,StringLength(100)] string Designation,
    [Required,EmailAddress,StringLength(254)] string Email,[Required,StringLength(128,MinimumLength=12)] string Password,
    [Required] string InvitationCode);
public sealed record LoginRequest([Required,EmailAddress] string Email,[Required] string Password);
public sealed record CreateStudentRequest(long UserAccountId,[Required,StringLength(30)] string StudentNumber,
    [Required,StringLength(100)] string Department,[Required,StringLength(100)] string Program,
    [Range(1,20)] int YearOfStudy);
public sealed record UpdateStudentRequest([Required,StringLength(30)] string StudentNumber,
    [Required,StringLength(100)] string Department,[Required,StringLength(100)] string Program,[Range(1,20)] int YearOfStudy);
public sealed record UserDto(long Id,string Name,DateOnly DateOfBirth,string Designation,string Email);
public sealed record StudentDto(long Id,long UserAccountId,string Name,string Email,string StudentNumber,string Department,string Program,int YearOfStudy);
public sealed record EligibleStudentAccountDto(long UserAccountId,string Name,string Email);
public sealed record LoginResponse(string AccessToken,string TokenType,DateTime ExpiresAtUtc,UserDto User);
public sealed record PageDto<T>(IReadOnlyList<T> Items,int Page,int PageSize,int TotalCount,int TotalPages);
public sealed record InvitationResponse(long InvitationId,string InvitationCode,DateTime ExpiresAtUtc);
public sealed record TeacherInvitationDto(long Id,DateTime CreatedAtUtc,DateTime ExpiresAtUtc,DateTime? ConsumedAtUtc,DateTime? RevokedAtUtc);
