namespace ProyectoP5.Presentacion
{
    partial class Gestiondeusuarios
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Gestiondeusuarios));
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            label1 = new Label();
            button1 = new Button();
            panel1 = new Panel();
            button5 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // button4
            // 

            button4.ImageAlign = ContentAlignment.MiddleRight;

            button4.Location = new Point(0, 205);
            button4.Name = "button4";

            button4.Size = new Size(400, 90);
            button4.TabIndex = 10;

            button4.Text = "Actualizar usuario";


            button4.Click += button4_Click;
            // 
            // button3
            // 

            button3.ImageAlign = ContentAlignment.MiddleRight;

            button3.Location = new Point(420, 85);
            button3.Name = "button3";

            button3.Size = new Size(400, 90);
            button3.TabIndex = 9;

            button3.Text = "Consultar usuario";


            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackgroundImageLayout = ImageLayout.Zoom;

            button2.ImageAlign = ContentAlignment.MiddleRight;

            button2.Location = new Point(420, 205);
            button2.Name = "button2";

            button2.Size = new Size(400, 90);
            button2.TabIndex = 9;

            button2.Text = "Eliminar usuario";


            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;

            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;

            label1.Size = new Size(820, 48);
            label1.TabIndex = 0;

            label1.Text = "GESTIÓN DE USUARIOS";

            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // button1
            // 

            button1.ImageAlign = ContentAlignment.MiddleRight;

            button1.Location = new Point(0, 85);
            button1.Name = "button1";

            button1.Size = new Size(400, 90);
            button1.TabIndex = 5;

            button1.Text = "Registrar usuario";


            button1.Click += button1_Click;
            // 
            // panel1
            // 

            panel1.BorderStyle = BorderStyle.None;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);

            panel1.Location = new Point(30, 20);
            panel1.Name = "panel1";

            panel1.Size = new Size(820, 340);
            panel1.TabIndex = 11;
            // 
            // button5
            // 

            button5.Location = new Point(30, 390);
            button5.Name = "button5";

            button5.Size = new Size(190, 40);
            button5.TabIndex = 12;

            button5.Text = "Atrás al menú";

            button5.Click += button5_Click;
            // 
            // Gestiondeusuarios
            // 
            AutoScaleMode = AutoScaleMode.None;

            BackgroundImageLayout = ImageLayout.Stretch;

            ClientSize = new Size(880, 460);
            Controls.Add(button5);
            Controls.Add(panel1);
            Name = "Gestiondeusuarios";

            Text = "NexoVentas - Gestión de usuarios";
            FormClosed += Gestiondeusuarios_FormClosed;
            Load += Gestiondeusuarios_Load;
            panel1.ResumeLayout(false);
            button4.BackColor = Color.FromArgb(30, 110, 205);
            button4.ForeColor = Color.White;
            button4.FlatStyle = FlatStyle.Flat;
            button4.UseVisualStyleBackColor = false;

            button4.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button4.TextAlign = ContentAlignment.MiddleCenter;
            button3.BackColor = Color.FromArgb(30, 110, 205);
            button3.ForeColor = Color.White;
            button3.FlatStyle = FlatStyle.Flat;
            button3.UseVisualStyleBackColor = false;

            button3.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button3.TextAlign = ContentAlignment.MiddleCenter;
            button2.BackColor = Color.FromArgb(175, 65, 65);
            button2.ForeColor = Color.White;
            button2.FlatStyle = FlatStyle.Flat;
            button2.UseVisualStyleBackColor = false;

            button2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button2.TextAlign = ContentAlignment.MiddleCenter;

            label1.Font = new Font("Segoe UI", 22F, FontStyle.Bold);

            label1.ForeColor = Color.FromArgb(35, 55, 85);
            button1.BackColor = Color.FromArgb(30, 135, 75);
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.UseVisualStyleBackColor = false;

            button1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button1.TextAlign = ContentAlignment.MiddleCenter;
            button5.BackColor = Color.FromArgb(52, 73, 94);
            button5.ForeColor = Color.White;
            button5.FlatStyle = FlatStyle.Flat;
            button5.UseVisualStyleBackColor = false;
            button5.Font = new Font("Segoe UI", 10F);
            button5.TextAlign = ContentAlignment.MiddleCenter;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 247, 250);
            StartPosition = FormStartPosition.CenterScreen;
            button4.FlatAppearance.BorderSize = 0;
            button4.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderSize = 0;
            button3.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.Cursor = Cursors.Hand;
            button5.FlatAppearance.BorderSize = 0;
            button5.Cursor = Cursors.Hand;
            panel1.BackColor = Color.FromArgb(245, 247, 250);
            label1.AutoSize = false;
            ResumeLayout(false);
        }

        #endregion
        private Button button4;
        private Button button3;
        private Button button2;
        private Label label1;
        private Button button1;
        private Panel panel1;
        private Button button5;
    }
}