namespace Backend.Shared.Contracts;

public interface ITesteService
{
    Task<TesteResultadoContrato> ExecutarAsync(TesteEntradaContrato entrada, CancellationToken cancellationToken = default);
}
