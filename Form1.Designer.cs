namespace LancamentosC_
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            dateTimePicker1 = new DateTimePicker();
            comboBox1 = new ComboBox();
            dataGridView1 = new DataGridView();
            descricao = new DataGridViewTextBoxColumn();
            valor = new DataGridViewTextBoxColumn();
            tipo = new DataGridViewTextBoxColumn();
            data = new DataGridViewTextBoxColumn();
            id = new DataGridViewTextBoxColumn();
            label5 = new Label();
            comboBox2 = new ComboBox();
            label6 = new Label();
            button2 = new Button();
            label7 = new Label();
            button3 = new Button();
            button4 = new Button();
            label9 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(42, 394);
            button1.Name = "button1";
            button1.Size = new Size(261, 47);
            button1.TabIndex = 0;
            button1.Text = "Lançar";
            button1.UseVisualStyleBackColor = true;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(42, 188);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(121, 23);
            textBox2.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(42, 120);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(124, 23);
            textBox1.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 102);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 4;
            label1.Text = "Descrição";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(42, 170);
            label2.Name = "label2";
            label2.Size = new Size(33, 15);
            label2.TabIndex = 5;
            label2.Text = "Valor";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(42, 233);
            label3.Name = "label3";
            label3.Size = new Size(116, 15);
            label3.TabIndex = 6;
            label3.Text = "Tipo de Lançamento";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(42, 313);
            label4.Name = "label4";
            label4.Size = new Size(116, 15);
            label4.TabIndex = 7;
            label4.Text = "Data de Lançamento";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(42, 331);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(252, 23);
            dateTimePicker1.TabIndex = 8;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Entrada", "Saída" });
            comboBox1.Location = new Point(42, 263);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 9;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { descricao, valor, tipo, data, id });
            dataGridView1.Location = new Point(388, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(487, 295);
            dataGridView1.TabIndex = 10;
            // 
            // descricao
            // 
            descricao.HeaderText = "Descrição";
            descricao.Name = "descricao";
            // 
            // valor
            // 
            valor.HeaderText = "Valor";
            valor.Name = "valor";
            // 
            // tipo
            // 
            tipo.HeaderText = "Tipo de Lançamento";
            tipo.Name = "tipo";
            // 
            // data
            // 
            data.HeaderText = "Data de lançamento";
            data.Name = "data";
            // 
            // id
            // 
            id.HeaderText = "ID";
            id.Name = "id";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(560, 313);
            label5.Name = "label5";
            label5.Size = new Size(65, 15);
            label5.TabIndex = 11;
            label5.Text = "Saldo Total";
            // 
            // comboBox2
            // 
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Entrada", "Saída", "Todos" });
            comboBox2.Location = new Point(388, 334);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(121, 23);
            comboBox2.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(388, 316);
            label6.Name = "label6";
            label6.Size = new Size(111, 15);
            label6.TabIndex = 13;
            label6.Text = "Filtrar lançamentos:";
            // 
            // button2
            // 
            button2.Image = Properties.Resources.lupa__1_;
            button2.Location = new Point(515, 331);
            button2.Name = "button2";
            button2.Size = new Size(40, 40);
            button2.TabIndex = 14;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(585, 343);
            label7.Name = "label7";
            label7.Size = new Size(13, 15);
            label7.TabIndex = 16;
            label7.Text = "0";
            // 
            // button3
            // 
            button3.Location = new Point(881, 115);
            button3.Name = "button3";
            button3.Size = new Size(138, 23);
            button3.TabIndex = 17;
            button3.Text = "Deletar";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(881, 144);
            button4.Name = "button4";
            button4.Size = new Size(138, 23);
            button4.TabIndex = 18;
            button4.Text = "Salvar Edição";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(881, 85);
            label9.Name = "label9";
            label9.Size = new Size(152, 15);
            label9.TabIndex = 20;
            label9.Text = "Edição de linha selecionada";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1048, 496);
            Controls.Add(label9);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(label7);
            Controls.Add(button2);
            Controls.Add(label6);
            Controls.Add(comboBox2);
            Controls.Add(label5);
            Controls.Add(dataGridView1);
            Controls.Add(comboBox1);
            Controls.Add(dateTimePicker1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(textBox2);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private DateTimePicker dateTimePicker1;
        private ComboBox comboBox1;
        private DataGridView dataGridView1;
        private Label label5;
        private ComboBox comboBox2;
        private Label label6;
        private Button button2;
        private Label label7;
        private Button button3;
        private Button button4;
        private Label label9;
        private DataGridViewTextBoxColumn descricao;
        private DataGridViewTextBoxColumn valor;
        private DataGridViewTextBoxColumn tipo;
        private DataGridViewTextBoxColumn data;
        private DataGridViewTextBoxColumn id;
    }
}
