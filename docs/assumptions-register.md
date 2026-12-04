# Assumptions register

| ID | Assumption | Reason / impact |
|---|---|---|
| ASM-01 | Student fields are StudentNumber, Department, Program, YearOfStudy | Source does not define record fields; these are minimal operational attributes. |
| ASM-02 | Student registration creates a minimal linked record | Satisfies the one-to-one account link; initial academic fields are Undeclared/year 1 and Teacher-editable. |
| ASM-03 | Student number is generated at registration | Avoids adding an unrequested registration field; teacher may correct it. |
| ASM-04 | Teacher can read all student records | Approved interpretation in master spec. |
| ASM-05 | Deleting a record leaves account active | Avoids cascading identity deletion; student `/me` returns 404 until a record is re-linked. |
| ASM-06 | Bootstrap endpoint provisions the first Teacher | Invitation issuance must be protected, but the system needs one trusted initial issuer. Endpoint requires a configured one-time secret and refuses after first Teacher exists. |
| ASM-07 | Bearer JWT in sessionStorage | Matches Authorization header requirement; token is not persistent across browser sessions but remains exposed to same-origin JS. |
| ASM-08 | 20-minute access token and per-process rate limits | Local assignment scale; multi-instance deployments require distributed revocation/rate-limit state. |
