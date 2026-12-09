using Backend.Application.Interfaces;
using Backend.Application.Mappers;
using Backend.Application.Validations;
using Backend.Domain.Entities;
using Backend.Shared.Contracts;
using Backend.Shared.Exceptions;

namespace Backend.Application.Services;

public sealed class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _repository;

    public UsuarioService(IUsuarioRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<UsuarioContrato>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var usuarios = await _repository.ListarAsync(cancellationToken);

        return [.. usuarios.Select(usuario => usuario.ParaContrato())];
    }

    public async Task<UsuarioContrato> ObterAsync(long idUsuario, CancellationToken cancellationToken = default)
    {
        return (await ObterExistenteAsync(idUsuario, cancellationToken)).ParaContrato();
    }

    public async Task<UsuarioContrato> CriarAsync(UsuarioEntradaContrato entrada, CancellationToken cancellationToken = default)
    {
        Validar(entrada);
        ValidarSenhaObrigatoria(entrada);

        var senhaHash = GerarHash(entrada.Senha!);
        var novo = entrada.ParaEntidade(senhaHash, DateTimeOffset.UtcNow);
        var usuario = await RestricoesBanco.ExecutarAsync(() => _repository.InserirAsync(novo, cancellationToken));

        return usuario.ParaContrato();
    }

    public async Task<UsuarioContrato> AtualizarAsync(long idUsuario, UsuarioEntradaContrato entrada, CancellationToken cancellationToken = default)
    {
        Validar(entrada);

        var atual = await ObterExistenteAsync(idUsuario, cancellationToken);
        var senhaHash = string.IsNullOrEmpty(entrada.Senha) ? null : GerarHash(entrada.Senha);
        var editado = atual.AplicarEdicao(idUsuario, entrada, senhaHash, DateTimeOffset.UtcNow);
        var usuario = await RestricoesBanco.ExecutarAsync(() => _repository.AtualizarAsync(editado, cancellationToken));

        return usuario.ParaContrato();
    }

    public async Task ExcluirAsync(long idUsuario, CancellationToken cancellationToken = default)
    {
        var removido = await RestricoesBanco.ExecutarAsync(() => _repository.ExcluirAsync(idUsuario, cancellationToken));

        if (!removido)
        {
            throw new RegistroNaoEncontradoException("usuário", idUsuario);
        }
    }

    private async Task<Usuario> ObterExistenteAsync(long idUsuario, CancellationToken cancellationToken)
    {
        return await _repository.ObterAsync(idUsuario, cancellationToken)
            ?? throw new RegistroNaoEncontradoException("usuário", idUsuario);
    }

    /// <summary>Aplica ck_usuarios_escopo e ck_usuarios_supremo antes de alcançar o banco.</summary>
    private static void Validar(UsuarioEntradaContrato entrada)
    {
        ArgumentNullException.ThrowIfNull(entrada);

        Validador.Obrigatorio(entrada.Nome, nameof(entrada.Nome));
        Validador.TamanhoMaximo(entrada.Nome, Usuario.TamanhoMaximoNome, nameof(entrada.Nome));
        Validador.Obrigatorio(entrada.Login, nameof(entrada.Login));
        Validador.TamanhoMaximo(entrada.Login, Usuario.TamanhoMaximoLogin, nameof(entrada.Login));

        var perfil = entrada.Perfil ?? PerfilUsuario.Padrao;
        Validador.Condicao(PerfilUsuario.EValido(perfil), $"Perfil inválido. Valores aceitos: {string.Join(", ", PerfilUsuario.Todos)}.");

        var semEscopo = entrada.IdTenant is null && entrada.IdEmpresa is null;
        var comEscopo = entrada.IdTenant is not null && entrada.IdEmpresa is not null;
        Validador.Condicao(semEscopo || comEscopo,
            "Informe tenant e empresa em conjunto, ou nenhum dos dois para o usuário supremo.");

        var ehSupremo = perfil == PerfilUsuario.Supremo;
        Validador.Condicao(ehSupremo == (entrada.IdEmpresa is null),
            "Somente o usuário sem empresa pode receber o perfil SUPREMO.");
    }

    private static void ValidarSenhaObrigatoria(UsuarioEntradaContrato entrada)
    {
        Validador.Obrigatorio(entrada.Senha, "senha");
        Validador.Condicao(
            entrada.Senha!.Length >= Usuario.TamanhoMinimoSenha,
            $"A senha deve ter ao menos {Usuario.TamanhoMinimoSenha} caracteres.");
    }

    private static string GerarHash(string senha) => BCrypt.Net.BCrypt.HashPassword(senha);
}
