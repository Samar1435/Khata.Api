using Khata.Api.Application.Ports;
using Khata.Api.Domain.Enums;
using Khata.Api.Infrastructure.PersistentAdapters.PostgreSQL;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Khata.Api.Infrastructure.Pdf;

public class PartyStatementPdfService : IPdfService
{
    private readonly KhataDbContext _dbContext;

    public PartyStatementPdfService(KhataDbContext dbContext)
    {
        _dbContext = dbContext;
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public async Task<byte[]> GeneratePartyStatementAsync(Guid entityId, Guid partyId, CancellationToken cancellationToken)
    {
        var party = await _dbContext.Parties
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == partyId && p.EntityId == entityId && !p.IsDeleted, cancellationToken)
            .ConfigureAwait(false);

        var entries = await _dbContext.LedgerEntries
            .AsNoTracking()
            .Where(e => e.EntityId == entityId && e.PartyId == partyId && !e.IsDeleted)
            .OrderBy(e => e.EntryDateUtc)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var partyName = party?.Name ?? "Unknown";
        var balance = party?.Balance ?? 0m;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(40);
                page.Header().Text($"Statement — {partyName}").SemiBold().FontSize(18);
                page.Content().Column(col =>
                {
                    col.Item().Text($"Balance: {balance:0.00}");
                    col.Item().PaddingVertical(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                    foreach (var entry in entries)
                    {
                        var type = entry.EntryType == EntryType.Gave ? "Gave" : "Got";
                        col.Item().Text($"{entry.EntryDateUtc:yyyy-MM-dd}  {type}  {entry.Amount:0.00}  {entry.Note}");
                    }
                });
                page.Footer().AlignCenter().Text("Khata — Personal & Business Manager");
            });
        });

        return document.GeneratePdf();
    }
}
