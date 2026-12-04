# Assignment 1 Reuse Review

## Inspected source

`StudentRecordManagement_1.zip` was inspected before Assignment 2 changes. The archive contains an ASP.NET Core API, AngularJS 1.8.x client served from `wwwroot`, direct SQL Server ADO.NET persistence, SQL scripts, Postman collection, documentation, CI configuration, and test projects.

## Reuse decisions

| Assignment 1 material | Decision | Reason |
|---|---|---|
| Student record concepts and CRUD workflow | Reused as domain inspiration | Compatible with the Assignment 2 product scope |
| Input validation and normalized identifiers | Reused as design guidance | Compatible and useful for consistency/uniqueness |
| JWT and role-aware API patterns | Re-evaluated and implemented in Assignment 2 | Assignment 2 requires server-enforced Student/Teacher authorization and actual logout revocation |
| Synthetic seed/evaluator workflow | Reused as operational guidance | Compatible with local Windows evaluation |
| Postman/API documentation approach | Reused as documentation guidance | Compatible with API verification |
| AngularJS UI and AngularJS libraries | Not reused | Assignment 2 mandates React |
| Direct ADO.NET repository persistence and SQL DDL as schema authority | Not reused | Assignment 2 mandates EF Core Code First migrations |
| Assignment 1 solution/project files | Not copied | Different architecture and dependency baseline |

## Compatibility boundary

Assignment 1 was treated as an inspiration and reference archive, not as an implementation base. Assignment 2 source remains independently structured around Domain, Application, Infrastructure, ASP.NET Core API, React, EF Core migrations, and its own test projects. No Assignment 1 credentials, machine-specific configuration, database files, or generated artifacts are carried into the Assignment 2 package.
