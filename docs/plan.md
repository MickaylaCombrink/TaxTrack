# TaxTrack (practice project, made-up data)

## user stories
1. As a taxpayer, I want to register and log in.
2. As a taxpayer, I want to capture income and deductions.
3. As a taxpayer, I want to submit my return.
4. As a taxpayer, I want to see my estimated refund or amount owing.
5. As a reviewer, I want to approve or reject a return with a reason.

## Tables
- Users: Id, Name, Email, PasswordHash, Role
- TaxReturns: Id, UserId, TaxYear, Deductions, Status
- IncomeItems: Id, TaxReturnId, Source, Amount
- StatusHistory: Id, TaxReturnId, Status, Reason, ChangedAt
