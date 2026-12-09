using Backend.Application.Services;
using Backend.Shared.Contracts;
using Backend.Shared.Exceptions;
using Backend.Tests.Aplicacao;

// O domínio chama Tenant, o mesmo nome do namespace de testes de integração:
// o alias mantém as duas leituras possíveis.
using TenantEntidade = Backend.Domain.Entities.Tenant;

namespace Backend.Tests.Servicos;

public class TenantServiceTests
{
    private readonly RepositorioTenantFalso _repositorio = new();

    private readonly TenantService _service;

    public TenantServiceTests() => _service = new TenantService(_repositorio);

    private static TenantEntradaContrato EntradaValida(string? bucket = "tenant-0001")
        => new(IdEmpresa: 3, bucket, FlgAtivo: true);

    [Fact]
    public async Task CriarAsync_EntradaValida_PersisteERetornaOMapeamento()
    {
        var criado = await _service.CriarAsync(EntradaValida());

        Assert.Equal(1, criado.IdTenant);
        Assert.Equal(3, criado.IdEmpresa);
        Assert.Equal("tenant-0001", criado.Bucket);
    }

    [Fact]
    public async Task CriarAsync_EmpresaSemIdentificador_Rejeita()
    {
        await Assert.ThrowsAsync<RegraDeDominioException>(() => _service.CriarAsync(EntradaValida() with { IdEmpresa = 0 }));

        Assert.Empty(_repositorio.Banco.Linhas);
    }

    [Fact]
    public async Task CriarAsync_BucketMaiorQueOCampoSuporta_Rejeita()
    {
        await Assert.ThrowsAsync<RegraDeDominioException>(() => _service.CriarAsync(EntradaValida(new string('b', 101))));

        Assert.Empty(_repositorio.Banco.Linhas);
    }

    [Fact]
    public async Task CriarAsync_EmpresaJaTemTenant_RecebeMensagemDeNegocio()
    {
        _repositorio.Banco.FalhaAoEscrever = FabricaDeEntidades.Violacao(
            "ux_tenant_empresa", @"duplicate key value violates unique constraint ""ux_tenant_empresa""");

        var ex = await Assert.ThrowsAsync<ConflitoIntegridadeException>(() => _service.CriarAsync(EntradaValida()));

        Assert.Equal("Esta empresa já possui um tenant.", ex.Message);
    }

    [Fact]
    public async Task CriarAsync_EmpresaInexistente_RecebeMensagemDeNegocio()
    {
        _repositorio.Banco.FalhaAoEscrever = FabricaDeEntidades.ViolacaoDeVinculo("fk_tenant_empresa", "violates foreign key constraint");

        var ex = await Assert.ThrowsAsync<ConflitoIntegridadeException>(() => _service.CriarAsync(EntradaValida()));

        Assert.Equal("A empresa informada não existe.", ex.Message);
        Assert.Equal("CONFLITO_VINCULO", ex.Codigo);
    }

    [Fact]
    public async Task AtualizarAsync_TrocaBucketMantendoIdentidade()
    {
        _repositorio.Banco.Adicionar(new TenantEntidade(9, 3, "antigo", true, DateTimeOffset.UtcNow));

        var atual = await _service.AtualizarAsync(9, EntradaValida("novo"));

        Assert.Equal(9, atual.IdTenant);
        Assert.Equal("novo", atual.Bucket);
    }

    [Fact]
    public async Task AtualizarAsync_TenantInexistente_Reclama()
    {
        await Assert.ThrowsAsync<RegistroNaoEncontradoException>(() => _service.AtualizarAsync(77, EntradaValida()));
    }

    [Fact]
    public async Task ExcluirAsync_TenantSempreRecusado()
    {
        _repositorio.Banco.Adicionar(new TenantEntidade(9, 3, null, true, DateTimeOffset.UtcNow));

        var ex = await Assert.ThrowsAsync<OperacaoNaoPermitidaException>(() => _service.ExcluirAsync(9));

        Assert.Contains("Desative o registro", ex.Message, StringComparison.Ordinal);
        Assert.NotNull(_repositorio.Banco[9]);
    }

    [Fact]
    public async Task ListarAsync_RetornaTodosOsTenants()
    {
        _repositorio.Banco.Adicionar(new TenantEntidade(1, 1, null, true, DateTimeOffset.UtcNow));
        _repositorio.Banco.Adicionar(new TenantEntidade(2, 2, null, false, DateTimeOffset.UtcNow));

        var tenants = await _service.ListarAsync();

        Assert.Equal(2, tenants.Count);
    }
}
