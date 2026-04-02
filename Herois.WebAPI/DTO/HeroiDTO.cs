using System.ComponentModel.DataAnnotations;

namespace Herois.WebAPI.DTO;

public class HeroiDTO
{
    [Required(ErrorMessage = "O nome do Heroi é obrigatório!")]
    public string? Nome { get; set; }

    [Required(ErrorMessage = "O Poder é obrigatório!")]
    public string? Poder { get; set; }

    public Guid? IdEquipe { get; set; }
    public Guid? IdMissao { get; set; }
}
