namespace ProyectoP5.Presentacion
{
    partial class Eliminar_usuarios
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
            button3 = new Button();
            label1 = new Label();
            dgvbuscar = new DataGridView();
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvbuscar).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(30, 105);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(650, 25);
            textBox1.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(30, 110, 205);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10F);
            button1.ForeColor = Color.White;
            button1.Location = new Point(700, 100);
            button1.Name = "button1";
            button1.Size = new Size(150, 38);
            button1.TabIndex = 2;
            button1.Text = "Buscar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(52, 73, 94);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 10F);
            button2.ForeColor = Color.White;
            button2.Location = new Point(30, 490);
            button2.Name = "button2";
            button2.Size = new Size(190, 40);
            button2.TabIndex = 3;
            button2.Text = "Volver al menú";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(175, 65, 65);
            button3.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 10F);
            button3.ForeColor = Color.White;
            button3.Location = new Point(660, 490);
            button3.Name = "button3";
            button3.Size = new Size(190, 40);
            button3.TabIndex = 4;
            button3.Text = "Eliminar";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(35, 55, 85);
            label1.Location = new Point(30, 20);
            label1.Name = "label1";
            label1.Size = new Size(780, 48);
            label1.TabIndex = 5;
            label1.Text = "ELIMINAR USUARIO";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvbuscar
            // 
            dgvbuscar.BackgroundColor = Color.White;
            dgvbuscar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvbuscar.GridColor = Color.FromArgb(190, 200, 210);
            dgvbuscar.Location = new Point(30, 160);
            dgvbuscar.Name = "dgvbuscar";
            dgvbuscar.Size = new Size(820, 300);
            dgvbuscar.TabIndex = 6;
            dgvbuscar.CellClick += dgvbuscar_CellClick;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(110, 120, 130);
            button4.Cursor = Cursors.Hand;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 10F);
            button4.ForeColor = Color.White;
            button4.Location = new Point(460, 490);
            button4.Name = "button4";
            button4.Size = new Size(180, 40);
            button4.TabIndex = 7;
            button4.Text = "Limpiar";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // Eliminar_usuarios
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(245, 247, 250);
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(880, 560);
            Controls.Add(button4);
            Controls.Add(dgvbuscar);
            Controls.Add(label1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Font = new Font("Segoe UI", 10F);
            Name = "Eliminar_usuarios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NexoVentas - Eliminar usuarios";
            FormClosed += Eliminar_usuarios_FormClosed;
            Load += Eliminar_usuarios_Load;
            ((System.ComponentModel.ISupportInitialize)dgvbuscar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label label1;
        private DataGridView dgvbuscar;
        private Button button4;
    }
}