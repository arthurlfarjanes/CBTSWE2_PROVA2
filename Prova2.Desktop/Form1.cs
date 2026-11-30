// Autores: Adriano Junior de Souza Almeida e Arthur Lanzilotti Farjanes

using System.Net.Http.Json;

namespace Prova2.Desktop
{
    public partial class Form1 : Form
    {
        private readonly HttpClient _http = new() { BaseAddress = new Uri("http://localhost:5000/") };
        private int _selectedId = 0;

        private TextBox txtNome = new() { Left = 100, Top = 20, Width = 250 };
        private TextBox txtSenha = new() { Left = 100, Top = 55, Width = 250, PasswordChar = '*' };
        private CheckBox chkStatus = new() { Left = 100, Top = 90, Text = "Ativo", Checked = true };
        private Button btnSalvar = new() { Left = 20, Top = 125, Width = 90, Text = "Cadastrar" };
        private Button btnAtualizar = new() { Left = 120, Top = 125, Width = 90, Text = "Atualizar" };
        private Button btnExcluir = new() { Left = 220, Top = 125, Width = 90, Text = "Excluir" };
        private Button btnLimpar = new() { Left = 320, Top = 125, Width = 90, Text = "Limpar" };
        private DataGridView dgvUsuarios = new()
        {
            Left = 20,
            Top = 170,
            Width = 540,
            Height = 250,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        public Form1()
        {
            Text = "Gestão de Usuários - CBTSWE2 Prova 2";
            Width = 600;
            Height = 480;

            Controls.Add(new Label { Left = 20, Top = 23, Text = "Nome:", Width = 70 });
            Controls.Add(txtNome);
            Controls.Add(new Label { Left = 20, Top = 58, Text = "Senha:", Width = 70 });
            Controls.Add(txtSenha);
            Controls.Add(chkStatus);
            Controls.Add(btnSalvar);
            Controls.Add(btnAtualizar);
            Controls.Add(btnExcluir);
            Controls.Add(btnLimpar);
            Controls.Add(dgvUsuarios);

            btnSalvar.Click += async (s, e) => await CadastrarAsync();
            btnAtualizar.Click += async (s, e) => await AtualizarAsync();
            btnExcluir.Click += async (s, e) => await ExcluirAsync();
            btnLimpar.Click += (s, e) => LimparCampos();
            dgvUsuarios.CellClick += DgvUsuarios_CellClick;
            Load += async (s, e) => await CarregarUsuariosAsync();
        }

        private async Task CarregarUsuariosAsync()
        {
            try
            {
                var lista = await _http.GetFromJsonAsync<List<Usuario>>("api/usuarios");
                dgvUsuarios.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao conectar na API: {ex.Message}");
            }
        }

        private async Task CadastrarAsync()
        {
            var usuario = new Usuario
            {
                Nome = txtNome.Text,
                Senha = txtSenha.Text,
                Status = chkStatus.Checked
            };

            var resp = await _http.PostAsJsonAsync("api/usuarios", usuario);
            if (resp.IsSuccessStatusCode)
            {
                MessageBox.Show("Usuário cadastrado com sucesso!");
                LimparCampos();
                await CarregarUsuariosAsync();
            }
        }

        private async Task AtualizarAsync()
        {
            if (_selectedId == 0) { MessageBox.Show("Selecione um usuário na tabela."); return; }

            var usuario = new Usuario
            {
                Id = _selectedId,
                Nome = txtNome.Text,
                Senha = txtSenha.Text,
                Status = chkStatus.Checked
            };

            var resp = await _http.PutAsJsonAsync($"api/usuarios/{_selectedId}", usuario);
            if (resp.IsSuccessStatusCode)
            {
                MessageBox.Show("Usuário atualizado com sucesso!");
                LimparCampos();
                await CarregarUsuariosAsync();
            }
        }

        private async Task ExcluirAsync()
        {
            if (_selectedId == 0) { MessageBox.Show("Selecione um usuário na tabela."); return; }

            var resp = await _http.DeleteAsync($"api/usuarios/{_selectedId}");
            if (resp.IsSuccessStatusCode)
            {
                MessageBox.Show("Usuário excluído!");
                LimparCampos();
                await CarregarUsuariosAsync();
            }
        }

        private void DgvUsuarios_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUsuarios.Rows[e.RowIndex].DataBoundItem is Usuario u)
            {
                _selectedId = u.Id;
                txtNome.Text = u.Nome;
                txtSenha.Text = u.Senha;
                chkStatus.Checked = u.Status;
            }
        }

        private void LimparCampos()
        {
            _selectedId = 0;
            txtNome.Clear();
            txtSenha.Clear();
            chkStatus.Checked = true;
        }
    }
}