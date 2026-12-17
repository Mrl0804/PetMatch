namespace PetMatch.Models.ViewModels;

public static class UploadHelper
{
    private static readonly string[] Permitidas = [".jpg", ".jpeg", ".png", ".webp", ".gif"];

    public static bool Valida(IFormFile? arquivo, out string erro)
    {
        erro = "";
        if (arquivo == null || arquivo.Length == 0) return true;
        if (!Permitidas.Contains(Path.GetExtension(arquivo.FileName).ToLowerInvariant()))
        { erro = "Envie uma imagem JPG, PNG, WEBP ou GIF."; return false; }
        if (arquivo.Length > 3 * 1024 * 1024)
        { erro = "A imagem deve ter no máximo 3 MB."; return false; }
        return true;
    }

    public static void Excluir(string? caminho, IWebHostEnvironment env)
    {
        if (string.IsNullOrEmpty(caminho) || !caminho.StartsWith("/uploads/")) return;
        var arquivo = Path.Combine(env.WebRootPath, caminho.TrimStart('/'));
        if (File.Exists(arquivo)) File.Delete(arquivo);
    }

    public static async Task<string?> SalvarAsync(IFormFile? arquivo, IWebHostEnvironment env, string pasta)
    {
        if (arquivo == null || arquivo.Length == 0) return null;
        var dir = Path.Combine(env.WebRootPath, "uploads", pasta);
        Directory.CreateDirectory(dir);
        var nome = $"{Guid.NewGuid():N}{Path.GetExtension(arquivo.FileName).ToLowerInvariant()}";
        using var fs = new FileStream(Path.Combine(dir, nome), FileMode.Create);
        await arquivo.CopyToAsync(fs);
        return $"/uploads/{pasta}/{nome}";
    }
}
