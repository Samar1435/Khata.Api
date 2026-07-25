namespace Khata.Api.Application.Models;

public class SyncPushRequest
{
    public Guid EntityId { get; set; }
    public IReadOnlyList<SyncChangeItem> Changes { get; set; } = Array.Empty<SyncChangeItem>();
}

public class SyncChangeItem
{
    public string TableName { get; set; } = string.Empty;
    public Guid ClientId { get; set; }
    public Guid? ServerId { get; set; }
    public string PayloadJson { get; set; } = "{}";
    public DateTime UpdatedAtUtc { get; set; }
    public bool IsDeleted { get; set; }
}

public class SyncPushResponse
{
    public IReadOnlyList<SyncAckItem> Accepted { get; set; } = Array.Empty<SyncAckItem>();
    public IReadOnlyList<SyncConflictItem> Conflicts { get; set; } = Array.Empty<SyncConflictItem>();
}

public class SyncAckItem
{
    public Guid ClientId { get; set; }
    public Guid ServerId { get; set; }
    public long SyncVersion { get; set; }
}

public class SyncConflictItem
{
    public Guid ClientId { get; set; }
    public Guid ServerId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string ServerPayloadJson { get; set; } = "{}";
}

public class SyncPullResponse
{
    public Guid EntityId { get; set; }
    public long Cursor { get; set; }
    public IReadOnlyList<SyncChangeItem> Changes { get; set; } = Array.Empty<SyncChangeItem>();
}
