
using GestãoDeMercado.Models;
using GestãoDeMercado.Data;
using Microsoft.AspNetCore.Mvc;

namespace GestãoDeMercado.Controllers;

public class FornecedoresController : Controller
{
    private readonly AppDbContext _context;
    public FornecedoresController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var Fornecedor = _context.Fornecedores.ToList();
        return View(Fornecedor);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]

    public IActionResult Create(Fornecedor Fornecedor)
    {
        if (ModelState.IsValid)
        {
            _context.Fornecedores.Add(Fornecedor);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(Fornecedor);
    }

    public IActionResult Edit(int id)
    {
        var Fornecedor = _context.Fornecedores.Find(id);
        return View(Fornecedor);
    }

    [HttpPost]
    public IActionResult Edit(Fornecedor Fornecedor)
    {
        if (ModelState.IsValid)
        {
            _context.Fornecedores.Update(Fornecedor);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View();
    }
    public IActionResult Delete(int id)
    {
        return View();
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult Deletea(int id)
    {
        var Fornecedor = _context.Fornecedores.Find(id);
        if (Fornecedor == null)
        {
            return NotFound();
        }
        _context.Fornecedores.Remove(Fornecedor);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}
