using Microsoft.AspNetCore.Mvc;
using SistemaDeGestaoMercadinho.Data;
using SistemaDeGestaoMercadinho.Models;

namespace SistemaDeGestaoMercadinho.Controllers
{
    public class FornecedorController : Controller
    {
        private readonly MercadinhoDbContext _context;
        public FornecedorController(MercadinhoDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var fornecedores = _context.Fornecedores.ToList();
            return View(fornecedores);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Fornecedor fornecedor)
        {
            if (ModelState.IsValid)
            {
                _context.Fornecedores.Add(fornecedor);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(fornecedor);
        }
        public IActionResult Edit(int id)
        {
            var fornecedor = _context.Fornecedores.Find(id);
            if (fornecedor == null)
            {
                return NotFound();
            }
            return View(fornecedor);
        }

        [HttpPost]

        public IActionResult Edit(Fornecedor fornecedor)
        {
            if (ModelState.IsValid)
            {
                _context.Fornecedores.Update(fornecedor);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(fornecedor);
        }

        public IActionResult Delete(int id)
        {
            var fornecedor = _context.Fornecedores.Find(id);
            if (fornecedor == null)
            {
                return NotFound();
            }
            _context.Fornecedores.Remove(fornecedor);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

    }

}