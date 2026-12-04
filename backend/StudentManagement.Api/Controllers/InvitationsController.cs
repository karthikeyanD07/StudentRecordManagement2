using System.Security.Cryptography;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Application;
using StudentManagement.Domain;
using StudentManagement.Infrastructure.Persistence;
namespace StudentManagement.Api.Controllers;
[ApiController,Route("api/teacher-invitations"),Authorize(Roles="Teacher")]
public sealed class InvitationsController(AppDbContext db):ControllerBase
{
 [HttpGet]
 public async Task<IActionResult> List(CancellationToken ct)
 {
  var issuerId=long.Parse(User.FindFirstValue("sub")!);
  var items=await db.TeacherInvitations.AsNoTracking().Where(x=>x.CreatedByUserId==issuerId)
   .OrderByDescending(x=>x.CreatedAtUtc)
   .Select(x=>new TeacherInvitationDto(x.Id,x.CreatedAtUtc,x.ExpiresAtUtc,x.ConsumedAtUtc,x.RevokedAtUtc))
   .Take(100).ToListAsync(ct);
  return Ok(items);
 }
 [HttpPost]
 public async Task<IActionResult> Create(CancellationToken ct){var raw=Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)).Replace("+","-").Replace("/","_").TrimEnd('=');var expires=DateTime.UtcNow.AddHours(48);var invitation=new TeacherInvitation{TokenHash=SHA256.HashData(Encoding.UTF8.GetBytes(raw)),CreatedByUserId=long.Parse(User.FindFirst("sub")!.Value),CreatedAtUtc=DateTime.UtcNow,ExpiresAtUtc=expires};db.TeacherInvitations.Add(invitation);await db.SaveChangesAsync(ct);return Ok(new InvitationResponse(invitation.Id,raw,expires));}
 [HttpDelete("{id:long}")]
 public async Task<IActionResult> Revoke(long id,CancellationToken ct){var x=await db.TeacherInvitations.FindAsync([id],ct);if(x is null)return NotFound();if(x.CreatedByUserId!=long.Parse(User.FindFirstValue("sub")!))return Forbid();if(x.ConsumedAtUtc is not null)return Problem(statusCode:409,title:"Conflict",detail:"Consumed invitation cannot be revoked.");x.RevokedAtUtc=DateTime.UtcNow;await db.SaveChangesAsync(ct);return NoContent();}
}
