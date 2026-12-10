namespace ProyectoP5.Presentacion
{
    partial class Consultar_usuario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            label1 = new Label();
            dgvBuscar = new DataGridView();
            button3 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBuscar).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 

            textBox1.Location = new Point(30, 105);
            textBox1.Name = "textBox1";

            textBox1.Size = new Size(530, 30);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // button1
            // 

            button1.Location = new Point(580, 100);
            button1.Name = "button1";

            button1.Size = new Size(125, 38);
            button1.TabIndex = 2;
            button1.Text = "Buscar";

            button1.Click += button1_Click;
            // 
            // button2
            // 

            button2.Location = new Point(30, 465);
            button2.Name = "button2";

            button2.Size = new Size(190, 40);
            button2.TabIndex = 3;

            button2.Text = "Atrás al menú";

            button2.Click += button2_Click;
            // 
            // label1
            // 

            label1.Location = new Point(30, 20);
            label1.Name = "label1";

            label1.Size = new Size(780, 48);
            label1.TabIndex = 6;

            label1.Text = "CONSULTA DE USUARIOS";

            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvBuscar
            // 
            dgvBuscar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            dgvBuscar.Location = new Point(30, 160);
            dgvBuscar.Name = "dgvBuscar";

            dgvBuscar.Size = new Size(820, 280);
            dgvBuscar.TabIndex = 7;
            dgvBuscar.CellContentClick += dgvBuscar_CellContentClick;
            // 
            // button3
            // 

            button3.Location = new Point(725, 100);
            button3.Name = "button3";

            button3.Size = new Size(125, 38);
            button3.TabIndex = 8;
            button3.Text = "Limpiar";

            button3.Click += button3_Click;
            // 
            // Consultar_usuario
            // 
            AutoScaleMode = AutoScaleMode.None;

            ClientSize = new Size(880, 530);
            Controls.Add(button3);
            Controls.Add(dgvBuscar);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Name = "Consultar_usuario";

            StartPosition = FormStartPosition.CenterScreen;

            Text = "NexoVentas - Consultar usuario";
            FormClosed += Consultar_usuario_FormClosed;
            Load += Consultar_usuario_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBuscar).EndInit();
            button1.BackColor = Color.FromArgb(30, 110, 205);
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.UseVisualStyleBackColor = false;
            button1.Font = new Font("Segoe UI", 10F);
            button1.TextAlign = ContentAlignment.MiddleCenter;
            button2.BackColor = Color.FromArgb(52, 73, 94);
            button2.ForeColor = Color.White;
            button2.FlatStyle = FlatStyle.Flat;
            button2.UseVisualStyleBackColor = false;
            button2.Font = new Font("Segoe UI", 10F);
            button2.TextAlign = ContentAlignment.MiddleCenter;

            label1.Font = new Font("Segoe UI", 22F, FontStyle.Bold);

            label1.ForeColor = Color.FromArgb(35, 55, 85);

            dgvBuscar.BackgroundColor = Color.White;
            button3.BackColor = Color.FromArgb(110, 120, 130);
            button3.ForeColor = Color.White;
            button3.FlatStyle = FlatStyle.Flat;
            button3.UseVisualStyleBackColor = false;
            button3.Font = new Font("Segoe UI", 10F);
            button3.TextAlign = ContentAlignment.MiddleCenter;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 247, 250);
            button1.FlatAppearance.BorderSize = 0;
            button1.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderSize = 0;
            button3.Cursor = Cursors.Hand;
            label1.AutoSize = false;
            dgvBuscar.BorderStyle = BorderStyle.FixedSingle;
            dgvBuscar.GridColor = Color.FromArgb(190, 200, 210);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox textBox1;
        private Button button1;
        private Button button2;
        private Label label1;
        private DataGridView dgvBuscar;
        private Button button3;
    }
}