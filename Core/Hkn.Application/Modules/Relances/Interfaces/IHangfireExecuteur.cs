namespace Hkn.Application.Modules.Relances.Interfaces;
public interface IHangfireExecuteur
{
    Task ExecuteRelance(Guid id, CancellationToken cancellationToken);
}
