// =========================================================================================
// BLOCO DE IMPORTAÇÕES (USING)
// Objetivo: Importar as "caixas de ferramentas" que nosso programa precisa para funcionar.
// =========================================================================================
using System;                  // Ferramentas básicas do C# (textos, números, etc.).
using System.Data;               // Ferramentas para trabalhar com dados em memória, como a classe 'DataTable'.
using System.Windows.Forms;      // Ferramentas para criar a interface gráfica (janelas, botões, etc.).
using MySql.Data.MySqlClient;    // A caixa de ferramentas específica para conectar e conversar com o banco de dados MySQL.

// =========================================================================================
// NAMESPACE
// Objetivo: Funciona como um "sobrenome" para o nosso projeto, organizando nossas classes.
// =========================================================================================
namespace SistemaEstacionamento
{
    // =========================================================================================
    // CLASSE DA TELA PRINCIPAL
    // Objetivo: É o "molde" ou a "planta baixa" da nossa janela. Todo o código relacionado
    // a esta janela fica aqui dentro. Ela herda (: Form) as características de uma janela padrão.
    // =========================================================================================
    public partial class TelaPrincipal : Form
    {
        // =========================================================================================
        // VARIÁVEL DA STRING DE CONEXÃO
        // Objetivo: Guardar o "endereço" completo do nosso banco de dados em um único lugar.
        // Sendo 'private', ela só pode ser usada dentro desta classe.
        // Sendo do tipo 'string', ela armazena um texto.
        // =========================================================================================
        private string connectionString = "server=192.168.2.171;database=estacinamento_db;uid=root;pwd=412519Dr$";
        // Análise da string:
        // "server=192.168.2.171"  -> O endereço IP do computador onde o MySQL está.
        // "database=estacionamento_db" -> O nome do banco de dados que queremos usar.
        // "uid=root"                 -> O nome de usuário para conectar (uid = user id).
        // "pwd=412519Dr$"            -> A senha para este usuário (pwd = password).

        // =========================================================================================
        // CONSTRUTOR DA CLASSE
        // Objetivo: É um método especial executado uma única vez, assim que a janela é criada.
        // É o ponto de partida da nossa tela.
        // =========================================================================================
        public TelaPrincipal()
        {
            // Este comando é gerado pelo Visual Studio e é responsável por desenhar na tela
            // todos os componentes que nós arrastamos no modo [Design].
            InitializeComponent();
        }

        // =========================================================================================
        // EVENTO DE CARREGAMENTO DO FORMULÁRIO (LOAD)
        // Objetivo: Este método é disparado automaticamente um pouco depois do construtor,
        // logo antes da janela ser exibida para o usuário. É o lugar perfeito para carregar
        // dados iniciais.
        // =========================================================================================
        private void TelaPrincipal_Load(object sender, EventArgs e)
        {
            // Para manter o código organizado, ele apenas "chama" outro método que fará o trabalho pesado.
            CarregarVagas();
        }

