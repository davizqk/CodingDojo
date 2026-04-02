using System.ComponentModel.DataAnnotations;

namespace Herois.WebAPI.DTO;

public class EquipeDTO
{
    [Required(ErrorMessage = "O nome da equipe é obrigatório!")]
    public string? Nome { get; set; }

    [Required(ErrorMessage = "A descricao é obrigatória!")]
    public string Descricao { get; set; }
}
