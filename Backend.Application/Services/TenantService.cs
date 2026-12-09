using Backend.Application.Interfaces;
using Backend.Application.Mappers;
using Backend.Application.Validations;
using Backend.Domain.Entities;
using Backend.Shared.Contracts;
using Backend.Shared.Exceptions;

namespace Backend.Application.Services;

public sealed class TenantService : ITenantService
{
    private readonly ITenantRepository _repository;

    public TenantService(ITenantRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<TenantContrato>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var tenants = await _repository.ListarAsync(cancellationToken);

        return [.. tenants.Select(tenant => tenant.ParaContrato())];
    }

    public async Task<TenantContrato> ObterAsync(long idTenant, CancellationToken cancellationToken = default)
    {
        return (await ObterExistenteAsync(idTenant, cancellationToken)).ParaContrato();
    }

    public async Task<TenantContrato> CriarAsync(TenantEntradaContrato entrada, CancellationToken cancellationToken = default)
    {
        Validar(entrada);

        var tenant = await RestricoesBanco.ExecutarAsync(
            () => _repository.InserirAsync(entrada.ParaEntidade(DateTimeOffset.UtcNow), cancellationToken));

        return tenant.ParaContrato();
    }

    public async Task<TenantContrato> AtualizarAsync(long idTenant, TenantEntradaContrato entrada, CancellationToken cancellationToken = default)
    {
        Validar(entrada);

        var atual = await ObterExistenteAsync(idTenant, cancellationToken);
        var editado = atual.AplicarEdicao(idTenant, entrada);
        var tenant = await RestricoesBanco.ExecutarAsync(() => _repository.AtualizarAsync(editado, cancellationToken));

        return tenant.ParaContrato();
    }

    public Task ExcluirAsync(long idTenant, CancellationToken cancellationToken = default)
    {
        throw new OperacaoNaoPermitidaException(
            "Tenant não pode ser excluído. Desative o registro (flgAtivo = false) para preservar projetos, vínculos e usuários.");
    }

    private async Task<Tenant> ObterExistenteAsync(long idTenant, CancellationToken cancellationToken)
    {
        return await _repository.ObterAsync(idTenant, cancellationToken)
            ?? throw new RegistroNaoEncontradoException("tenant", idTenant);
    }

    private static void Validar(TenantEntradaContrato entrada)
    {
        ArgumentNullException.ThrowIfNull(entrada);

        Validador.Condicao(entrada.IdEmpresa > 0, "O identificador da empresa é obrigatório.");
        Validador.TamanhoMaximo(entrada.Bucket, Tenant.TamanhoMaximoBucket, nameof(entrada.Bucket));
    }
}
