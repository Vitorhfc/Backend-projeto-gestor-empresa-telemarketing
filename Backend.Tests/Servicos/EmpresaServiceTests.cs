using Backend.Application.Services;
using Backend.Shared.Contracts;
using Backend.Shared.Exceptions;
using Backend.Tests.Aplicacao;

namespace Backend.Tests.Servicos;

public class EmpresaServiceTests
{
    private readonly RepositorioEmpresaFalso _repositorio = new();

    private readonly EmpresaService _service;

    public EmpresaServiceTests() => _service = new EmpresaService(_repositorio);

    private static EmpresaEntradaContrato EntradaValida(string? cnpj = "12345678901234")
        => new("Empresa Nova LTDA", "Nova", cnpj, "contato@nova.com.br", "1130004000", FlgAtivo: true);

    [Fact]
    public async Task CriarAsync_EntradaValida_GeraIdentidadeEConvertaParaContrato()
    {
        var criado = await _service.CriarAsync(EntradaValida());

        Assert.Equal(1, criado.IdEmpresa);
        Assert.Equal("Empresa Nova LTDA", criado.RazaoSocial);
        Assert.Equal(criado.DtCriacao, criado.DtAtualizacao);
        Assert.Single(_repositorio.Banco.Linhas);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CriarAsync_RazaoSocialVazia_RejeitaSemTocarNoBanco(string? razaoSocial)
    {
        var ex = await Assert.ThrowsAsync<RegraDeDominioException>(() =>
            _service.CriarAsync(EntradaValida() with { RazaoSocial = razaoSocial! }));

        Assert.Equal("REGRA_DE_DOMINIO", ex.Codigo);
        Assert.Empty(_repositorio.Banco.Linhas);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("1234567890123A")]
    [InlineData("123456789012345")]
    public async Task CriarAsync_CnpjForaDoPadraoReconhecido_RejeitaAntesDoBanco(string cnpj)
    {
        await Assert.ThrowsAsync<RegraDeDominioException>(() => _service.CriarAsync(EntradaValida(cnpj)));

        Assert.Empty(_repositorio.Banco.Linhas);
    }

    [Fact]
    public async Task CriarAsync_CnpjNulo_EPermitidoPeloEsquema()
    {
        var criado = await _service.CriarAsync(EntradaValida(cnpj: null));

        Assert.Null(criado.Cnpj);
    }

    [Fact]
    public async Task CriarAsync_RestricaoDeUnicidadeTraduzidaParaLinguagemDeNegocio()
    {
        _repositorio.Banco.FalhaAoEscrever = FabricaDeEntidades.Violacao(
            "ux_empresa_cnpj",
            @"duplicate key value violates unique constraint ""ux_empresa_cnpj""");

        var ex = await Assert.ThrowsAsync<ConflitoIntegridadeException>(() => _service.CriarAsync(EntradaValida()));

        Assert.Equal("O CNPJ já está cadastrado em outra empresa.", ex.Message);
        Assert.Equal("ux_empresa_cnpj", ex.Restricao);
        Assert.DoesNotContain("duplicate key", ex.Message);
    }

    [Fact]
    public async Task ObterAsync_RegistroInexistente_ReclamaEmTermosDeNaoEncontrado()
    {
        var ex = await Assert.ThrowsAsync<RegistroNaoEncontradoException>(() => _service.ObterAsync(99));

        Assert.Equal("REGISTRO_NAO_ENCONTRADO", ex.Codigo);
    }

    [Fact]
    public async Task ObterAsync_RegistroExistente_DevolveOMapeamentoCompleto()
    {
        _repositorio.Banco.Adicionar(FabricaDeEntidades.Empresa(id: 7, cnpj: "00000000000000"));

        var obtida = await _service.ObterAsync(7);

        Assert.Equal(7, obtida.IdEmpresa);
        Assert.Equal("Empresa Antiga", obtida.RazaoSocial);
        Assert.Equal("00000000000000", obtida.Cnpj);
    }

    [Fact]
    public async Task AtualizarAsync_SubstituiOSCamposEditaveisMantendoACriacao()
    {
        _repositorio.Banco.Adicionar(FabricaDeEntidades.Empresa(id: 7));

        var atual = await _service.AtualizarAsync(7, EntradaValida() with { RazaoSocial = "Empresa Editada" });

        Assert.Equal(7, atual.IdEmpresa);
        Assert.Equal("Empresa Editada", atual.RazaoSocial);
        Assert.Equal(new DateTimeOffset(2026, 1, 10, 12, 0, 0, TimeSpan.Zero), atual.DtCriacao);
        Assert.True(atual.DtAtualizacao > atual.DtCriacao);
    }

    [Fact]
    public async Task AtualizarAsync_RegistroInexistente_NaoCriaNada()
    {
        await Assert.ThrowsAsync<RegistroNaoEncontradoException>(() => _service.AtualizarAsync(42, EntradaValida()));

        Assert.Empty(_repositorio.Banco.Linhas);
    }

    [Fact]
    public async Task ExcluirAsync_EmpresaSempreRecusadaEPreservaOLinha()
    {
        _repositorio.Banco.Adicionar(FabricaDeEntidades.Empresa(id: 7));

        var ex = await Assert.ThrowsAsync<OperacaoNaoPermitidaException>(() => _service.ExcluirAsync(7));

        Assert.Equal("OPERACAO_NAO_PERMITIDA", ex.Codigo);
        Assert.NotNull(_repositorio.Banco[7]);
    }

    [Fact]
    public async Task ListarAsync_ConverteTodosOsRegistros()
    {
        _repositorio.Banco.Adicionar(FabricaDeEntidades.Empresa(id: 1));
        _repositorio.Banco.Adicionar(FabricaDeEntidades.Empresa(id: 2));

        var empresas = await _service.ListarAsync();

        Assert.Equal(2, empresas.Count);
        Assert.All(empresas, empresa => Assert.Equal("Empresa Antiga", empresa.RazaoSocial));
    }
}
