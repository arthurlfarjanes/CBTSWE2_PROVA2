// Autores: Adriano Junior de Souza Almeida e Arthur Lanzilotti Farjanes

namespace Prova2.Web.Models
{
    public class ProdutoViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public float Preco { get; set; }
        public bool Status { get; set; } = true;
        public int IdUsuarioCadastro { get; set; }
        public int? IdUsuarioUpdate { get; set; }
    }
}