        // =========================================================================================
        // MÉTODO PARA CARREGAR E EXIBIR AS VAGAS
        // Objetivo: Conectar no banco, buscar a lista de vagas e exibir na grade (DataGridView).
        // =========================================================================================
        private void CarregarVagas()
        {
            // O bloco 'try-catch' é um mecanismo de segurança. O programa tenta (try) executar o código.
            // Se qualquer erro acontecer, ele pula para o bloco 'catch' e exibe uma mensagem, sem travar.
            try
            {
                // A instrução 'using' é muito importante. Ela garante que, ao final do bloco,
                // a conexão com o banco de dados seja fechada automaticamente, mesmo se ocorrer um erro.
                using (MySqlConnection conexao = new MySqlConnection(connectionString))
                {
                    // Abre a comunicação com o banco de dados.
                    conexao.Open();

                    // Esta é a nossa consulta SQL, guardada em uma variável do tipo 'string'.
                    // "SELECT ... FROM ...": Seleciona as colunas Codigo, situacao e Placa.
                    // "LEFT JOIN ... ON ...": Junta a tabela Vagas com a Veiculos para podermos pegar a Placa.
                    // "ORDER BY ...": Ordena o resultado pelo código da vaga.
                    string sql = "SELECT v.Codigo, v.situacao, ve.Placa FROM Vagas v LEFT JOIN Veiculos ve ON v.VeiculoId = ve.Id ORDER BY v.Codigo";

                    // O MySqlDataAdapter é uma ferramenta que executa o comando SQL e "busca" os dados.
                    MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conexao);

                    // O DataTable é uma representação de uma tabela na memória do computador. Pense nela como uma "bandeja".
                    DataTable dt = new DataTable();

                    // O método Fill() diz ao 'adapter' para preencher nossa 'bandeja' (DataTable) com os dados do banco.
                    adapter.Fill(dt);

                    // Aqui, conectamos a nossa grade visual (dgvVagas) à nossa tabela em memória (dt).
                    // A grade se encarrega de desenhar as colunas e linhas automaticamente.
                    dgvVagas.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar as vagas: " + ex.Message);
            }
        }

        // =========================================================================================
        // EVENTO DE CLIQUE DO BOTÃO DE REGISTRAR ENTRADA
        // Objetivo: Executar toda a lógica de negócio para dar entrada em um veículo.
        // =========================================================================================
        // Cole este código no lugar do seu método btnRegistrarEntrada_Click existente
        private void btnRegistrarEntrada_Click(object sender, EventArgs e)
        {
            MessageBox.Show("DEBUG: Passo 1 - O botão foi clicado.");

            // --- VALIDAÇÃO ---
            if (string.IsNullOrWhiteSpace(txtPlaca.Text) ||
                string.IsNullOrWhiteSpace(txtModelo.Text) ||
                string.IsNullOrWhiteSpace(txtCor.Text))
            {
                MessageBox.Show("Por favor, preencha todos os campos do veículo.");
                return;
            }

            string placa = txtPlaca.Text.ToUpper();
            string modelo = txtModelo.Text;
            string cor = txtCor.Text;

            MySqlConnection conexao = new MySqlConnection(connectionString);
            MySqlTransaction transaction = null;

            try
            {
                conexao.Open();
                transaction = conexao.BeginTransaction();
                MessageBox.Show("DEBUG: Passo 2 - Conexão aberta e transação iniciada.");

                // --- 1. ENCONTRAR VAGA LIVRE ---
                long vagaId = -1;
                string sqlVagaLivre = "SELECT Id FROM Vagas WHERE situacao = 'Disponível' LIMIT 1";
                MySqlCommand cmdVagaLivre = new MySqlCommand(sqlVagaLivre, conexao, transaction);
                object resultVaga = cmdVagaLivre.ExecuteScalar();

                if (resultVaga == null || resultVaga == DBNull.Value)
                {
                    MessageBox.Show("DEBUG: Problema -> Nenhuma vaga 'Disponível' foi encontrada pela consulta SQL.");
                    transaction.Rollback();
                    return;
                }
                vagaId = Convert.ToInt64(resultVaga);
                MessageBox.Show("DEBUG: Passo 3 - Vaga livre encontrada. ID da Vaga: " + vagaId);

                // --- 2. CADASTRAR O VEÍCULO ---
                string sqlInsertVeiculo = "INSERT INTO Veiculos (Placa, Modelo, Cor) VALUES (@placa, @modelo, @cor)";
                MySqlCommand cmdInsertVeiculo = new MySqlCommand(sqlInsertVeiculo, conexao, transaction);
                cmdInsertVeiculo.Parameters.AddWithValue("@placa", placa);
                cmdInsertVeiculo.Parameters.AddWithValue("@modelo", modelo);
                cmdInsertVeiculo.Parameters.AddWithValue("@cor", cor);
                cmdInsertVeiculo.ExecuteNonQuery();
                long veiculoId = cmdInsertVeiculo.LastInsertedId;
                MessageBox.Show("DEBUG: Passo 4 - Veículo inserido. ID do Veículo: " + veiculoId);

                // --- 3. OCUPAR A VAGA ---
                string sqlUpdateVaga = "UPDATE Vagas SET situacao = 'Ocupada', VeiculoId = @veiculoId WHERE Id = @vagaId";
                MySqlCommand cmdUpdateVaga = new MySqlCommand(sqlUpdateVaga, conexao, transaction);
                cmdUpdateVaga.Parameters.AddWithValue("@veiculoId", veiculoId);
                cmdUpdateVaga.Parameters.AddWithValue("@vagaId", vagaId);
                cmdUpdateVaga.ExecuteNonQuery();
                MessageBox.Show("DEBUG: Passo 5 - Vaga atualizada. Comitando a transação.");

                transaction.Commit();
                MessageBox.Show("Entrada registrada com sucesso!"); // Mensagem de sucesso original

                // --- 4. ATUALIZAR A TELA ---
                CarregarVagas();
                txtPlaca.Clear();
                txtModelo.Clear();
                txtCor.Clear();
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                // Adicionei 'DEBUG' aqui também para sabermos se o erro está no bloco CATCH
                MessageBox.Show("DEBUG: Erro inesperado no bloco CATCH! Mensagem: " + ex.Message);
            }
            finally
            {
                if (conexao.State == ConnectionState.Open)
                {
                    conexao.Close();
                }
            }
        }

