# Offline sync contract

## Push `POST /api/v1/sync/push`

```json
{
  "entityId": "...",
  "changes": [
    {
      "tableName": "parties",
      "clientId": "...",
      "serverId": null,
      "payloadJson": "{}",
      "updatedAtUtc": "2026-07-25T00:00:00Z",
      "isDeleted": false
    }
  ]
}
```

## Pull `GET /api/v1/sync/pull?entityId=&since=`

Returns changes with `sync_version > since`.

Conflict policy (MVP): last-write-wins by `updatedAtUtc`.
