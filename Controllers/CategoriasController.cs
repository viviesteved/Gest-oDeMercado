using GestãoDeMercado.Models;
using GestãoDeMercado.Data;
using Microsoft.AspNetCore.Mvc;

namespace GestãoDeMercado.Controllers;

public class CategoriasController : Controller
{
    private readonly AppDbContext _context;
    public CategoriasController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var categoria = _context.Categorias.ToList();
        return View(categoria);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]

    public IActionResult Create(Categoria categoria)
    {
        if (ModelState.IsValid)
        {
            _context.Categorias.Add(categoria);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(categoria);
    }

    public IActionResult Edit(int id)
    {
        var categoria = _context.Categorias.Find(id);
        return View(categoria);
    }

    [HttpPost]
    public IActionResult Edit(Categoria categoria)
    {
        if (ModelState.IsValid)
        {
            _context.Categorias.Update(categoria);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(categoria);
    }
    public IActionResult Delete(int id)
    {
        return View();
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult Deletea(int id)
    {
        var categoria = _context.Categorias.Find(id);
        if (categoria == null)
        {
            return NotFound();
        }
        _context.Categorias.Remove(categoria);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}
