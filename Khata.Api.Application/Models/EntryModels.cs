using Khata.Api.Domain.Enums;

namespace Khata.Api.Application.Models;

public class LedgerEntryDto
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public Guid EntityId { get; set; }
    public Guid PartyId { get; set; }
    public EntryType EntryType { get; set; }
    public decimal Amount { get; set; }
    public string? Note { get; set; }
    public DateTime EntryDateUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public long SyncVersion { get; set; }
}

public class CreateLedgerEntryRequest
{
    public Guid ClientId { get; set; }
    public Guid EntityId { get; set; }
    public Guid PartyId { get; set; }
    public EntryType EntryType { get; set; }
    public decimal Amount { get; set; }
    public string? Note { get; set; }
    public DateTime EntryDateUtc { get; set; }
}
