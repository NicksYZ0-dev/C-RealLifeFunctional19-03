using Newtonsoft.Json;
using System;
using System.Drawing;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Windows.Forms;

namespace ProgramaçãoWeb
{
    public partial class Form2 : Form
    {
        private readonly string _token;

        public Form2(string token)
        {
            InitializeComponent();
            _token = token;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        // 1. CADASTRAR PRODUTO (Botão Verde)
        private async void btnCadastarProdutos_Click(object sender, EventArgs e)
        {
            try
            {
                // Validação básica antes de tentar converter
                if (string.IsNullOrWhiteSpace(txtProduto.Text) || string.IsNullOrWhiteSpace(txtPreco.Text))
                {
                    MessageBox.Show("Preencha o nome e o preço do produto!");
                    return;
                }

                var novoProduto = new Produto
                {
                    Nome = txtProduto.Text,
                    Preco = decimal.Parse(txtPreco.Text),
                    Quantidade = int.Parse(txtEstoque.Text)
                };

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
                    var json = JsonConvert.SerializeObject(novoProduto);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync("http://localhost:3000/produtos", content);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show($"{novoProduto.Nome} cadastrado com sucesso!");
                        btnLimpar.PerformClick();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao cadastrar produto na API.");
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Verifique se os campos de Preço e Estoque são números válidos!");
            }
        }

        // 2. ABRIR TELA DE CADASTRO DE USUÁRIO (Botão Ciano)
        // Certifique-se que este é o nome da função ligada ao botão na interface!
        private void cdtCadastrarUsuario_Click(object sender, EventArgs e)
        {
            // Esta função deve APENAS abrir o Form4
            Form4 telaCadastro = new Form4();
            telaCadastro.Show();
        }

        // 3. SELECIONAR IMAGEM
        private void btnImagem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imagens|*.jpg;*.png;*.jpeg";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    panelImagem.BackgroundImage = Image.FromFile(ofd.FileName);
                    panelImagem.BackgroundImageLayout = ImageLayout.Zoom;
                }
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtCodigo.Clear();
            txtProduto.Clear();
            txtPreco.Clear();
            txtEstoque.Clear();
            panelImagem.BackgroundImage = null;
            txtProduto.Focus();
        }

        private void btnVendas_Click(object sender, EventArgs e)
        {
            new Form3(_token).Show();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Sair?", "Confirmação", MessageBoxButtons.YesNo) == DialogResult.Yes)
                this.Close();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Form1 tela1 = new Form1();
            tela1.Show();
            this.Close();
        }
    }
}