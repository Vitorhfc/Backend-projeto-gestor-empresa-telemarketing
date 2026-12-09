using System.Text.Json;
using Backend.Application.Services;
using Backend.Domain.Entities;
using Backend.Shared.Contracts;
using Backend.Shared.Exceptions;
using Backend.Tests.Aplicacao;

namespace Backend.Tests.Servicos;

public class UsuarioServiceTests
{
    private const string Senha = "senha-super-secreta-9";

    private readonly RepositorioUsuarioFalso _repositorio = new();

    private readonly UsuarioService _service;

    public UsuarioServiceTests() => _service = new UsuarioService(_repositorio);

    private static UsuarioEntradaContrato EntradaValida(string? senha = Senha)
        => new(IdTenant: 1, IdEmpresa: 2, Nome: "João Operador", Login: "joao", Senha: senha, Perfil: PerfilUsuario.Operador, FlgAtivo: true);

    [Fact]
    public async Task CriarAsync_GuardaSomenteOHashEENaoDevolveACredencial()
    {
        var criado = await _service.CriarAsync(EntradaValida());

        var gravado = _repositorio.Banco[criado.IdUsuario]!;
        Assert.DoesNotContain(Senha, gravado.SenhaHash, StringComparison.Ordinal);
        Assert.StartsWith("$2", gravado.SenhaHash, StringComparison.Ordinal);
        Assert.True(BCrypt.Net.BCrypt.Verify(Senha, gravado.SenhaHash));

        var json = JsonSerializer.Serialize(criado);
        Assert.DoesNotContain(Senha, json, StringComparison.Ordinal);
        Assert.DoesNotContain("Senha", json, StringComparison.Ordinal);
        Assert.DoesNotContain("Hash", json, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1234567")]
    public async Task CriarAsync_SenhaAusenteOuCurta_RejeitaAntesDeGravar(string? senha)
    {
        await Assert.ThrowsAsync<RegraDeDominioException>(() => _service.CriarAsync(EntradaValida(senha)));

        Assert.Empty(_repositorio.Banco.Linhas);
    }

    [Fact]
    public async Task CriarAsync_TenantSemEmpresa_RejeitaPelaRegraDeEscopo()
    {
        var ex = await Assert.ThrowsAsync<RegraDeDominioException>(() =>
            _service.CriarAsync(EntradaValida() with { IdEmpresa = null }));

        Assert.Contains("tenant e empresa", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CriarAsync_SupremoComEmpresa_RejeitaPelaRegraDePerfil()
    {
        await Assert.ThrowsAsync<RegraDeDominioException>(() =>
            _service.CriarAsync(EntradaValida() with { Perfil = PerfilUsuario.Supremo }));

        Assert.Empty(_repositorio.Banco.Linhas);
    }

    [Fact]
    public async Task CriarAsync_SupremoSemEmpresa_AceitoComOHashCorreto()
    {
        var criado = await _service.CriarAsync(new UsuarioEntradaContrato(
            IdTenant: null, IdEmpresa: null, Nome: "Raiz", Login: "raiz",
            Senha: Senha, Perfil: PerfilUsuario.Supremo, FlgAtivo: true));

        Assert.Equal(PerfilUsuario.Supremo, criado.Perfil);
        Assert.Null(criado.IdEmpresa);
    }

    [Fact]
    public async Task CriarAsync_PerfilForaDaLista_Rejeita()
    {
        await Assert.ThrowsAsync<RegraDeDominioException>(() =>
            _service.CriarAsync(EntradaValida() with { Perfil = "ESTAGIARIO" }));
    }

    [Fact]
    public async Task AtualizarAsync_SemSenhaNova_MantemOHashAnterior()
    {
        _repositorio.Banco.Adicionar(FabricaDeEntidades.Usuario(id: 5, senhaHash: "hash-que-precisa-sobreviver"));

        await _service.AtualizarAsync(5, EntradaValida(senha: null) with { Nome = "João Editado" });

        Assert.Equal("hash-que-precisa-sobreviver", _repositorio.Banco[5]!.SenhaHash);
        Assert.Equal("João Editado", _repositorio.Banco[5]!.Nome);
    }

    [Fact]
    public async Task AtualizarAsync_ComSenhaNova_TrocaOHash()
    {
        _repositorio.Banco.Adicionar(FabricaDeEntidades.Usuario(id: 5));

        await _service.AtualizarAsync(5, EntradaValida(senha: "nova-senha-123"));

        var gravado = _repositorio.Banco[5]!;
        Assert.NotEqual("hash-antigo", gravado.SenhaHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("nova-senha-123", gravado.SenhaHash));
    }

    [Fact]
    public async Task ExcluirAsync_VinculoInexistente_ReclamaEmTermosDeNaoEncontrado()
    {
        await Assert.ThrowsAsync<RegistroNaoEncontradoException>(() => _service.ExcluirAsync(404));
    }

    [Fact]
    public async Task ExcluirAsync_RegistroExistente_RemoveFisicamente()
    {
        _repositorio.Banco.Adicionar(FabricaDeEntidades.Usuario(id: 5));

        await _service.ExcluirAsync(5);

        Assert.Empty(_repositorio.Banco.Linhas);
    }

    [Fact]
    public async Task CriarAsync_LoginRepetidoNaMesmaEmpresa_ViraConflitoTraduzido()
    {
        _repositorio.Banco.FalhaAoEscrever = FabricaDeEntidades.Violacao(
            "ux_usuarios_empresa_login",
            @"duplicate key value violates unique constraint ""ux_usuarios_empresa_login""");

        var ex = await Assert.ThrowsAsync<ConflitoIntegridadeException>(() => _service.CriarAsync(EntradaValida()));

        Assert.Equal("Já existe um usuário com este login nesta empresa.", ex.Message);
    }

    [Fact]
    public async Task CriarAsync_TenantInexistente_ViraConflitoDeVinculo()
    {
        _repositorio.Banco.FalhaAoEscrever = FabricaDeEntidades.ViolacaoDeVinculo(
            "fk_usuarios_tenant", "violates foreign key constraint");

        var ex = await Assert.ThrowsAsync<ConflitoIntegridadeException>(() => _service.CriarAsync(EntradaValida()));

        Assert.Equal("CONFLITO_VINCULO", ex.Codigo);
        Assert.Equal("O tenant informado não existe.", ex.Message);
    }
}
