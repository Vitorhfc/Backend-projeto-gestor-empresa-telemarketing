using System.ComponentModel.DataAnnotations;

namespace Backend.Api.DTOs.Requests;

public sealed class TesteRequestDto
{
    [Required]
    [StringLength(64, MinimumLength = 1)]
    public string CorrelacaoId { get; set; } = Guid.NewGuid().ToString("N");

    [Required]
    [StringLength(40)]
    public string Origem { get; set; } = "swagger";
}
