using System.Reflection;
using Backend.Api.DTOs.Requests;
using Backend.Api.DTOs.Responses;
using Backend.Api.Mappers;
using Backend.Shared.Contracts;

namespace Backend.Tests.Api;

/// <summary>
/// A fronteira da API é feita de DTOs próprios e mapeamento explícito. Estes testes
/// travam a drift: se uma coluna nova aparecer no contrato, o mapper deixa de fechar
/// e a resposta passa a expor um campo que ninguém revisou.
/// </summary>
public class MapeamentoDeFronteiraApiTests
{
    [Theory]
    [InlineData(typeof(EmpresaResponseDto))]
    [InlineData(typeof(TenantResponseDto))]
    [InlineData(typeof(TenantClienteResponseDto))]
    [InlineData(typeof(UsuarioResponseDto))]
    public void RespostaDaApi_NuncaCarregaCampoDeCredencial(Type dto)
    {
        var nomes = dto.GetProperties().Select(p => p.Name).ToList();

        Assert.DoesNotContain(nomes, nome => nome.Contains("Senha", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(nomes, nome => nome.Contains("Hash", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData(typeof(EmpresaRequestDto))]
    [InlineData(typeof(TenantRequestDto))]
    [InlineData(typeof(TenantClienteRequestDto))]
    [InlineData(typeof(UsuarioRequestDto))]
    public void EntradaDaApi_NaoPermiteDefinirCamposGeradosPeloBanco(Type dto)
    {
        var nomes = dto.GetProperties().Select(p => p.Name).ToList();

        Assert.DoesNotContain(nomes, nome => nome.StartsWith("Dt", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(nomes, nome => nome.Equals("SenhaHash", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void EmpresaResponseDto_TemOsMesmosCamposDoContrato()
        => AssertIgual<EmpresaContrato, EmpresaResponseDto>();

    [Fact]
    public void UsuarioResponseDto_TemOsMesmosCamposDoContrato()
        => AssertIgual<UsuarioContrato, UsuarioResponseDto>();

    [Fact]
    public void TenantResponseDto_TemOsMesmosCamposDoContrato()
        => AssertIgual<TenantContrato, TenantResponseDto>();

    [Fact]
    public void TenantClienteResponseDto_TemOsMesmosCamposDoContrato()
        => AssertIgual<TenantClienteContrato, TenantClienteResponseDto>();

    [Fact]
    public void EmpresaApiMapper_CopiaPropriedadeAPropriedade()
    {
        var contrato = new EmpresaContrato(
            IdEmpresa: 7,
            RazaoSocial: "Acme",
            NomeFantasia: "A",
            Cnpj: "12345678901234",
            Email: "a@a.com",
            Telefone: "11 4000",
            FlgAtivo: false,
            DtCriacao: new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            DtAtualizacao: new DateTimeOffset(2026, 2, 2, 0, 0, 0, TimeSpan.Zero));

        var resposta = EmpresaApiMapper.ParaResposta(contrato);

        Assert.Equal(7, resposta.IdEmpresa);
        Assert.Equal("Acme", resposta.RazaoSocial);
        Assert.Equal("A", resposta.NomeFantasia);
        Assert.Equal("12345678901234", resposta.Cnpj);
        Assert.Equal("a@a.com", resposta.Email);
        Assert.Equal("11 4000", resposta.Telefone);
        Assert.False(resposta.FlgAtivo);
        Assert.Equal(contrato.DtCriacao, resposta.DtCriacao);
        Assert.Equal(contrato.DtAtualizacao, resposta.DtAtualizacao);
    }

    [Fact]
    public void EmpresaApiMapper_ConverteAEntradaSemCriarIdentidade()
    {
        var entrada = new EmpresaRequestDto
        {
            RazaoSocial = "Acme",
            NomeFantasia = "A",
            Cnpj = "12345678901234",
            Email = "a@a.com",
            Telefone = "11 4000",
            FlgAtivo = true,
        };

        var contrato = EmpresaApiMapper.ParaContrato(entrada);

        Assert.Equal("Acme", contrato.RazaoSocial);
        Assert.Equal("12345678901234", contrato.Cnpj);
        Assert.True(contrato.FlgAtivo);
    }

    [Fact]
    public void UsuarioApiMapper_DevolveOMesmoPerfilSemQualquerCredencial()
    {
        var contrato = new UsuarioContrato(
            IdUsuario: 9,
            IdTenant: 1,
            IdEmpresa: 2,
            Nome: "João",
            Login: "joao",
            Perfil: "OPERADOR",
            FlgAtivo: true,
            DtUltimoLogin: null,
            DtCriacao: new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            DtAtualizacao: new DateTimeOffset(2026, 1, 2, 0, 0, 0, TimeSpan.Zero));

        var resposta = UsuarioApiMapper.ParaResposta(contrato);

        Assert.Equal("João", resposta.Nome);
        Assert.Equal("OPERADOR", resposta.Perfil);
        Assert.Null(resposta.DtUltimoLogin);
        Assert.Equal(9, resposta.IdUsuario);
    }

    private static void AssertIgual<TContrato, TDto>()
    {
        Assert.Equal(NomesDePropriedades<TContrato>(), NomesDePropriedades<TDto>());
    }

    private static IReadOnlyList<string> NomesDePropriedades<T>()
        => typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(p => p.Name)
            .Order(StringComparer.Ordinal)
            .ToList();
}
