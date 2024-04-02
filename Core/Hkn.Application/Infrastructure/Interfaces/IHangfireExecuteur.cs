namespace Hkn.Application.Infrastructure.Interfaces;
public interface IHangfireExecuteur
{
    Task ExecuteRelance(Guid id, CancellationToken cancellationToken);
}
