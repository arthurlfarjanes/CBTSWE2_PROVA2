// Autores: Adriano Junior de Souza Almeida e Arthur Lanzilotti Farjanes

namespace Prova2.Web.Models
{
    public class UsuarioViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public bool Status { get; set; }
    }
}