// Autores: Adriano Junior de Souza Almeida e Arthur Lanzilotti Farjanes

using Microsoft.AspNetCore.Mvc;
using Prova2.Web.Models;

namespace Prova2.Web.Controllers
{
    public class ProdutosController : Controller
    {
        private readonly HttpClient _http;

        public ProdutosController(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("API");
        }

        private int? UsuarioLogadoId => HttpContext.Session.GetInt32("UsuarioId");

        public async Task<IActionResult> Index()
        {
            if (UsuarioLogadoId == null) return RedirectToAction("Login", "Account");

            var produtos = await _http.GetFromJsonAsync<List<ProdutoViewModel>>("api/produtos");
            ViewBag.UsuarioNome = HttpContext.Session.GetString("UsuarioNome");
            return View(produtos ?? new List<ProdutoViewModel>());
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (UsuarioLogadoId == null) return RedirectToAction("Login", "Account");
            return View(new ProdutoViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProdutoViewModel produto)
        {
            if (UsuarioLogadoId == null) return RedirectToAction("Login", "Account");

            produto.IdUsuarioCadastro = UsuarioLogadoId.Value;
            await _http.PostAsJsonAsync("api/produtos", produto);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (UsuarioLogadoId == null) return RedirectToAction("Login", "Account");

            var produto = await _http.GetFromJsonAsync<ProdutoViewModel>($"api/produtos/{id}");
            if (produto == null) return NotFound();
            return View(produto);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ProdutoViewModel produto)
        {
            if (UsuarioLogadoId == null) return RedirectToAction("Login", "Account");

            produto.IdUsuarioUpdate = UsuarioLogadoId.Value;
            await _http.PutAsJsonAsync($"api/produtos/{produto.Id}", produto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (UsuarioLogadoId == null) return RedirectToAction("Login", "Account");

            await _http.DeleteAsync($"api/produtos/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}