// Autores: Adriano Junior de Souza Almeida e Arthur Lanzilotti Farjanes

namespace Prova2.API.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public float Preco { get; set; }
        public bool Status { get; set; } = true; // true = ativo, false = inativo
        public int IdUsuarioCadastro { get; set; }
        public int? IdUsuarioUpdate { get; set; }
    }
}