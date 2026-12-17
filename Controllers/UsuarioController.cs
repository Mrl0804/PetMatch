using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetMatch.Data;
using PetMatch.Models;
using PetMatch.Models.ViewModels;

namespace PetMatch.Controllers;

public class UsuarioController : Controller
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<Usuario> _hasher;
    private readonly IWebHostEnvironment _env;

    public UsuarioController(AppDbContext db, IPasswordHasher<Usuario> hasher, IWebHostEnvironment env)
    {
        _db = db;
        _hasher = hasher;
        _env = env;
    }

    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Index(string? busca)
    {
        var query = _db.Usuario.Include(u => u.Animal).AsQueryable();
        if (!string.IsNullOrWhiteSpace(busca))
            query = query.Where(u => u.NomeCompleto.Contains(busca) || u.Email.Contains(busca));

        ViewBag.Busca = busca;
        return View(await query.OrderBy(u => u.NomeCompleto).ToListAsync());
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (User.Identity?.IsAuthenticated == true) return User.IsInRole("admin") ? View(new UsuarioCreateViewModel()) : RedirectToAction("Index", "Home");
        return View(new UsuarioCreateViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UsuarioCreateViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true && !User.IsInRole("admin")) return Forbid();
        if (string.IsNullOrWhiteSpace(model.Senha))
            ModelState.AddModelError(nameof(model.Senha), "Informe a senha.");
        if (!UploadHelper.Valida(model.Foto, out var erro))
            ModelState.AddModelError(nameof(model.Foto), erro);

        var email = model.Email.Trim();
        if (await _db.Usuario.AnyAsync(u => u.Email == email))
            ModelState.AddModelError(nameof(model.Email), "Este e-mail já está cadastrado.");

        if (!ModelState.IsValid) return View(model);

        var usuario = new Usuario
        {
            NomeCompleto = model.NomeCompleto.Trim(),
            Email = email,
            TipoUsuario = User.IsInRole("admin") && model.TipoUsuario == "admin" ? "admin" : "usuario",
            Foto = await UploadHelper.SalvarAsync(model.Foto, _env, "usuarios")
        };
        usuario.Senha = _hasher.HashPassword(usuario, model.Senha!);

        _db.Usuario.Add(usuario);
        await _db.SaveChangesAsync();

        if (User.IsInRole("admin"))
        {
            TempData["Sucesso"] = "Usuário cadastrado.";
            return RedirectToAction(nameof(Index));
        }
        TempData["Sucesso"] = "Cadastro realizado! Faça login para continuar.";
        return RedirectToAction("Index", "Login");
    }

    private bool EhVoce(int id) => User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString();

    [HttpGet, Authorize(Roles = "admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var u = await _db.Usuario.FindAsync(id);
        if (u == null) return NotFound();
        return View("Create", new UsuarioCreateViewModel
        {
            NomeCompleto = u.NomeCompleto, Email = u.Email, TipoUsuario = u.TipoUsuario, FotoAtual = u.Foto
        });
    }

    [HttpPost, Authorize(Roles = "admin"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UsuarioCreateViewModel model)
    {
        var u = await _db.Usuario.FindAsync(id);
        if (u == null) return NotFound();
        if (!UploadHelper.Valida(model.Foto, out var erro))
            ModelState.AddModelError(nameof(model.Foto), erro);
        var email = model.Email?.Trim() ?? "";
        if (await _db.Usuario.AnyAsync(x => x.Email == email && x.IdUsuario != id))
            ModelState.AddModelError(nameof(model.Email), "Este e-mail já está cadastrado.");
        var tipo = model.TipoUsuario == "admin" ? "admin" : "usuario";
        if (EhVoce(id) && tipo != "admin")
            ModelState.AddModelError(nameof(model.TipoUsuario), "Você não pode remover seu próprio acesso de administrador.");
        model.FotoAtual = u.Foto;
        if (!ModelState.IsValid) return View("Create", model);

        u.NomeCompleto = model.NomeCompleto.Trim();
        u.Email = email;
        u.TipoUsuario = tipo;
        if (!string.IsNullOrWhiteSpace(model.Senha)) u.Senha = _hasher.HashPassword(u, model.Senha);
        if (model.Foto is { Length: > 0 })
        {
            UploadHelper.Excluir(u.Foto, _env);
            u.Foto = await UploadHelper.SalvarAsync(model.Foto, _env, "usuarios");
        }
        await _db.SaveChangesAsync();
        TempData["Sucesso"] = "Usuário atualizado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, Authorize(Roles = "admin"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var u = await _db.Usuario.Include(x => x.Animal).FirstOrDefaultAsync(x => x.IdUsuario == id);
        if (u == null) return NotFound();
        if (EhVoce(id))
        {
            TempData["Sucesso"] = "Você não pode excluir a sua própria conta.";
            return RedirectToAction(nameof(Index));
        }
        var fotos = u.Animal.Select(a => a.Foto).Append(u.Foto).ToList();
        _db.Animal.RemoveRange(u.Animal);
        _db.Usuario.Remove(u);
        await _db.SaveChangesAsync();
        fotos.ForEach(f => UploadHelper.Excluir(f, _env));
        TempData["Sucesso"] = "Usuário excluído.";
        return RedirectToAction(nameof(Index));
    }
}
