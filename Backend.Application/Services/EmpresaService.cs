using System.Text.RegularExpressions;
using Backend.Application.Interfaces;
using Backend.Application.Mappers;
using Backend.Application.Validations;
using Backend.Domain.Entities;
using Backend.Shared.Contracts;
using Backend.Shared.Exceptions;

namespace Backend.Application.Services;

public sealed class EmpresaService : IEmpresaService
{
    private readonly IEmpresaRepository _repository;

    public EmpresaService(IEmpresaRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<EmpresaContrato>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var empresas = await _repository.ListarAsync(cancellationToken);

        return [.. empresas.Select(empresa => empresa.ParaContrato())];
    }

    public async Task<EmpresaContrato> ObterAsync(long idEmpresa, CancellationToken cancellationToken = default)
    {
        return (await ObterExistenteAsync(idEmpresa, cancellationToken)).ParaContrato();
    }

    public async Task<EmpresaContrato> CriarAsync(EmpresaEntradaContrato entrada, CancellationToken cancellationToken = default)
    {
        Validar(entrada);

        var empresa = await RestricoesBanco.ExecutarAsync(
            () => _repository.InserirAsync(entrada.ParaEntidade(DateTimeOffset.UtcNow), cancellationToken));

        return empresa.ParaContrato();
    }

    public async Task<EmpresaContrato> AtualizarAsync(long idEmpresa, EmpresaEntradaContrato entrada, CancellationToken cancellationToken = default)
    {
        Validar(entrada);

        var atual = await ObterExistenteAsync(idEmpresa, cancellationToken);
        var editada = atual.AplicarEdicao(idEmpresa, entrada, DateTimeOffset.UtcNow);
        var empresa = await RestricoesBanco.ExecutarAsync(() => _repository.AtualizarAsync(editada, cancellationToken));

        return empresa.ParaContrato();
    }

    public Task ExcluirAsync(long idEmpresa, CancellationToken cancellationToken = default)
    {
        throw new OperacaoNaoPermitidaException(
            "Empresa não pode ser excluída. Desative o registro (flgAtivo = false) para preservar tenant, vínculos e usuários relacionados.");
    }

    private async Task<Empresa> ObterExistenteAsync(long idEmpresa, CancellationToken cancellationToken)
    {
        return await _repository.ObterAsync(idEmpresa, cancellationToken)
            ?? throw new RegistroNaoEncontradoException("empresa", idEmpresa);
    }

    private static void Validar(EmpresaEntradaContrato entrada)
    {
        ArgumentNullException.ThrowIfNull(entrada);

        Validador.Obrigatorio(entrada.RazaoSocial, nameof(entrada.RazaoSocial));
        Validador.TamanhoMaximo(entrada.RazaoSocial, Empresa.TamanhoMaximoRazaoSocial, nameof(entrada.RazaoSocial));
        Validador.TamanhoMaximo(entrada.NomeFantasia, Empresa.TamanhoMaximoNomeFantasia, nameof(entrada.NomeFantasia));
        Validador.TamanhoMaximo(entrada.Email, Empresa.TamanhoMaximoEmail, nameof(entrada.Email));
        Validador.TamanhoMaximo(entrada.Telefone, Empresa.TamanhoMaximoTelefone, nameof(entrada.Telefone));

        Validador.Condicao(
            entrada.Cnpj is null || Regex.IsMatch(entrada.Cnpj, Empresa.PatternCnpj, RegexOptions.NonBacktracking),
            "O CNPJ deve conter exatamente 14 dígitos, quando informado.");
    }
}
