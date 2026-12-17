using System.ComponentModel.DataAnnotations;

namespace PetMatch.Models.ViewModels;

public class UsuarioCreateViewModel
{
    [Required(ErrorMessage = "Informe o nome completo.")]
    [StringLength(150)]
    [Display(Name = "Nome completo")]
    public string NomeCompleto { get; set; } = "";

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [StringLength(150)]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = "";

    // Obrigatória só no cadastro (validada no controller)
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres.")]
    [DataType(DataType.Password)]
    public string? Senha { get; set; }

    [Display(Name = "Tipo de usuário")]
    public string TipoUsuario { get; set; } = "usuario";

    public string? FotoAtual { get; set; }

    [Display(Name = "Foto de perfil")]
    public IFormFile? Foto { get; set; }
}
