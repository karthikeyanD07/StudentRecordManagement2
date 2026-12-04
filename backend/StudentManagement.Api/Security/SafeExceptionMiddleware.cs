using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
namespace StudentManagement.Api.Security;
public sealed class SafeExceptionMiddleware(RequestDelegate next,ILogger<SafeExceptionMiddleware> logger)
{
 public async Task Invoke(HttpContext context)
 {
  try{await next(context);}
  catch(OperationCanceledException) when(context.RequestAborted.IsCancellationRequested){ }
  catch(DbUpdateException ex) when(ex.GetBaseException() is SqlException sql&&(sql.Number==2601||sql.Number==2627))
  {logger.LogInformation("A uniqueness constraint rejected a write. TraceId={TraceId}",context.TraceIdentifier);await Write(context,409,"Conflict","The requested value already exists.");}
  catch(Exception ex)
  {logger.LogError(ex,"Unhandled request failure. TraceId={TraceId}",context.TraceIdentifier);if(context.Response.HasStarted)throw;await Write(context,500,"Internal server error","The request could not be completed.");}
 }
 static async Task Write(HttpContext context,int status,string title,string detail)
 {
  context.Response.Clear();context.Response.StatusCode=status;context.Response.ContentType="application/problem+json";
  await context.Response.WriteAsJsonAsync(new ProblemDetails{Type="about:blank",Title=title,Status=status,Detail=detail,Extensions={["traceId"]=context.TraceIdentifier}});
 }
}
