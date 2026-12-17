using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetMatch.Data;
using PetMatch.Models;
using PetMatch.Models.ViewModels;

namespace PetMatch.Controllers;

[Authorize]
public class AnimalController : Controller
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public AnimalController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public async Task<IActionResult> Index(string? busca, string? especie)
    {
        var query = _db.Animal.Include(a => a.IdUsuarioNavigation).AsQueryable();
        if (!string.IsNullOrWhiteSpace(busca))
            query = query.Where(a => a.Nome.Contains(busca) || a.Cor.Contains(busca));
        if (!string.IsNullOrWhiteSpace(especie))
            query = query.Where(a => a.Especie == especie);

        ViewBag.Busca = busca;
        ViewBag.Especie = especie;
        ViewBag.Especies = await _db.Animal.Select(a => a.Especie).Distinct().OrderBy(e => e).ToListAsync();
        return View(await query.OrderBy(a => a.Nome).ToListAsync());
    }

    [HttpGet]
    public IActionResult Create() => View(new AnimalCreateViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AnimalCreateViewModel model)
    {
        if (!UploadHelper.Valida(model.Foto, out var erro))
            ModelState.AddModelError(nameof(model.Foto), erro);
        if (model.DataNascimento > DateOnly.FromDateTime(DateTime.Today))
            ModelState.AddModelError(nameof(model.DataNascimento), "A data de nascimento não pode ser futura.");

        if (!ModelState.IsValid) return View(model);

        var animal = new Animal
        {
            IdUsuario = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
            Nome = model.Nome.Trim(),
            Especie = model.Especie,
            Genero = model.Genero,
            Cor = model.Cor.Trim(),
            DataNascimento = model.DataNascimento,
            Foto = await UploadHelper.SalvarAsync(model.Foto, _env, "animais")
        };

        _db.Animal.Add(animal);
        await _db.SaveChangesAsync();

        TempData["Sucesso"] = $"{animal.Nome} foi cadastrado com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var a = await _db.Animal.FindAsync(id);
        if (a == null) return NotFound();
        return View("Create", new AnimalCreateViewModel
        {
            Nome = a.Nome, Especie = a.Especie, Genero = a.Genero, Cor = a.Cor,
            DataNascimento = a.DataNascimento, FotoAtual = a.Foto
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AnimalCreateViewModel model)
    {
        var a = await _db.Animal.FindAsync(id);
        if (a == null) return NotFound();
        if (!UploadHelper.Valida(model.Foto, out var erro))
            ModelState.AddModelError(nameof(model.Foto), erro);
        if (model.DataNascimento > DateOnly.FromDateTime(DateTime.Today))
            ModelState.AddModelError(nameof(model.DataNascimento), "A data de nascimento não pode ser futura.");
        model.FotoAtual = a.Foto;
        if (!ModelState.IsValid) return View("Create", model);

        a.Nome = model.Nome.Trim();
        a.Especie = model.Especie;
        a.Genero = model.Genero;
        a.Cor = model.Cor.Trim();
        a.DataNascimento = model.DataNascimento;
        if (model.Foto is { Length: > 0 })
        {
            UploadHelper.Excluir(a.Foto, _env);
            a.Foto = await UploadHelper.SalvarAsync(model.Foto, _env, "animais");
        }
        await _db.SaveChangesAsync();
        TempData["Sucesso"] = $"{a.Nome} foi atualizado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var a = await _db.Animal.FindAsync(id);
        if (a == null) return NotFound();
        _db.Animal.Remove(a);
        await _db.SaveChangesAsync();
        UploadHelper.Excluir(a.Foto, _env);
        TempData["Sucesso"] = $"{a.Nome} foi excluído.";
        return RedirectToAction(nameof(Index));
    }
}
