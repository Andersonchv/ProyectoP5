namespace ProyectoP5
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            button1 = new Button();
            lblTituloSistema = new Label();
            SuspendLayout();
            // 
            // button1
            // 

            button1.Location = new Point(30, 130);
            button1.Name = "button1";

            button1.Size = new Size(820, 90);
            button1.TabIndex = 0;

            button1.Text = "GESTIÓN DE USUARIOS";

            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;

            ClientSize = new Size(880, 400);
            lblTituloSistema.Name = "lblTituloSistema";
            lblTituloSistema.Text = "NexoVentas | USUARIOS";
            lblTituloSistema.Location = new Point(30, 20);
            lblTituloSistema.Size = new Size(820, 48);
            lblTituloSistema.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTituloSistema.ForeColor = Color.FromArgb(35, 55, 85);
            Controls.Add(lblTituloSistema);
            Controls.Add(button1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";

            Text = "NexoVentas - Acceso a usuarios";
            Load += Form1_Load;
            button1.BackColor = Color.FromArgb(30, 110, 205);
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.UseVisualStyleBackColor = false;

            button1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            button1.TextAlign = ContentAlignment.MiddleCenter;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 247, 250);
            StartPosition = FormStartPosition.CenterScreen;
            button1.FlatAppearance.BorderSize = 0;
            button1.Cursor = Cursors.Hand;
            ResumeLayout(false);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        #endregion

        private Button button1;
        private Label lblTituloSistema;
    }
}
