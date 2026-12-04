# API contract

All JSON endpoints use `application/json`. Authenticated calls carry `Authorization: Bearer <accessToken>`. Error responses use safe status/message payloads; do not return exception details.

| Route | Method | Permission | Success |
|---|---|---|---|
| `/api/auth/register/student` | POST | Anonymous | 201 |
| `/api/auth/register/teacher` | POST | Anonymous + invitation | 201 |
| `/api/auth/login` | POST | Anonymous | 200 |
| `/api/auth/logout` | POST | Authenticated | 204 |
| `/api/auth/me` | GET | Authenticated | 200 |
| `/api/students/me` | GET | Student | 200 / 404 |
| `/api/students/eligible-accounts` | GET | Teacher | 200 bounded list |
| `/api/students` | GET | Teacher | 200 paginated |
| `/api/students/{id}` | GET | Teacher | 200 / 404 |
| `/api/students` | POST | Teacher | 201 |
| `/api/students/{id}` | PUT | Teacher | 200 / 404 / 409 |
| `/api/students/{id}` | DELETE | Teacher | 204 / 404 |
| `/api/teacher-invitations` | GET | Teacher issuer's invitation statuses | 200 |
| `/api/teacher-invitations` | POST | Teacher | 200 |
| `/api/teacher-invitations/{id}` | DELETE | Teacher | 204 / 404 / 409 |
| `/api/bootstrap/first-teacher` | POST | One-time bootstrap key | 201; 404 if disabled/wrong key; 409 if bootstrap complete |
| `/health` | GET | Public | 200 |

Registration JSON includes `name`, `dateOfBirth` (ISO `yyyy-MM-dd`), `designation`, `email`, `password`; the server always assigns the actual role. Teacher registration additionally requires `invitationCode`. The bootstrap route is only for initial local setup and is disabled unless a key is configured.

Teacher list supports `page` (default 1), `pageSize` (default 20, maximum 50), and `search` (maximum 100 characters). Student endpoints do not accept an owner ID for `/me`; ownership comes from the token subject.
