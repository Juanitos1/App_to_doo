using App_to_do.Models;
using App_to_do.Services;
using Microsoft.AspNetCore.Mvc;

namespace App_to_do.Controllers
{
    public class AccountController : Controller
    {
        private readonly AuthService _authService;
        private readonly DogWcfClientService _dogService;

        public AccountController(
            AuthService authService,
            DogWcfClientService dogService)
        {
            _authService = authService;
            _dogService = dogService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var usuario = _authService.ValidarUsuario(model.Usuario, model.Password);

            if (usuario != null)
            {
                TempData["Usuario"] = usuario.usr;
                TempData["Cargo"] = usuario.Cargo;

                if (usuario.Cargo == "Administrador")
                {
                    return RedirectToAction("Index", "Usuario");
                }
                else
                {
                    return RedirectToAction("Welcome");
                }
            }

            return RedirectToAction("Error");
        }

        public async Task<IActionResult> Welcome()
        {
            ViewBag.Usuario = TempData["Usuario"];

            var dogModel = await _dogService.ObtenerPerritoDelDia();

            ViewBag.ImagenPerrito = dogModel.ImagenUrl;
            ViewBag.MensajePerrito = dogModel.Mensaje;

            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
