using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Herois.WebAPI.Models;

[Table("Missao")]
public partial class Missao
{
    [Key]
    public Guid IdMissao { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string Titulo { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? Descricao { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DataMissao { get; set; }

    public Guid? IdHeroi { get; set; }

    public Guid? IdEquipe { get; set; }

    [ForeignKey("IdEquipe")]
    [InverseProperty("Missaos")]
    public virtual Equipe? IdEquipeNavigation { get; set; }

    [ForeignKey("IdHeroi")]
    [InverseProperty("Missaos")]
    public virtual Heroi? IdHeroiNavigation { get; set; }
}
