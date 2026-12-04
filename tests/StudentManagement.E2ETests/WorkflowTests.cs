using OpenQA.Selenium;
using System.Net.Http.Json;
using System.Text.Json;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;
namespace StudentManagement.E2ETests;
public sealed class WorkflowTests:IDisposable
{
 readonly IWebDriver driver;readonly string baseUrl=Environment.GetEnvironmentVariable("E2E_BASE_URL")??"https://localhost:7243";
 public WorkflowTests(){var options=new ChromeOptions();if(Environment.GetEnvironmentVariable("E2E_HEADLESS")=="1")options.AddArgument("--headless=new");options.AddArgument("--ignore-certificate-errors");driver=new ChromeDriver(options);driver.Manage().Timeouts().ImplicitWait=TimeSpan.FromSeconds(3);}
 void SetDate(string selector,string isoDate){((IJavaScriptExecutor)driver).ExecuteScript("const e=arguments[0],v=arguments[1],set=Object.getOwnPropertyDescriptor(HTMLInputElement.prototype,'value').set;set.call(e,v);e.dispatchEvent(new Event('input',{bubbles:true}));e.dispatchEvent(new Event('change',{bubbles:true}));",driver.FindElement(By.CssSelector(selector)),isoDate);}
 void Login(string email,string password){driver.Navigate().GoToUrl(baseUrl+"/login");driver.FindElement(By.CssSelector("[data-testid=login-email]")).SendKeys(email);driver.FindElement(By.CssSelector("[data-testid=login-password]")).SendKeys(password);driver.FindElement(By.CssSelector("[data-testid=login-submit]")).Click();new WebDriverWait(driver,TimeSpan.FromSeconds(15)).Until(d=>d.Url.Contains("/student")||d.Url.Contains("/teacher"));}
 [Fact] public void E2E01_StudentRegistrationLoginAndOwnRecord()
 {
  var email="student."+Guid.NewGuid().ToString("N")+"@example.test";var password=Environment.GetEnvironmentVariable("E2E_NEW_STUDENT_PASSWORD")??throw new InvalidOperationException("Set E2E_NEW_STUDENT_PASSWORD.");driver.Navigate().GoToUrl(baseUrl+"/register");
  driver.FindElement(By.CssSelector("[data-testid=register-name]")).SendKeys("Synthetic Student");
  SetDate("[data-testid=register-dob]","2000-01-01");
  driver.FindElement(By.CssSelector("[data-testid=register-email]")).SendKeys(email);
  driver.FindElement(By.CssSelector("[data-testid=register-password]")).SendKeys(password);
  driver.FindElement(By.CssSelector("[data-testid=register-submit]")).Click();
  Login(email,password);Assert.Contains("/student",driver.Url);new WebDriverWait(driver,TimeSpan.FromSeconds(10)).Until(d=>d.PageSource.Contains("Synthetic Student"));Assert.Contains("Synthetic Student",driver.PageSource);
 }
 [Fact] public void E2E02_TeacherInvitationAndFullCrud()
 {
  var email=Environment.GetEnvironmentVariable("E2E_TEACHER_EMAIL")??throw new InvalidOperationException("Set E2E_TEACHER_EMAIL and E2E_TEACHER_PASSWORD.");var password=Environment.GetEnvironmentVariable("E2E_TEACHER_PASSWORD")??throw new InvalidOperationException("Set E2E_TEACHER_PASSWORD.");
  string accountId;using(var handler=new HttpClientHandler()){handler.ServerCertificateCustomValidationCallback=(_,_,_,_)=>true;using var client=new HttpClient(handler);var payload=new{name="CRUD Synthetic Student",dateOfBirth="2001-02-03",designation="Student",email="crud."+Guid.NewGuid().ToString("N")+"@example.test",password=Environment.GetEnvironmentVariable("E2E_NEW_STUDENT_PASSWORD")??throw new InvalidOperationException("Set E2E_NEW_STUDENT_PASSWORD.")};var response=client.PostAsJsonAsync(baseUrl+"/api/auth/register/student",payload).GetAwaiter().GetResult();response.EnsureSuccessStatusCode();using var json=JsonDocument.Parse(response.Content.ReadAsStringAsync().GetAwaiter().GetResult());accountId=json.RootElement.GetProperty("id").GetInt64().ToString();}
  Login(email,password);Assert.Contains("/teacher",driver.Url);driver.FindElement(By.CssSelector("[data-testid=issue-invitation]")).Click();new WebDriverWait(driver,TimeSpan.FromSeconds(10)).Until(d=>d.FindElements(By.CssSelector(".notice strong")).Count==1);Assert.Contains("Copy this one-time invitation",driver.PageSource);
  var invitation=driver.FindElement(By.CssSelector(".notice strong")).Text;var invitedEmail="teacher."+Guid.NewGuid().ToString("N")+"@example.test";var invitedPassword=Environment.GetEnvironmentVariable("E2E_NEW_TEACHER_PASSWORD")??throw new InvalidOperationException("Set E2E_NEW_TEACHER_PASSWORD.");driver.Navigate().GoToUrl(baseUrl+"/register/teacher");driver.FindElement(By.CssSelector("[data-testid=teacher-name]")).SendKeys("Invited Teacher");SetDate("[data-testid=teacher-dob]","1988-04-05");driver.FindElement(By.CssSelector("[data-testid=teacher-email]")).SendKeys(invitedEmail);driver.FindElement(By.CssSelector("[data-testid=teacher-password]")).SendKeys(invitedPassword);driver.FindElement(By.CssSelector("[data-testid=teacher-invitation]")).SendKeys(invitation);driver.FindElement(By.CssSelector("[data-testid=teacher-register-submit]")).Click();
  Login(invitedEmail,invitedPassword);Assert.Contains("/teacher",driver.Url);
  new WebDriverWait(driver,TimeSpan.FromSeconds(10)).Until(d=>d.FindElements(By.CssSelector($"[data-user-account-id='{accountId}']")).Count>0);
  var row=driver.FindElement(By.CssSelector($"[data-user-account-id='{accountId}']"));var recordId=row.GetAttribute("data-record-id");
  driver.FindElement(By.CssSelector($"[data-testid=delete-{recordId}]")).Click();driver.SwitchTo().Alert().Accept();
  new WebDriverWait(driver,TimeSpan.FromSeconds(10)).Until(d=>d.FindElements(By.CssSelector($"[data-testid=create-userAccountId] option[value='{accountId}']")).Count>0);
  new SelectElement(driver.FindElement(By.CssSelector("[data-testid=create-userAccountId]"))).SelectByValue(accountId);
  driver.FindElement(By.CssSelector("[data-testid=create-studentNumber]")).SendKeys("E2E-"+Guid.NewGuid().ToString("N")[..8]);
  driver.FindElement(By.CssSelector("[data-testid=create-department]")).SendKeys("Computing");
  driver.FindElement(By.CssSelector("[data-testid=create-program]")).SendKeys("B.E.");
  driver.FindElement(By.CssSelector("[data-testid=create-yearOfStudy]")).SendKeys("2");
  driver.FindElement(By.CssSelector("[data-testid=create-record]")).Click();
  var created=driver.FindElement(By.CssSelector($"[data-user-account-id='{accountId}']"));var newId=created.GetAttribute("data-record-id");
  driver.FindElement(By.CssSelector($"[data-testid=view-{newId}]")).Click();Assert.Contains("Computing",driver.PageSource);
  driver.FindElement(By.CssSelector($"[data-testid=edit-{newId}]")).Click();driver.SwitchTo().Alert().Accept();driver.SwitchTo().Alert().Accept();driver.SwitchTo().Alert().Accept();driver.SwitchTo().Alert().Accept();
  driver.FindElement(By.CssSelector($"[data-testid=delete-{newId}]")).Click();driver.SwitchTo().Alert().Accept();
 }
 [Fact] public void E2E03_StudentReadOnlyAndDirectApiDenied()
 {
  var email=Environment.GetEnvironmentVariable("E2E_STUDENT_EMAIL")??throw new InvalidOperationException("Set E2E_STUDENT_EMAIL and E2E_STUDENT_PASSWORD.");var password=Environment.GetEnvironmentVariable("E2E_STUDENT_PASSWORD")??throw new InvalidOperationException("Set E2E_STUDENT_PASSWORD.");
  Login(email,password);Assert.Contains("/student",driver.Url);Assert.Empty(driver.FindElements(By.XPath("//button[normalize-space()='Delete']")));
  driver.Manage().Timeouts().AsynchronousJavaScript=TimeSpan.FromSeconds(10);
  var status=Convert.ToInt32(((IJavaScriptExecutor)driver).ExecuteAsyncScript("const done=arguments[arguments.length-1];fetch('/api/students/1',{headers:{Authorization:'Bearer '+sessionStorage.getItem('accessToken')}}).then(r=>done(r.status)).catch(()=>done(0));"));
  Assert.Equal(403,status);
 }
 [Fact] public void E2E04_LogoutClearsProtectedSession()
 {
  var email=Environment.GetEnvironmentVariable("E2E_STUDENT_EMAIL")??throw new InvalidOperationException("Set E2E_STUDENT_EMAIL and E2E_STUDENT_PASSWORD.");var password=Environment.GetEnvironmentVariable("E2E_STUDENT_PASSWORD")??throw new InvalidOperationException("Set E2E_STUDENT_PASSWORD.");
  Login(email,password);var oldToken=(string)((IJavaScriptExecutor)driver).ExecuteScript("return sessionStorage.getItem('accessToken')");driver.FindElement(By.CssSelector("[data-testid=logout]")).Click();Assert.Contains("/login",driver.Url);
  driver.Manage().Timeouts().AsynchronousJavaScript=TimeSpan.FromSeconds(10);
  var status=Convert.ToInt32(((IJavaScriptExecutor)driver).ExecuteAsyncScript("const token=arguments[0],done=arguments[arguments.length-1];fetch('/api/auth/me',{headers:{Authorization:'Bearer '+token}}).then(r=>done(r.status)).catch(()=>done(0));",oldToken));
  Assert.Equal(401,status);
 }
 public void Dispose(){try{if(driver is ITakesScreenshot shot&&driver.WindowHandles.Count>0){var dir=Path.Combine(AppContext.BaseDirectory,"TestResults","E2E-Screenshots");Directory.CreateDirectory(dir);shot.GetScreenshot().SaveAsFile(Path.Combine(dir,DateTime.UtcNow.ToString("yyyyMMddHHmmssfff")+".png"));}}catch{}finally{try{driver.Quit();}finally{driver.Dispose();}}}
}
