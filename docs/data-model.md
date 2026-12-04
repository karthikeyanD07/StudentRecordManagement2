# Data model

```mermaid
erDiagram
 USER_ACCOUNT ||--o| STUDENT_RECORD : owns
 USER_ACCOUNT ||--o{ TEACHER_INVITATION : issues
 USER_ACCOUNT ||--o{ REVOKED_SESSION : has
 USER_ACCOUNT {
  bigint Id PK
  nvarchar Name
  date DateOfBirth
  nvarchar Designation
  nvarchar Email
  nvarchar NormalizedEmail UK
  nvarchar PasswordHash
  bit IsActive
 }
 STUDENT_RECORD {
  bigint Id PK
  bigint UserAccountId FK_UK
  nvarchar StudentNumber UK
  nvarchar Department
  nvarchar Program
  int YearOfStudy
 }
 TEACHER_INVITATION {
  bigint Id PK
  binary TokenHash UK
  bigint CreatedByUserId FK
  datetime2 ExpiresAtUtc
  datetime2 ConsumedAtUtc
  datetime2 RevokedAtUtc
 }
 REVOKED_SESSION {
  bigint Id PK
  nvarchar Jti UK
  bigint UserAccountId
  datetime2 ExpiresAtUtc
  datetime2 RevokedAtUtc
 }
```

`StudentRecord.UserAccountId` is unique to enforce one-to-one ownership. `UserAccounts.NormalizedEmail` and `StudentRecords.NormalizedStudentNumber` are unique. Invitation token hashes are unique. The account/invitation issuer relationship uses restricted delete; StudentRecord deletion is explicit and never cascades to UserAccount. All timestamps are UTC.
