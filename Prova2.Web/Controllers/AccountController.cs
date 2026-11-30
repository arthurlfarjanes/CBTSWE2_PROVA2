// Autores: Adriano Junior de Souza Almeida e Arthur Lanzilotti Farjanes

using Microsoft.AspNetCore.Mvc;
using Prova2.Web.Models;

namespace Prova2.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _http;

        public AccountController(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("API");
        }

        [HttpGet]
        public IActionResult Login() => View(new UsuarioViewModel());

        [HttpPost]
        public async Task<IActionResult> Login(UsuarioViewModel model)
        {
            var resp = await _http.PostAsJsonAsync("api/usuarios/login", model);
            if (!resp.IsSuccessStatusCode)
            {
                ViewBag.Erro = "Usuário ou senha inválidos, ou usuário inativo.";
                return View(model);
            }

            var usuario = await resp.Content.ReadFromJsonAsync<UsuarioViewModel>();
            if (usuario != null)
            {
                HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
                HttpContext.Session.SetString("UsuarioNome", usuario.Nome);
                return RedirectToAction("Index", "Produtos");
            }

            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}