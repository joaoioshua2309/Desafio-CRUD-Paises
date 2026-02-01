#nullable disable
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace DesafioIosh
{
    public partial class Form1 : Form
    {
        // String de conexão com o banco de dados LocalDB
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|Database1.mdf;Integrated Security=True;Connect Timeout=30";

        // Botões utilizados no CRUD (Cadastrar, Editar, Excluir, etc.)
        private Button btnCadastrar, btnEditar, btnExcluir, btnListar, btnLimpar;

        // ComboBox utilizado para escolher a ordem da listagem
        private ComboBox cbOrdenacao;

        // DataGridView que exibe os dados vindos do banco
        private DataGridView dgView;

        // Campos onde o usuário digita as informações do país
        private TextBox txtCod, txtNome, txtPop, txtArea;

        // Variável simples para controlar se a tabela está visível ou não
        private bool tabelaVisivel = false;

        public Form1()
        {
            // Define a pasta onde o executável está rodando como diretório de dados
            string pastaExecutavel = AppContext.BaseDirectory;
            AppDomain.CurrentDomain.SetData("DataDirectory", pastaExecutavel);

            // Chama o método responsável por montar toda a interface
            ConfigurarInterface();
        }

        // Interface
        private void ConfigurarInterface()
        {
            // Configurações básicas da janela
            this.Text = "CRUD Países - Desafio Iosh";
            this.Size = new Size(600, 540);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Criação dos botões principais do sistema
            btnCadastrar = new Button { Text = "Cadastrar", Location = new Point(10, 10), Width = 130, Height = 32 };
            btnEditar = new Button { Text = "Editar", Location = new Point(10, 50), Width = 130, Height = 32 };
            btnExcluir = new Button { Text = "Excluir", Location = new Point(10, 90), Width = 130, Height = 32 };
            btnListar = new Button { Text = "Mostrar lista", Location = new Point(10, 130), Width = 130, Height = 32 };
            btnLimpar = new Button { Text = "Limpar campos", Location = new Point(420, 170), Width = 150, Height = 32 };

            // Campos de texto para entrada dos dados do país
            txtCod = new TextBox { Location = new Point(150, 10), Width = 420, PlaceholderText = "Código do país" };
            txtNome = new TextBox { Location = new Point(150, 50), Width = 420, PlaceholderText = "Nome do país" };
            txtPop = new TextBox { Location = new Point(150, 90), Width = 420, PlaceholderText = "População" };
            txtArea = new TextBox { Location = new Point(150, 130), Width = 420, PlaceholderText = "Área total" };

            // ComboBox que permite escolher a forma de ordenação da tabela
            cbOrdenacao = new ComboBox
            {
                Location = new Point(10, 170),
                Width = 400,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Opções de ordenação disponíveis para o usuário
            cbOrdenacao.Items.Add("Nome (ordem alfabética)");
            cbOrdenacao.Items.Add("Código (ordem numérica)");
            cbOrdenacao.Items.Add("População (ordem numérica)");
            cbOrdenacao.Items.Add("Área total (ordem numérica)");
            cbOrdenacao.SelectedIndex = 0;

            // Sempre que a ordenação mudar, a tabela é atualizada
            cbOrdenacao.SelectedIndexChanged += (s, e) =>
            {
                if (tabelaVisivel)
                    ListarDados();
            };

            // DataGridView responsável por mostrar os dados do banco
            dgView = new DataGridView
            {
                Location = new Point(10, 210),
                Size = new Size(560, 280),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Visible = false
            };

            // Eventos dos botões

            // Cadastrar:
            // É necessário preencher todos os campos
            btnCadastrar.Click += (s, e) => CadastrarPais();

            // Editar:
            // É necessário preencher apenas o código
            btnEditar.Click += (s, e) =>
                ExecutarSql(
                    "UPDATE Pais SET Nome=@nome, Populacao=@pop, AreaTotal=@area WHERE Codigo=@cod",
                    "País atualizado com sucesso!"
                );

            // Excluir:
            // É necessário preencher apenas o código
            btnExcluir.Click += (s, e) =>
                ExecutarSql(
                    "DELETE FROM Pais WHERE Codigo=@cod",
                    "País removido com sucesso!"
                );

            // Mostrar / Ocultar lista
            btnListar.Click += (s, e) =>
            {
                tabelaVisivel = !tabelaVisivel;
                dgView.Visible = tabelaVisivel;
                btnListar.Text = tabelaVisivel ? "Ocultar lista" : "Mostrar lista";

                if (tabelaVisivel)
                    ListarDados();
            };

            // Limpa todos os campos de entrada
            btnLimpar.Click += (s, e) => LimparCampos();

            // Adiciona todos os componentes na tela
            this.Controls.AddRange(new Control[]
            {
                btnCadastrar, btnEditar, btnExcluir, btnListar, btnLimpar,
                txtCod, txtNome, txtPop, txtArea,
                cbOrdenacao, dgView
            });
        }

        // Limpa os campos de texto
        private void LimparCampos()
        {
            txtCod.Clear();
            txtNome.Clear();
            txtPop.Clear();
            txtArea.Clear();

            txtCod.Focus();
        }

        // Cadastro
        private void CadastrarPais()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Verifica se o código já existe para evitar duplicidade
                    string verificaSql = "SELECT COUNT(*) FROM Pais WHERE Codigo = @cod";
                    using (SqlCommand verificaCmd = new SqlCommand(verificaSql, conn))
                    {
                        verificaCmd.Parameters.AddWithValue("@cod", int.Parse(txtCod.Text));

                        if ((int)verificaCmd.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Esse código já existe. Escolha outro.");
                            return;
                        }
                    }

                    // Insere o país no banco de dados
                    string insertSql = @"
                        SET IDENTITY_INSERT Pais ON;
                        INSERT INTO Pais (Codigo, Nome, Populacao, AreaTotal)
                        VALUES (@cod, @nome, @pop, @area);
                        SET IDENTITY_INSERT Pais OFF;
                    ";

                    using (SqlCommand cmd = new SqlCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@cod", int.Parse(txtCod.Text));
                        cmd.Parameters.AddWithValue("@nome", txtNome.Text);
                        cmd.Parameters.AddWithValue("@pop", long.Parse(txtPop.Text));
                        cmd.Parameters.AddWithValue("@area", double.Parse(txtArea.Text));

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("País cadastrado com sucesso!");

                        if (tabelaVisivel)
                            ListarDados();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar: " + ex.Message);
            }
        }

        // Organização da listagem
        private void ListarDados()
        {
            // Nome em ordem alfabética (padrão)
            string orderBy = "Nome ASC";

            // Ordem numérica (Código, População e Área total)
            switch (cbOrdenacao.SelectedIndex)
            {
                case 1: orderBy = "Codigo ASC"; break;
                case 2: orderBy = "Populacao ASC"; break;
                case 3: orderBy = "AreaTotal ASC"; break;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da =
                    new SqlDataAdapter($"SELECT * FROM Pais ORDER BY {orderBy}", conn);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgView.DataSource = dt;
            }
        }

        // Métodos usados para editar e excluir
        private void ExecutarSql(string sql, string mensagem)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@cod", int.Parse(txtCod.Text));
                        cmd.Parameters.AddWithValue("@nome", txtNome.Text);

                        if (sql.Contains("@pop"))
                            cmd.Parameters.AddWithValue("@pop", long.Parse(txtPop.Text));

                        if (sql.Contains("@area"))
                            cmd.Parameters.AddWithValue("@area", double.Parse(txtArea.Text));

                        int linhas = cmd.ExecuteNonQuery();
                        MessageBox.Show(linhas > 0 ? mensagem : "Nenhum registro encontrado.");

                        if (tabelaVisivel)
                            ListarDados();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro na operação: " + ex.Message);
            }
        }
    }
}