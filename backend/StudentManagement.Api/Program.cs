using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StudentManagement.Domain;
using StudentManagement.Api.Security;
using StudentManagement.Infrastructure.Persistence;

var builder=WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddDbContext<AppDbContext>(o=>o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IPasswordHasher<UserAccount>,PasswordHasher<UserAccount>>();
var jwt=builder.Configuration.GetSection("Jwt");
var issuer=jwt["Issuer"]??throw new InvalidOperationException("Jwt:Issuer is required.");
var audience=jwt["Audience"]??throw new InvalidOperationException("Jwt:Audience is required.");
var key=jwt["SigningKey"]??throw new InvalidOperationException("Jwt:SigningKey is required.");
if(Encoding.UTF8.GetByteCount(key)<32)throw new InvalidOperationException("Jwt:SigningKey must be at least 32 UTF-8 bytes.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o=>{
 o.MapInboundClaims=false;
 o.TokenValidationParameters=new(){ValidateIssuer=true,ValidIssuer=issuer,ValidateAudience=true,ValidAudience=audience,ValidateIssuerSigningKey=true,IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),ValidateLifetime=true,ClockSkew=TimeSpan.FromSeconds(30),NameClaimType="sub",RoleClaimType="role"};
 o.Events=new JwtBearerEvents{
  OnTokenValidated=async c=>{
   var db=c.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
   var jti=c.Principal?.FindFirstValue("jti");
   var sub=c.Principal?.FindFirstValue("sub");
   if(string.IsNullOrWhiteSpace(jti)||!long.TryParse(sub,out var uid)){c.Fail("Invalid token claims.");return;}
   if(await db.RevokedSessions.AnyAsync(x=>x.Jti==jti,c.HttpContext.RequestAborted)){c.Fail("Session revoked.");return;}
   var user=await db.Users.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==uid&&x.IsActive,c.HttpContext.RequestAborted);
   if(user is null||user.Designation!=c.Principal?.FindFirstValue("role"))c.Fail("Account is inactive or role changed.");
  },
  OnChallenge=async c=>{c.HandleResponse();c.Response.StatusCode=401;c.Response.ContentType="application/problem+json";await c.Response.WriteAsJsonAsync(new ProblemDetails{Type="about:blank",Title="Unauthorized",Status=401,Detail="Authentication is required or the access token is invalid.",Extensions={["traceId"]=c.HttpContext.TraceIdentifier}});},
  OnForbidden=async c=>{c.Response.StatusCode=403;c.Response.ContentType="application/problem+json";await c.Response.WriteAsJsonAsync(new ProblemDetails{Type="about:blank",Title="Forbidden",Status=403,Detail="The authenticated account does not have permission for this operation.",Extensions={["traceId"]=c.HttpContext.TraceIdentifier}});}
 };
});
builder.Services.AddAuthorization();
builder.Services.AddRateLimiter(o=>{o.RejectionStatusCode=429;
 o.OnRejected=async (context,token)=>{
  context.HttpContext.Response.ContentType="application/problem+json";
  await context.HttpContext.Response.WriteAsJsonAsync(new ProblemDetails{Type="about:blank",Title="Too many requests",Status=429,Detail="Request limit exceeded. Try again later.",Extensions={ ["traceId"]=context.HttpContext.TraceIdentifier }},token);
 };
 o.AddPolicy("login",ctx=>RateLimitPartition.GetFixedWindowLimiter(ctx.Connection.RemoteIpAddress?.ToString()??"unknown",_=>new FixedWindowRateLimiterOptions{PermitLimit=5,Window=TimeSpan.FromMinutes(1),QueueLimit=0}));
 o.AddPolicy("register",ctx=>RateLimitPartition.GetFixedWindowLimiter(ctx.Connection.RemoteIpAddress?.ToString()??"unknown",_=>new FixedWindowRateLimiterOptions{PermitLimit=10,Window=TimeSpan.FromMinutes(1),QueueLimit=0}));
 o.AddPolicy("bootstrap",ctx=>RateLimitPartition.GetFixedWindowLimiter(ctx.Connection.RemoteIpAddress?.ToString()??"unknown",_=>new FixedWindowRateLimiterOptions{PermitLimit=3,Window=TimeSpan.FromMinutes(1),QueueLimit=0}));
});
var app=builder.Build();
app.UseMiddleware<SafeExceptionMiddleware>();
app.Use(async(ctx,next)=>{ctx.Response.OnStarting(()=>{ctx.Response.Headers["X-Correlation-ID"]=ctx.TraceIdentifier;return Task.CompletedTask;});await next();});
app.UseHsts();
app.UseHttpsRedirection();
app.Use(async(ctx,next)=>{ctx.Response.Headers["X-Content-Type-Options"]="nosniff";ctx.Response.Headers["X-Frame-Options"]="DENY";ctx.Response.Headers["Referrer-Policy"]="strict-origin-when-cross-origin";ctx.Response.Headers["Content-Security-Policy"]="default-src 'self'; object-src 'none'; frame-ancestors 'none'; base-uri 'self'";await next();});
app.UseDefaultFiles();app.UseStaticFiles();app.UseRouting();app.UseRateLimiter();app.UseAuthentication();app.UseAuthorization();
app.MapControllers();
app.MapGet("/health",()=>Results.Ok(new{status="ok"}));
app.MapFallback("{*path:nonfile}",async context=>{
 if(context.Request.Method is not ("GET" or "HEAD")){context.Response.StatusCode=StatusCodes.Status404NotFound;return;}
 if(context.Request.Path.StartsWithSegments("/api")){context.Response.StatusCode=StatusCodes.Status404NotFound;context.Response.ContentType="application/problem+json";await context.Response.WriteAsJsonAsync(new ProblemDetails{Type="about:blank",Title="Not found",Status=404,Detail="The requested API endpoint does not exist.",Extensions={ ["traceId"]=context.TraceIdentifier }});return;}
 var indexPath=Path.Combine(app.Environment.WebRootPath??"wwwroot","index.html");
 if(!File.Exists(indexPath)){context.Response.StatusCode=StatusCodes.Status404NotFound;return;}
 context.Response.ContentType="text/html; charset=utf-8";
 await context.Response.SendFileAsync(indexPath);
});
app.Run();
public partial class Program{}
