using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PetMatch.Models;

[Table("animal")]
public partial class Animal
{
    [Key]
    [Column("id_animal")]
    public int IdAnimal { get; set; }

    [Column("id_usuario")]
    public int IdUsuario { get; set; }

    [Column("foto")]
    [StringLength(255)]
    [Unicode(false)]
    public string? Foto { get; set; }

    [Column("nome")]
    [StringLength(100)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    [Column("especie")]
    [StringLength(80)]
    [Unicode(false)]
    public string Especie { get; set; } = null!;

    [Column("genero")]
    [StringLength(40)]
    [Unicode(false)]
    public string Genero { get; set; } = null!;

    [Column("cor")]
    [StringLength(60)]
    [Unicode(false)]
    public string Cor { get; set; } = null!;

    [Column("data_nascimento")]
    public DateOnly? DataNascimento { get; set; }

    [ForeignKey("IdUsuario")]
    [InverseProperty("Animal")]
    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
