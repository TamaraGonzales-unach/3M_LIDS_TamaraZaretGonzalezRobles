namespace _3M_LIDS_TamaraZaretGonzalezRobles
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
            btnAceptar = new Button();
            btnCerrar = new Button();
            lblNombre = new Label();
            txtNombre = new TextBox();
            SuspendLayout();
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(87, 333);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(259, 58);
            btnAceptar.TabIndex = 0;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += button1_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(567, 332);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(175, 59);
            btnCerrar.TabIndex = 1;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(116, 134);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(196, 54);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:";
            lblNombre.Click += label1_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(340, 134);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(422, 47);
            txtNombre.TabIndex = 3;
            txtNombre.TextChanged += textBox1_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1041, 705);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(btnCerrar);
            Controls.Add(btnAceptar);
            Name = "Form1";
            Text = "Practica02- Ventana en blanco";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAceptar;
        private Button btnCerrar;
        private Label lblNombre;
        private TextBox txtNombre;
    }
}
