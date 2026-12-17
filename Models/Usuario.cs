using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PetMatch.Models;

[Table("usuario")]
[Index("Email", Name = "UQ__usuario__AB6E61646E769271", IsUnique = true)]
public partial class Usuario
{
    [Key]
    [Column("id_usuario")]
    public int IdUsuario { get; set; }

    [Column("foto")]
    [StringLength(255)]
    [Unicode(false)]
    public string? Foto { get; set; }

    [Column("nome_completo")]
    [StringLength(150)]
    [Unicode(false)]
    public string NomeCompleto { get; set; } = null!;

    [Column("email")]
    [StringLength(150)]
    [Unicode(false)]
    public string Email { get; set; } = null!;

    [Column("senha")]
    [StringLength(255)]
    [Unicode(false)]
    public string Senha { get; set; } = null!;

    [Column("tipo_usuario")]
    [StringLength(20)]
    [Unicode(false)]
    public string TipoUsuario { get; set; } = null!;

    [InverseProperty("IdUsuarioNavigation")]
    public virtual ICollection<Animal> Animal { get; set; } = new List<Animal>();
}
