using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LancamentosC_
{
    public partial class Form1 : Form
    {
        // Função para atualizar saldo
        public static double Atualizar()
        {
            string connectionString = "Data Source=localhost;Initial Catalog=db_Avaliacao;Integrated Security=True;";
            string saidaTotalQuery = "SELECT ISNULL(SUM(valor), 0) FROM lancamentos WHERE tipo_lancamento = @tipoSaida";
            string entradaTotalQuery = "SELECT ISNULL(SUM(valor), 0) FROM lancamentos WHERE tipo_lancamento = @tipoEntrada";

            try
            {
                using (SqlConnection conexao = new SqlConnection(connectionString))
                {
                    conexao.Open();

                    using (SqlCommand saidaCmd = new SqlCommand(saidaTotalQuery, conexao))
                    {
                        saidaCmd.Parameters.AddWithValue("@tipoSaida", "Saída");
                        object saidaResult = saidaCmd.ExecuteScalar();
                        double saidaTotal = Convert.ToDouble(saidaResult);

                        using (SqlCommand entradaCmd = new SqlCommand(entradaTotalQuery, conexao))
                        {
                            entradaCmd.Parameters.AddWithValue("@tipoEntrada", "Entrada");
                            object entradaResult = entradaCmd.ExecuteScalar();
                            double entradaTotal = Convert.ToDouble(entradaResult);

                            return entradaTotal - saidaTotal;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar saldo: " + ex.Message);
                return 0;
            }
        }

        public Form1()
        {
            InitializeComponent();
            button1.Click += button1_Click;
        }

        // Botão de adicionar lançamento
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("Insira todos os dados");
                return;
            }

            if (!double.TryParse(textBox2.Text, out double numero))
            {
                MessageBox.Show("Valor inválido");
                return;
            }
            if (numero < 0)
            {
                MessageBox.Show("Digite um valor positivo");
                return;
            }

            string connectionString = "Data Source=localhost;Initial Catalog=db_Avaliacao;Integrated Security=True;";

            string query = @"INSERT INTO lancamentos 
                    (Descrição, Valor, Data_de_lancamento, Tipo_lancamento) 
                    OUTPUT INSERTED.id_lancamento
                    VALUES (@Descrição, @Valor, @Data_de_lancamento, @Tipo_lancamento)";

            try
            {
                using (SqlConnection conexao = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conexao))
                {
                    cmd.Parameters.AddWithValue("@Descrição", textBox1.Text);
                    cmd.Parameters.AddWithValue("@Valor", numero);
                    cmd.Parameters.AddWithValue("@Data_de_lancamento", dateTimePicker1.Value.Date);
                    cmd.Parameters.AddWithValue("@Tipo_lancamento", comboBox1.Text);

                    conexao.Open();

                    int novoID = Convert.ToInt32(cmd.ExecuteScalar());

                    MessageBox.Show("Lançamento adicionado com sucesso!");

                    int rowIndex = dataGridView1.Rows.Add();
                    dataGridView1.Rows[rowIndex].Cells[0].Value = textBox1.Text.Trim();
                    dataGridView1.Rows[rowIndex].Cells[1].Value = numero.ToString("N2", CultureInfo.CurrentCulture);
                    dataGridView1.Rows[rowIndex].Cells[2].Value = comboBox1.Text.Trim();
                    dataGridView1.Rows[rowIndex].Cells[3].Value = dateTimePicker1.Value.ToShortDateString();
                    dataGridView1.Rows[rowIndex].Cells[4].Value = novoID;

                    double saldoAtualizado = Atualizar();
                    label7.Text = "Saldo Atual: " + saldoAtualizado.ToString("C2", CultureInfo.CurrentCulture);
                }
                textBox1.Clear();
                textBox2.Clear();
                comboBox1.SelectedIndex = -1;
                textBox1.Focus();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao inserir lançamento: " + ex.Message);
                return;
            }
        }

        // Carregar dados ao iniciar o formulário
        private void Form1_Load(object sender, EventArgs e)
        {
            string connectionString = "Data Source=localhost;Initial Catalog=db_Avaliacao;Integrated Security=True;";
            string query = "SELECT * FROM lancamentos";

            using (SqlConnection conexao = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conexao))
            {
                conexao.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                dataGridView1.Rows.Clear();
                while (reader.Read())
                {
                    int rowIndex = dataGridView1.Rows.Add();
                    dataGridView1.Rows[rowIndex].Cells[0].Value = reader["Descrição"].ToString();
                    dataGridView1.Rows[rowIndex].Cells[1].Value = Convert.ToDouble(reader["Valor"]).ToString("N2", CultureInfo.CurrentCulture);
                    dataGridView1.Rows[rowIndex].Cells[2].Value = reader["Tipo_lancamento"].ToString();
                    dataGridView1.Rows[rowIndex].Cells[3].Value = Convert.ToDateTime(reader["Data_de_lancamento"]).ToShortDateString();
                    dataGridView1.Rows[rowIndex].Cells[4].Value = reader["id_lancamento"].ToString();
                }
            }

            label7.Text = "Saldo Atual: " + Atualizar().ToString("C2");
        }

        // Botão de filtrar registros
        private void button2_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=localhost;Initial Catalog=db_Avaliacao;Integrated Security=True;";
            string query = comboBox2.Text == "Todos"
                ? "SELECT * FROM lancamentos"
                : "SELECT * FROM lancamentos WHERE Tipo_lancamento = @tipo";

            try
            {
                using (SqlConnection conexao = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conexao))
                {
                    if (comboBox2.Text != "Todos")
                        cmd.Parameters.AddWithValue("@tipo", comboBox2.Text);

                    conexao.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    dataGridView1.Rows.Clear();
                    while (reader.Read())
                    {
                        int rowIndex = dataGridView1.Rows.Add();
                        dataGridView1.Rows[rowIndex].Cells[0].Value = reader["Descrição"].ToString();
                        dataGridView1.Rows[rowIndex].Cells[1].Value = Convert.ToDouble(reader["Valor"]).ToString("N2", CultureInfo.CurrentCulture);
                        dataGridView1.Rows[rowIndex].Cells[2].Value = reader["Tipo_lancamento"].ToString();
                        dataGridView1.Rows[rowIndex].Cells[3].Value = Convert.ToDateTime(reader["Data_de_lancamento"]).ToShortDateString();
                        dataGridView1.Rows[rowIndex].Cells[4].Value = reader["id_lancamento"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao filtrar: " + ex.Message);
            }
        }

        // Botão de deletar registro selecionado
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                try
                {
                    int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[4].Value);

                    string connectionString = "Data Source=localhost;Initial Catalog=db_Avaliacao;Integrated Security=True;";
                    string query = "DELETE FROM lancamentos WHERE id_lancamento  = @id";

                    using (SqlConnection conexao = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand(query, conexao))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        conexao.Open();
                        cmd.ExecuteNonQuery();
                    }

                    int rowIndex = dataGridView1.CurrentRow.Index;
                    dataGridView1.Rows.RemoveAt(rowIndex);

                    MessageBox.Show("Registro deletado com sucesso!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao deletar: " + ex.Message);
                }
            }
        }
        // Botão de salvar edições 

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;

                    int id = Convert.ToInt32(row.Cells[4].Value);
                    string descricao = row.Cells[0].Value.ToString();
                    decimal valor = decimal.Parse(row.Cells[1].Value.ToString(), CultureInfo.CurrentCulture);
                    DateTime data = Convert.ToDateTime(row.Cells[3].Value);
                    string tipo = row.Cells[2].Value.ToString(); 

                    string conn = "Data Source=localhost;Initial Catalog=db_Avaliacao;Integrated Security=True;";

                    string query = @"UPDATE lancamentos 
                             SET Descrição = @descricao, 
                                 Valor = @valor, 
                                 Data_de_lancamento = @data,
                                 Tipo_lancamento = @tipo
                             WHERE id_lancamento = @id";

                    using (SqlConnection conexao = new SqlConnection(conn))
                    using (SqlCommand cmd = new SqlCommand(query, conexao))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@descricao", descricao);
                        cmd.Parameters.AddWithValue("@valor", valor);
                        cmd.Parameters.AddWithValue("@data", data);
                        cmd.Parameters.AddWithValue("@tipo", tipo);

                        conexao.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                Atualizar();
                double saldoEditado = Atualizar();

                label7.Text = "Saldo Atual: " + saldoEditado.ToString("C2", CultureInfo.CurrentCulture);

                MessageBox.Show("Alterações salvas com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message);
            }
        }



    }

}
