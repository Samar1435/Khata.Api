# Multi-entity accounts

- One **User** (phone OTP login)
- Many **Entities**: `Personal` (auto-created) and `Business` (user-created)
- Active entity is a client-side switch; all party/entry/product APIs are scoped by `entityId`
- Sellers belong to a business entity
