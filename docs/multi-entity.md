# Multi-entity model

One user login owns many **entities**:

- Exactly one bootstrap **Personal** entity (created on first OTP verify)
- Zero or more **Business** entities

Active entity is a client-side selection. All parties, entries, products, sellers, and stock movements are scoped by `entityId`.

Sellers and inventory stock movements are intended for business entities; personal ledgers typically use parties + dues only.
