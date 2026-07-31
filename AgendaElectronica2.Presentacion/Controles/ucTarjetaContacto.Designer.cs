namespace AgendaElectronica2.Presentacion.Controles
{
    partial class ucTarjetaContacto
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlTarjeta = new System.Windows.Forms.Panel();
            this.picEliminar = new System.Windows.Forms.PictureBox();
            this.picModificar = new System.Windows.Forms.PictureBox();
            this.picFavorito = new System.Windows.Forms.PictureBox();
            this.lblCorreo = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblEmpresaCargo = new System.Windows.Forms.Label();
            this.lblNombreCompleto = new System.Windows.Forms.Label();
            this.picFotografia = new System.Windows.Forms.PictureBox();
            this.pnlTarjeta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picEliminar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picModificar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFavorito)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFotografia)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTarjeta
            // 
            this.pnlTarjeta.Controls.Add(this.picEliminar);
            this.pnlTarjeta.Controls.Add(this.picModificar);
            this.pnlTarjeta.Controls.Add(this.picFavorito);
            this.pnlTarjeta.Controls.Add(this.lblCorreo);
            this.pnlTarjeta.Controls.Add(this.lblTelefono);
            this.pnlTarjeta.Controls.Add(this.lblEmpresaCargo);
            this.pnlTarjeta.Controls.Add(this.lblNombreCompleto);
            this.pnlTarjeta.Controls.Add(this.picFotografia);
            this.pnlTarjeta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTarjeta.Location = new System.Drawing.Point(0, 0);
            this.pnlTarjeta.Name = "pnlTarjeta";
            this.pnlTarjeta.Padding = new System.Windows.Forms.Padding(15);
            this.pnlTarjeta.Size = new System.Drawing.Size(330, 215);
            this.pnlTarjeta.TabIndex = 0;
            // 
            // picEliminar
            // 
            this.picEliminar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.picEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picEliminar.Location = new System.Drawing.Point(280, 172);
            this.picEliminar.Name = "picEliminar";
            this.picEliminar.Size = new System.Drawing.Size(24, 24);
            this.picEliminar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picEliminar.TabIndex = 7;
            this.picEliminar.TabStop = false;
            this.picEliminar.Click += new System.EventHandler(this.picEliminar_Click);
            // 
            // picModificar
            // 
            this.picModificar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.picModificar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picModificar.Location = new System.Drawing.Point(240, 172);
            this.picModificar.Name = "picModificar";
            this.picModificar.Size = new System.Drawing.Size(24, 24);
            this.picModificar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picModificar.TabIndex = 6;
            this.picModificar.TabStop = false;
            this.picModificar.Click += new System.EventHandler(this.picModificar_Click);
            // 
            // picFavorito
            // 
            this.picFavorito.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picFavorito.Location = new System.Drawing.Point(285, 18);
            this.picFavorito.Name = "picFavorito";
            this.picFavorito.Size = new System.Drawing.Size(24, 24);
            this.picFavorito.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFavorito.TabIndex = 5;
            this.picFavorito.TabStop = false;
            this.picFavorito.Click += new System.EventHandler(this.picFavorito_Click);
            // 
            // lblCorreo
            // 
            this.lblCorreo.AutoEllipsis = true;
            this.lblCorreo.Location = new System.Drawing.Point(15, 122);
            this.lblCorreo.Name = "lblCorreo";
            this.lblCorreo.Size = new System.Drawing.Size(285, 26);
            this.lblCorreo.TabIndex = 4;
            this.lblCorreo.Text = "Correo no disponible";
            this.lblCorreo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoEllipsis = true;
            this.lblTelefono.Location = new System.Drawing.Point(15, 92);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(285, 26);
            this.lblTelefono.TabIndex = 3;
            this.lblTelefono.Text = "Teléfono no disponible";
            this.lblTelefono.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblEmpresaCargo
            // 
            this.lblEmpresaCargo.AutoEllipsis = true;
            this.lblEmpresaCargo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpresaCargo.Location = new System.Drawing.Point(90, 47);
            this.lblEmpresaCargo.Name = "lblEmpresaCargo";
            this.lblEmpresaCargo.Size = new System.Drawing.Size(180, 26);
            this.lblEmpresaCargo.TabIndex = 2;
            this.lblEmpresaCargo.Text = "Empresa o cargo";
            this.lblEmpresaCargo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNombreCompleto
            // 
            this.lblNombreCompleto.AutoEllipsis = true;
            this.lblNombreCompleto.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreCompleto.Location = new System.Drawing.Point(90, 15);
            this.lblNombreCompleto.Name = "lblNombreCompleto";
            this.lblNombreCompleto.Size = new System.Drawing.Size(180, 32);
            this.lblNombreCompleto.TabIndex = 1;
            this.lblNombreCompleto.Text = "Nombre del contacto";
            this.lblNombreCompleto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picFotografia
            // 
            this.picFotografia.Location = new System.Drawing.Point(15, 15);
            this.picFotografia.Name = "picFotografia";
            this.picFotografia.Size = new System.Drawing.Size(60, 60);
            this.picFotografia.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFotografia.TabIndex = 0;
            this.picFotografia.TabStop = false;
            // 
            // ucTarjetaContacto
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlTarjeta);
            this.Margin = new System.Windows.Forms.Padding(10);
            this.MinimumSize = new System.Drawing.Size(330, 215);
            this.Name = "ucTarjetaContacto";
            this.Size = new System.Drawing.Size(330, 215);
            this.pnlTarjeta.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picEliminar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picModificar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFavorito)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFotografia)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTarjeta;
        private System.Windows.Forms.Label lblNombreCompleto;
        private System.Windows.Forms.PictureBox picFotografia;
        private System.Windows.Forms.Label lblEmpresaCargo;
        private System.Windows.Forms.Label lblCorreo;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.PictureBox picFavorito;
        private System.Windows.Forms.PictureBox picModificar;
        private System.Windows.Forms.PictureBox picEliminar;
    }
}
