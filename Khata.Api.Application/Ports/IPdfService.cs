namespace Khata.Api.Application.Ports;

public interface IPdfService
{
    Task<byte[]> GeneratePartyStatementAsync(Guid entityId, Guid partyId, CancellationToken cancellationToken);
}
