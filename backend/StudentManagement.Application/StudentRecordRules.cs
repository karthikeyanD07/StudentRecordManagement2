namespace StudentManagement.Application;
public static class StudentRecordRules
{
 public static string? ValidateDateOfBirth(DateOnly dob,DateOnly today)=>dob>=today?"Date of birth must be in the past.":null;
 public static string NormalizeEmail(string email)=>email.Trim().ToUpperInvariant();
 public static string NormalizeStudentNumber(string number)=>number.Trim().ToUpperInvariant();
 public static bool ValidYear(int year)=>year is >=1 and <=20;
 public static bool ValidPassword(string? password)=>!string.IsNullOrEmpty(password)&&password.Length>=12&&password.Length<=128&&password.Any(char.IsUpper)&&password.Any(char.IsLower)&&password.Any(char.IsDigit)&&password.Any(c=>!char.IsLetterOrDigit(c));
}
