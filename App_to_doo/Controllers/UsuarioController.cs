using App_to_do.Models;
using App_to_do.Services;
using Microsoft.AspNetCore.Mvc;

namespace App_to_do.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly UsuarioService _usuarioService;

        public UsuarioController(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        public IActionResult Index()
        {
            var usuarios = _usuarioService.ObtenerTodos();
            return View(usuarios);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(UsuarioViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _usuarioService.Crear(model);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var usuario = _usuarioService.ObtenerPorId(id);
            if (usuario == null)
                return RedirectToAction("Index");

            var model = new UsuarioViewModel
            {
                Id = usuario.Id,
                usr = usuario.usr,
                pwd = usuario.pwd,
                Cargo = usuario.Cargo
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(UsuarioViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _usuarioService.Actualizar(model);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            _usuarioService.Eliminar(id);
            return RedirectToAction("Index");
        }
    }
}
