using System.ComponentModel.DataAnnotations;

namespace Herois.WebAPI.DTO;

public class MissaoDTO
{
    [Required(ErrorMessage = "O titulo da missao é obrigatório!")]
    public string? Titulo { get; set; }

    [Required(ErrorMessage = "A descricao é obrigatória!")]
    public string? Descricao { get; set; }
}
