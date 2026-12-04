namespace StudentManagement.Domain;

public sealed class UserAccount
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public DateOnly DateOfBirth { get; set; }
    public string Designation { get; set; } = "";
    public string Email { get; set; } = "";
    public string NormalizedEmail { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public StudentRecord? StudentRecord { get; set; }
    public ICollection<RevokedSession> RevokedSessions { get; set; } = new List<RevokedSession>();
}
public sealed class StudentRecord
{
    public long Id { get; set; }
    public long UserAccountId { get; set; }
    public UserAccount UserAccount { get; set; } = null!;
    public string StudentNumber { get; set; } = "";
    public string NormalizedStudentNumber { get; set; } = "";
    public string Department { get; set; } = "";
    public string Program { get; set; } = "";
    public int YearOfStudy { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
public sealed class TeacherInvitation
{
    public long Id { get; set; }
    public byte[] TokenHash { get; set; } = [];
    public long CreatedByUserId { get; set; }
    public UserAccount CreatedBy { get; set; } = null!;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? ConsumedAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
}
public sealed class RevokedSession
{
    public long Id { get; set; }
    public string Jti { get; set; } = "";
    public long UserAccountId { get; set; }
    public UserAccount UserAccount { get; set; } = null!;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime RevokedAtUtc { get; set; }
}
