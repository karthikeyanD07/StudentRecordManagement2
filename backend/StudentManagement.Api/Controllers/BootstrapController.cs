using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Application;
using StudentManagement.Domain;
using StudentManagement.Infrastructure.Persistence;
namespace StudentManagement.Api.Controllers;
[ApiController,Route("api/bootstrap")]
public sealed class BootstrapController(AppDbContext db,IPasswordHasher<UserAccount> hasher,IConfiguration config):ControllerBase
{
 [AllowAnonymous,HttpPost("first-teacher"),EnableRateLimiting("bootstrap")]
 public async Task<IActionResult> Create(RegisterStudentRequest r,[FromHeader(Name="X-Bootstrap-Key")]string? key,CancellationToken ct)
 {
  var expected=config["Bootstrap:Key"];
  if(string.IsNullOrWhiteSpace(expected)||Encoding.UTF8.GetByteCount(expected)<32||string.IsNullOrWhiteSpace(key)||!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected),Encoding.UTF8.GetBytes(key)))return NotFound();
  if(r.DateOfBirth>=DateOnly.FromDateTime(DateTime.UtcNow)||string.IsNullOrWhiteSpace(r.Name)||string.IsNullOrWhiteSpace(r.Email)||!StudentRecordRules.ValidPassword(r.Password))return Problem(statusCode:400,title:"Bad request",detail:"Valid name, past date of birth, email and 12-128 character password are required.");
  await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable,ct);
  if(await db.Users.AnyAsync(x=>x.Designation=="Teacher",ct))return Problem(statusCode:409,title:"Conflict",detail:"Bootstrap is already complete.");
  var email=StudentRecordRules.NormalizeEmail(r.Email);if(await db.Users.AnyAsync(x=>x.NormalizedEmail==email,ct))return Problem(statusCode:409,title:"Conflict",detail:"Email already exists.");
  var u=new UserAccount{Name=r.Name.Trim(),DateOfBirth=r.DateOfBirth,Designation="Teacher",Email=r.Email.Trim(),NormalizedEmail=email,CreatedAtUtc=DateTime.UtcNow,UpdatedAtUtc=DateTime.UtcNow};u.PasswordHash=hasher.HashPassword(u,r.Password);db.Users.Add(u);await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Created("/api/auth/me",new UserDto(u.Id,u.Name,u.DateOfBirth,u.Designation,u.Email));
 }
}
