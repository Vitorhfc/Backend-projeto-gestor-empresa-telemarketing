using Backend.Application.Interfaces;
using Backend.Application.Mappers;
using Backend.Application.Validations;
using Backend.Domain.Entities;
using Backend.Shared.Contracts;
using Backend.Shared.Exceptions;

namespace Backend.Application.Services;

public sealed class TenantClienteService : ITenantClienteService
{
    private readonly ITenantClienteRepository _repository;

    public TenantClienteService(ITenantClienteRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<TenantClienteContrato>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var vinculos = await _repository.ListarAsync(cancellationToken);

        return [.. vinculos.Select(vinculo => vinculo.ParaContrato())];
    }

    public async Task<TenantClienteContrato> ObterAsync(long idTenantCliente, CancellationToken cancellationToken = default)
    {
        return (await ObterExistenteAsync(idTenantCliente, cancellationToken)).ParaContrato();
    }

    public async Task<TenantClienteContrato> CriarAsync(TenantClienteEntradaContrato entrada, CancellationToken cancellationToken = default)
    {
        Validar(entrada);

        var vinculo = await RestricoesBanco.ExecutarAsync(
            () => _repository.InserirAsync(entrada.ParaEntidade(DateTimeOffset.UtcNow), cancellationToken));

        return vinculo.ParaContrato();
    }

    public async Task<TenantClienteContrato> AtualizarAsync(long idTenantCliente, TenantClienteEntradaContrato entrada, CancellationToken cancellationToken = default)
    {
        Validar(entrada);

        var atual = await ObterExistenteAsync(idTenantCliente, cancellationToken);
        var editado = atual.AplicarEdicao(idTenantCliente, entrada);
        var vinculo = await RestricoesBanco.ExecutarAsync(() => _repository.AtualizarAsync(editado, cancellationToken));

        return vinculo.ParaContrato();
    }

    public async Task ExcluirAsync(long idTenantCliente, CancellationToken cancellationToken = default)
    {
        var removido = await RestricoesBanco.ExecutarAsync(() => _repository.ExcluirAsync(idTenantCliente, cancellationToken));

        if (!removido)
        {
            throw new RegistroNaoEncontradoException("vínculo tenant-cliente", idTenantCliente);
        }
    }

    private async Task<TenantCliente> ObterExistenteAsync(long idTenantCliente, CancellationToken cancellationToken)
    {
        return await _repository.ObterAsync(idTenantCliente, cancellationToken)
            ?? throw new RegistroNaoEncontradoException("vínculo tenant-cliente", idTenantCliente);
    }

    private static void Validar(TenantClienteEntradaContrato entrada)
    {
        ArgumentNullException.ThrowIfNull(entrada);

        Validador.Condicao(entrada.IdTenant > 0, "O identificador do tenant é obrigatório.");
        Validador.Condicao(entrada.IdEmpresa > 0, "O identificador da empresa é obrigatório.");
    }
}
