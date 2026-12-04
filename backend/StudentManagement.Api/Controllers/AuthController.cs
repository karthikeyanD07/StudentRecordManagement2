using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StudentManagement.Application;
using StudentManagement.Domain;
using StudentManagement.Infrastructure.Persistence;

namespace StudentManagement.Api.Controllers;
[ApiController,Route("api/auth")]
public sealed class AuthController(AppDbContext db,IPasswordHasher<UserAccount> hasher,IConfiguration config):ControllerBase
{
 [AllowAnonymous,HttpPost("register/student"),EnableRateLimiting("register")]
 public async Task<IActionResult> RegisterStudent(RegisterStudentRequest r,CancellationToken ct)
 {
  if(r.DateOfBirth>=DateOnly.FromDateTime(DateTime.UtcNow))return Problem(statusCode:400,title:"Bad request",detail:"Date of birth must be in the past.");
  if(string.IsNullOrWhiteSpace(r.Designation)||string.IsNullOrWhiteSpace(r.Name)||string.IsNullOrWhiteSpace(r.Email)||!StudentRecordRules.ValidPassword(r.Password))return Problem(statusCode:400,title:"Bad request",detail:"Name, designation, email and a 12-128 character password are required.");
  var email=StudentRecordRules.NormalizeEmail(r.Email);if(await db.Users.AnyAsync(x=>x.NormalizedEmail==email,ct))return Problem(statusCode:409,title:"Conflict",detail:"An account with this email already exists.");
  var now=DateTime.UtcNow;
  var u=new UserAccount{Name=r.Name.Trim(),DateOfBirth=r.DateOfBirth,Designation="Student",Email=r.Email.Trim(),NormalizedEmail=email,CreatedAtUtc=now,UpdatedAtUtc=now};
  u.PasswordHash=hasher.HashPassword(u,r.Password);
  // Registration must create the account-to-record link. These provisional academic fields
  // are documented defaults because the source registration form does not collect them.
  var studentNumber="STU-"+Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();
  u.StudentRecord=new StudentRecord{StudentNumber=studentNumber,NormalizedStudentNumber=studentNumber,Department="Undeclared",Program="Undeclared",YearOfStudy=1,CreatedAtUtc=now,UpdatedAtUtc=now};
  db.Users.Add(u);await db.SaveChangesAsync(ct);return CreatedAtAction(nameof(Me),null,new UserDto(u.Id,u.Name,u.DateOfBirth,u.Designation,u.Email));
 }
 [AllowAnonymous,HttpPost("register/teacher"),EnableRateLimiting("register")]
 public async Task<IActionResult> RegisterTeacher(RegisterTeacherRequest r,CancellationToken ct)
 {
  if(r.DateOfBirth>=DateOnly.FromDateTime(DateTime.UtcNow))return Problem(statusCode:400,title:"Bad request",detail:"Date of birth must be in the past.");
  if(string.IsNullOrWhiteSpace(r.Name)||string.IsNullOrWhiteSpace(r.Email)||string.IsNullOrWhiteSpace(r.Designation)||!StudentRecordRules.ValidPassword(r.Password)||string.IsNullOrWhiteSpace(r.InvitationCode))return Problem(statusCode:400,title:"Bad request",detail:"All fields are required and password must be 12-128 characters.");
  var hash=SHA256.HashData(Encoding.UTF8.GetBytes(r.InvitationCode));
  await using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable,ct);
  var invitation=await db.TeacherInvitations.SingleOrDefaultAsync(x=>x.TokenHash == hash&&x.ConsumedAtUtc==null&&x.RevokedAtUtc==null&&x.ExpiresAtUtc>DateTime.UtcNow,ct);
  if(invitation is null)return Problem(statusCode:400,title:"Bad request",detail:"A valid, unused invitation is required.");
  var email=StudentRecordRules.NormalizeEmail(r.Email);if(await db.Users.AnyAsync(x=>x.NormalizedEmail==email,ct))return Problem(statusCode:409,title:"Conflict",detail:"An account with this email already exists.");
  var u=new UserAccount{Name=r.Name.Trim(),DateOfBirth=r.DateOfBirth,Designation="Teacher",Email=r.Email.Trim(),NormalizedEmail=email,CreatedAtUtc=DateTime.UtcNow,UpdatedAtUtc=DateTime.UtcNow};
  u.PasswordHash=hasher.HashPassword(u,r.Password);invitation.ConsumedAtUtc=DateTime.UtcNow;db.Users.Add(u);await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);
  return CreatedAtAction(nameof(Me),null,new UserDto(u.Id,u.Name,u.DateOfBirth,u.Designation,u.Email));
 }
 [AllowAnonymous,HttpPost("login"),EnableRateLimiting("login")]
 public async Task<IActionResult> Login(LoginRequest r,CancellationToken ct)
 {
  var email=StudentRecordRules.NormalizeEmail(r.Email);var u=await db.Users.SingleOrDefaultAsync(x=>x.NormalizedEmail==email&&x.IsActive,ct);
  if(u is null)return Problem(statusCode:401,title:"Unauthorized",detail:"Invalid email or password.");
  var verification=hasher.VerifyHashedPassword(u,u.PasswordHash,r.Password);
  if(verification==PasswordVerificationResult.Failed)return Problem(statusCode:401,title:"Unauthorized",detail:"Invalid email or password.");
  if(verification==PasswordVerificationResult.SuccessRehashNeeded){u.PasswordHash=hasher.HashPassword(u,r.Password);u.UpdatedAtUtc=DateTime.UtcNow;await db.SaveChangesAsync(ct);}
  var now=DateTime.UtcNow;var expires=now.AddMinutes(20);var jti=Guid.NewGuid().ToString("N");
  var claims=new[]{new Claim("sub",u.Id.ToString()),new Claim("role",u.Designation),new Claim("jti",jti),new Claim("name",u.Name)};
  var signing=new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:SigningKey"]!)),SecurityAlgorithms.HmacSha256);
  var token=new JwtSecurityToken(config["Jwt:Issuer"],config["Jwt:Audience"],claims,now,expires,signing);
  return Ok(new LoginResponse(new JwtSecurityTokenHandler().WriteToken(token),"Bearer",expires,new UserDto(u.Id,u.Name,u.DateOfBirth,u.Designation,u.Email)));
 }
 [Authorize,HttpPost("logout")]
 public async Task<IActionResult> Logout(CancellationToken ct)
 {
  var jti=User.FindFirstValue("jti");var sub=User.FindFirstValue("sub");var exp=User.FindFirstValue("exp");
  if(jti is not null&&long.TryParse(sub,out var uid)&&long.TryParse(exp,out var seconds)&&!await db.RevokedSessions.AnyAsync(x=>x.Jti==jti,ct))
   db.RevokedSessions.Add(new RevokedSession{Jti=jti,UserAccountId=uid,ExpiresAtUtc=DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime,RevokedAtUtc=DateTime.UtcNow});
  await db.SaveChangesAsync(ct);return NoContent();
 }
 [Authorize,HttpGet("me")]
 public async Task<IActionResult> Me(CancellationToken ct){var id=long.Parse(User.FindFirstValue("sub")!);var u=await db.Users.AsNoTracking().SingleAsync(x=>x.Id==id,ct);return Ok(new UserDto(u.Id,u.Name,u.DateOfBirth,u.Designation,u.Email));}
}
