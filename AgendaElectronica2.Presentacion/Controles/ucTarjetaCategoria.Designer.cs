namespace AgendaElectronica2.Presentacion.Controles
{
    partial class ucTarjetaCategoria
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
            this.pnlIndicadorColor = new System.Windows.Forms.Panel();
            this.lblNombreCategoria = new System.Windows.Forms.Label();
            this.lblDescripcionCategoria = new System.Windows.Forms.Label();
            this.lblCantidadContactos = new System.Windows.Forms.Label();
            this.picModificar = new System.Windows.Forms.PictureBox();
            this.picEliminar = new System.Windows.Forms.PictureBox();
            this.pnlTarjeta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picModificar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picEliminar)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTarjeta
            // 
            this.pnlTarjeta.Controls.Add(this.picEliminar);
            this.pnlTarjeta.Controls.Add(this.picModificar);
            this.pnlTarjeta.Controls.Add(this.lblCantidadContactos);
            this.pnlTarjeta.Controls.Add(this.lblDescripcionCategoria);
            this.pnlTarjeta.Controls.Add(this.lblNombreCategoria);
            this.pnlTarjeta.Controls.Add(this.pnlIndicadorColor);
            this.pnlTarjeta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTarjeta.Location = new System.Drawing.Point(0, 0);
            this.pnlTarjeta.Name = "pnlTarjeta";
            this.pnlTarjeta.Padding = new System.Windows.Forms.Padding(15);
            this.pnlTarjeta.Size = new System.Drawing.Size(330, 170);
            this.pnlTarjeta.TabIndex = 0;
            // 
            // pnlIndicadorColor
            // 
            this.pnlIndicadorColor.BackColor = System.Drawing.Color.Turquoise;
            this.pnlIndicadorColor.Location = new System.Drawing.Point(15, 18);
            this.pnlIndicadorColor.Name = "pnlIndicadorColor";
            this.pnlIndicadorColor.Size = new System.Drawing.Size(12, 55);
            this.pnlIndicadorColor.TabIndex = 0;
            // 
            // lblNombreCategoria
            // 
            this.lblNombreCategoria.AutoEllipsis = true;
            this.lblNombreCategoria.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreCategoria.Location = new System.Drawing.Point(42, 15);
            this.lblNombreCategoria.Name = "lblNombreCategoria";
            this.lblNombreCategoria.Size = new System.Drawing.Size(250, 32);
            this.lblNombreCategoria.TabIndex = 1;
            this.lblNombreCategoria.Text = "Nombre de la categoría";
            this.lblNombreCategoria.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDescripcionCategoria
            // 
            this.lblDescripcionCategoria.AutoEllipsis = true;
            this.lblDescripcionCategoria.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescripcionCategoria.Location = new System.Drawing.Point(42, 47);
            this.lblDescripcionCategoria.Name = "lblDescripcionCategoria";
            this.lblDescripcionCategoria.Size = new System.Drawing.Size(250, 42);
            this.lblDescripcionCategoria.TabIndex = 2;
            this.lblDescripcionCategoria.Text = "Descripción de la categoría";
            // 
            // lblCantidadContactos
            // 
            this.lblCantidadContactos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidadContactos.Location = new System.Drawing.Point(42, 105);
            this.lblCantidadContactos.Name = "lblCantidadContactos";
            this.lblCantidadContactos.Size = new System.Drawing.Size(150, 26);
            this.lblCantidadContactos.TabIndex = 3;
            this.lblCantidadContactos.Text = "0 contactos";
            this.lblCantidadContactos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picModificar
            // 
            this.picModificar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.picModificar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picModificar.Location = new System.Drawing.Point(240, 125);
            this.picModificar.Name = "picModificar";
            this.picModificar.Size = new System.Drawing.Size(24, 24);
            this.picModificar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picModificar.TabIndex = 4;
            this.picModificar.TabStop = false;
            this.picModificar.Click += new System.EventHandler(this.picModificar_Click);
            // 
            // picEliminar
            // 
            this.picEliminar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.picEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picEliminar.Location = new System.Drawing.Point(280, 125);
            this.picEliminar.Name = "picEliminar";
            this.picEliminar.Size = new System.Drawing.Size(24, 24);
            this.picEliminar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picEliminar.TabIndex = 5;
            this.picEliminar.TabStop = false;
            this.picEliminar.Click += new System.EventHandler(this.picEliminar_Click);
            // 
            // ucTarjetaCategoria
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlTarjeta);
            this.Margin = new System.Windows.Forms.Padding(10);
            this.Name = "ucTarjetaCategoria";
            this.Size = new System.Drawing.Size(330, 170);
            this.pnlTarjeta.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picModificar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picEliminar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTarjeta;
        private System.Windows.Forms.Panel pnlIndicadorColor;
        private System.Windows.Forms.Label lblNombreCategoria;
        private System.Windows.Forms.Label lblDescripcionCategoria;
        private System.Windows.Forms.Label lblCantidadContactos;
        private System.Windows.Forms.PictureBox picModificar;
        private System.Windows.Forms.PictureBox picEliminar;
    }
}
