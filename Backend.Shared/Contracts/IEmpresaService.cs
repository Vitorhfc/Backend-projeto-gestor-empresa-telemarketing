namespace Backend.Shared.Contracts;

public interface IEmpresaService
{
    Task<IReadOnlyList<EmpresaContrato>> ListarAsync(CancellationToken cancellationToken = default);

    Task<EmpresaContrato> ObterAsync(long idEmpresa, CancellationToken cancellationToken = default);

    Task<EmpresaContrato> CriarAsync(EmpresaEntradaContrato entrada, CancellationToken cancellationToken = default);

    Task<EmpresaContrato> AtualizarAsync(long idEmpresa, EmpresaEntradaContrato entrada, CancellationToken cancellationToken = default);

    Task ExcluirAsync(long idEmpresa, CancellationToken cancellationToken = default);
}
