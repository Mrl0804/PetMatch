using System.ComponentModel.DataAnnotations;

namespace PetMatch.Models.ViewModels;

public class AnimalCreateViewModel
{
    [Required(ErrorMessage = "Informe o nome do animal.")]
    [StringLength(100)]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Informe a espécie.")]
    [Display(Name = "Espécie")]
    public string Especie { get; set; } = "";

    [Required(ErrorMessage = "Informe o gênero.")]
    [Display(Name = "Gênero")]
    public string Genero { get; set; } = "";

    [Required(ErrorMessage = "Informe a cor.")]
    [StringLength(60)]
    public string Cor { get; set; } = "";

    [DataType(DataType.Date)]
    [Display(Name = "Data de nascimento")]
    public DateOnly? DataNascimento { get; set; }

    public string? FotoAtual { get; set; }

    [Display(Name = "Foto")]
    public IFormFile? Foto { get; set; }
}
