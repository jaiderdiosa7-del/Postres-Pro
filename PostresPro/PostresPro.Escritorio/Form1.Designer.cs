namespace PostresPro.Escritorio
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
            lblTitulo = new Label();
            btnClientes = new Button();
            btnPedidos = new Button();
            btnSalir = new Button();
            lblDescripcion = new Label();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Light", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(244, 23);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(318, 65);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "\tPOSTRES PRO";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnClientes
            // 
            btnClientes.BackColor = Color.LightBlue;
            btnClientes.FlatStyle = FlatStyle.Flat;
            btnClientes.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClientes.Location = new Point(90, 221);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(220, 65);
            btnClientes.TabIndex = 1;
            btnClientes.Text = "CLIENTES";
            btnClientes.UseVisualStyleBackColor = false;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnPedidos
            // 
            btnPedidos.BackColor = Color.LightSalmon;
            btnPedidos.FlatStyle = FlatStyle.Flat;
            btnPedidos.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPedidos.Location = new Point(497, 221);
            btnPedidos.Name = "btnPedidos";
            btnPedidos.Size = new Size(220, 65);
            btnPedidos.TabIndex = 2;
            btnPedidos.Text = "\tPEDIDOS";
            btnPedidos.UseVisualStyleBackColor = false;
            btnPedidos.Click += btnPedidos_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Gainsboro;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Location = new Point(338, 316);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(120, 40);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.ForeColor = Color.Black;
            lblDescripcion.Location = new Point(227, 111);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(335, 25);
            lblDescripcion.TabIndex = 4;
            lblDescripcion.Text = "Sistema de gestión de clientes y pedidos";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 241, 223);
            ClientSize = new Size(828, 494);
            Controls.Add(lblDescripcion);
            Controls.Add(btnSalir);
            Controls.Add(btnPedidos);
            Controls.Add(btnClientes);
            Controls.Add(lblTitulo);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "\tPostres Pro";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Button btnClientes;
        private Button btnPedidos;
        private Button btnSalir;
        private Label lblDescripcion;
    }
}
