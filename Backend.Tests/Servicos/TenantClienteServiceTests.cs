using Backend.Application.Services;
using Backend.Shared.Contracts;
using Backend.Shared.Exceptions;
using Backend.Tests.Aplicacao;

namespace Backend.Tests.Servicos;

public class TenantClienteServiceTests
{
    private readonly RepositorioTenantClienteFalso _repositorio = new();

    private readonly TenantClienteService _service;

    public TenantClienteServiceTests() => _service = new TenantClienteService(_repositorio);

    private static TenantClienteEntradaContrato EntradaValida(long idTenant = 1, long idEmpresa = 4)
        => new(idTenant, idEmpresa, FlgAtivo: true);

    [Fact]
    public async Task CriarAsync_VinculoValido_Persiste()
    {
        var criado = await _service.CriarAsync(EntradaValida());

        Assert.Equal(1, criado.IdTenantCliente);
        Assert.Equal(1, criado.IdTenant);
        Assert.Equal(4, criado.IdEmpresa);
    }

    [Theory]
    [InlineData(0, 4)]
    [InlineData(1, 0)]
    public async Task CriarAsync_ParSemIdentificador_Rejeita(long idTenant, long idEmpresa)
    {
        await Assert.ThrowsAsync<RegraDeDominioException>(() => _service.CriarAsync(EntradaValida(idTenant, idEmpresa)));

        Assert.Empty(_repositorio.Banco.Linhas);
    }

    [Fact]
    public async Task CriarAsync_ParJaVinculado_RecebeMensagemDeNegocio()
    {
        _repositorio.Banco.FalhaAoEscrever = FabricaDeEntidades.Violacao(
            "ux_tenantcli_par", @"duplicate key value violates unique constraint ""ux_tenantcli_par""");

        var ex = await Assert.ThrowsAsync<ConflitoIntegridadeException>(() => _service.CriarAsync(EntradaValida()));

        Assert.Equal("Esta empresa já é cliente deste tenant.", ex.Message);
    }

    [Fact]
    public async Task CriarAsync_EmpresaNaoEClienteDesteTenant_RecebeMensagemDeVinculo()
    {
        _repositorio.Banco.FalhaAoEscrever = FabricaDeEntidades.ViolacaoDeVinculo("fk_tenantcli_empresa", "violates foreign key constraint");

        var ex = await Assert.ThrowsAsync<ConflitoIntegridadeException>(() => _service.CriarAsync(EntradaValida()));

        Assert.Equal("CONFLITO_VINCULO", ex.Codigo);
        Assert.Equal("A empresa informada não existe.", ex.Message);
    }

    [Fact]
    public async Task AtualizarAsync_DesativarOVinculoPreservaHistorico()
    {
        _repositorio.Banco.Adicionar(FabricaDeEntidades.Vinculo(id: 6));

        var atual = await _service.AtualizarAsync(6, new TenantClienteEntradaContrato(1, 2, FlgAtivo: false));

        Assert.False(atual.FlgAtivo);
        Assert.Equal(6, atual.IdTenantCliente);
    }

    [Fact]
    public async Task AtualizarAsync_VinculoInexistente_Reclama()
    {
        await Assert.ThrowsAsync<RegistroNaoEncontradoException>(() => _service.AtualizarAsync(6, EntradaValida()));
    }

    [Fact]
    public async Task ExcluirAsync_VinculoExistente_RemoveFisicamente()
    {
        _repositorio.Banco.Adicionar(FabricaDeEntidades.Vinculo(id: 6));

        await _service.ExcluirAsync(6);

        Assert.Null(_repositorio.Banco[6]);
    }

    [Fact]
    public async Task ExcluirAsync_VinculoInexistente_Reclama()
    {
        await Assert.ThrowsAsync<RegistroNaoEncontradoException>(() => _service.ExcluirAsync(6));
    }

    [Fact]
    public async Task ListarAsync_RetornaTodosOsVinculos()
    {
        _repositorio.Banco.Adicionar(FabricaDeEntidades.Vinculo(id: 1));
        _repositorio.Banco.Adicionar(FabricaDeEntidades.Vinculo(id: 2));

        var vinculos = await _service.ListarAsync();

        Assert.Equal(2, vinculos.Count);
    }
}
