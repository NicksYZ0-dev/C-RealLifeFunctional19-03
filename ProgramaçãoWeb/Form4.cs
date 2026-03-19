using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;

namespace ProgramaçãoWeb
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        // Evento do botão Salvar no Form4
        private async void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cdtUsuario.Text) || string.IsNullOrWhiteSpace(cdtSenha.Text))
            {
                MessageBox.Show("Por favor, preencha todos os campos de cadastro!");
                return;
            }

            // Criamos o objeto incluindo o Perfil selecionado no ComboBox
            var dados = new
            {
                Nome = cdtUsuario.Text,
                Senha = cdtSenha.Text,
                Perfil = comboBoxPerfil.SelectedItem.ToString()
            };

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var json = JsonConvert.SerializeObject(dados);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync("http://localhost:3000/usuarios", content);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Usuário cadastrado com sucesso!");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao salvar: " + response.ReasonPhrase);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro de conexão: " + ex.Message);
                }
            }
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            // Volta para a tela anterior (Form2)
            this.Close();
            foreach (Form f in Application.OpenForms)
            {
                if (f is Form2) f.Show();
            }
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // Substitua 'comboBoxPerfil' pelo Name que você deu ao seu componente
            comboBoxPerfil.Items.Clear();
            comboBoxPerfil.Items.Add("Admin");
            comboBoxPerfil.Items.Add("Vendas");

            // Opcional: Deixar a primeira opção já selecionada
            comboBoxPerfil.SelectedIndex = 0;
        }
    }
}