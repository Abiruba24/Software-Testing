# Lab 02 – Policy-based authorization

Add a policy named `CanManageProducts` that requires the role `Admin` OR a claim `permission=products.manage`.
Protect a controller action with `[Authorize(Policy = "CanManageProducts")]`.
Test a customer, admin and a user with the permission claim. Explain the difference between role and policy authorization.
