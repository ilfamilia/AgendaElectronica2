namespace AgendaElectronica2.Presentacion
{
    partial class frmPrincipal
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
            this.pnlBarraSuperior = new System.Windows.Forms.Panel();
            this.lblTituloAplicacion = new System.Windows.Forms.Label();
            this.pnlMenuLateral = new System.Windows.Forms.Panel();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.pnlBotonesVentana = new System.Windows.Forms.Panel();
            this.pnlBarraSuperior.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBarraSuperior
            // 
            this.pnlBarraSuperior.Controls.Add(this.pnlBotonesVentana);
            this.pnlBarraSuperior.Controls.Add(this.lblTituloAplicacion);
            this.pnlBarraSuperior.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBarraSuperior.Location = new System.Drawing.Point(0, 0);
            this.pnlBarraSuperior.Name = "pnlBarraSuperior";
            this.pnlBarraSuperior.Size = new System.Drawing.Size(1200, 70);
            this.pnlBarraSuperior.TabIndex = 0;
            // 
            // lblTituloAplicacion
            // 
            this.lblTituloAplicacion.AutoSize = true;
            this.lblTituloAplicacion.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloAplicacion.ForeColor = System.Drawing.Color.White;
            this.lblTituloAplicacion.Location = new System.Drawing.Point(18, 11);
            this.lblTituloAplicacion.Name = "lblTituloAplicacion";
            this.lblTituloAplicacion.Size = new System.Drawing.Size(464, 65);
            this.lblTituloAplicacion.TabIndex = 0;
            this.lblTituloAplicacion.Text = "Agenda Electrónica";
            this.lblTituloAplicacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlMenuLateral
            // 
            this.pnlMenuLateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenuLateral.Location = new System.Drawing.Point(0, 70);
            this.pnlMenuLateral.Name = "pnlMenuLateral";
            this.pnlMenuLateral.Size = new System.Drawing.Size(220, 650);
            this.pnlMenuLateral.TabIndex = 1;
            // 
            // pnlContenido
            // 
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location = new System.Drawing.Point(220, 70);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Size = new System.Drawing.Size(980, 650);
            this.pnlContenido.TabIndex = 2;
            // 
            // pnlBotonesVentana
            // 
            this.pnlBotonesVentana.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlBotonesVentana.Location = new System.Drawing.Point(1065, 0);
            this.pnlBotonesVentana.Name = "pnlBotonesVentana";
            this.pnlBotonesVentana.Size = new System.Drawing.Size(135, 70);
            this.pnlBotonesVentana.TabIndex = 1;
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(22F, 52F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlMenuLateral);
            this.Controls.Add(this.pnlBarraSuperior);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "frmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Agenda Electrónica";
            this.pnlBarraSuperior.ResumeLayout(false);
            this.pnlBarraSuperior.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBarraSuperior;
        private System.Windows.Forms.Panel pnlMenuLateral;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Label lblTituloAplicacion;
        private System.Windows.Forms.Panel pnlBotonesVentana;
    }
}

