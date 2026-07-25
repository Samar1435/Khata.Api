# Offline sync

## Contract

- `POST /api/v1/sync/push` with `{ entityId, changes[] }`
- `GET /api/v1/sync/pull?entityId=&since=`

Each change:

```json
{
  "tableName": "parties|ledger_entries|products|sellers|stock_movements",
  "clientId": "uuid",
  "serverId": "uuid|null",
  "payloadJson": "{}",
  "updatedAtUtc": "2026-07-25T00:00:00Z",
  "isDeleted": false
}
```

## Conflict policy

Last-write-wins by `updatedAtUtc`. Server assigns a new `syncVersion` on accept.

## Mobile flow

1. Write locally (SQLite)
2. Enqueue into `pending_sync`
3. On connectivity: push batch → clear accepted pending → pull delta → apply