        // Substitua o seu método btnRegistrarSaida_Click inteiro por este
        private void btnRegistrarSaida_Click(object sender, EventArgs e)
        {
            // --- 1. VERIFICAR SE UMA VAGA FOI SELECIONADA ---
            if (dgvVagas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, selecione uma vaga na lista para registrar a saída.");
                return;
            }

            // --- 2. OBTER DADOS DA VAGA SELECIONADA ---
            string codigoVaga = dgvVagas.SelectedRows[0].Cells["Codigo"].Value.ToString();
            string situacaoVaga = dgvVagas.SelectedRows[0].Cells["situacao"].Value.ToString();

            // --- 3. VERIFICAR SE A VAGA JÁ ESTÁ DISPONÍVEL ---
            if (situacaoVaga == "Disponível")
            {
                MessageBox.Show("Esta vaga já está disponível.");
                return;
            }

            // --- 4. EXECUTAR A LÓGICA DE SAÍDA NO BANCO (AGORA COM TRANSAÇÃO) ---
            MySqlConnection conexao = new MySqlConnection(connectionString);
            MySqlTransaction transaction = null;

            try
            {
                conexao.Open();
                // Inicia a transação
                transaction = conexao.BeginTransaction();

                string sqlUpdate = "UPDATE Vagas SET situacao = 'Disponível', VeiculoId = NULL WHERE Codigo = @codigo";

                // Adiciona a transação ao comando
                MySqlCommand cmd = new MySqlCommand(sqlUpdate, conexao, transaction);
                cmd.Parameters.AddWithValue("@codigo", codigoVaga);

                cmd.ExecuteNonQuery();

                // Se o comando foi executado sem erros, o Commit SALVA PERMANENTEMENTE a alteração.
                transaction.Commit();

                MessageBox.Show("Saída registrada com sucesso!");

                // Agora, o CarregarVagas vai ler os dados que acabaram de ser salvos.
                CarregarVagas();
            }
            catch (Exception ex)
            {
                // Se der qualquer erro, o Rollback desfaz a tentativa de alteração.
                transaction?.Rollback();
                MessageBox.Show("Erro ao registrar saída: " + ex.Message);
            }
            finally
            {
                // Garante que a conexão sempre seja fechada.
                if (conexao.State == ConnectionState.Open)
                {
                    conexao.Close();
                }
            }
        }
    }
}