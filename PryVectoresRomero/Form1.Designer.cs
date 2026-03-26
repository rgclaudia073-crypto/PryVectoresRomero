namespace PryVectoresRomero
{
    partial class frmVectores
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.grbCargaDatos = new System.Windows.Forms.GroupBox();
            this.lblNombreyApellido = new System.Windows.Forms.Label();
            this.btnCargar = new System.Windows.Forms.Button();
            this.txtNombreyApellido = new System.Windows.Forms.TextBox();
            this.grbListadodeDatos = new System.Windows.Forms.GroupBox();
            this.btnListarconFor = new System.Windows.Forms.Button();
            this.btnListarconWhile = new System.Windows.Forms.Button();
            this.lstPersonas = new System.Windows.Forms.ListBox();
            this.grbCargaDatos.SuspendLayout();
            this.grbListadodeDatos.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbCargaDatos
            // 
            this.grbCargaDatos.Controls.Add(this.txtNombreyApellido);
            this.grbCargaDatos.Controls.Add(this.btnCargar);
            this.grbCargaDatos.Controls.Add(this.lblNombreyApellido);
            this.grbCargaDatos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbCargaDatos.Location = new System.Drawing.Point(26, 28);
            this.grbCargaDatos.Name = "grbCargaDatos";
            this.grbCargaDatos.Size = new System.Drawing.Size(411, 207);
            this.grbCargaDatos.TabIndex = 0;
            this.grbCargaDatos.TabStop = false;
            this.grbCargaDatos.Text = "Carga de Datos";
            // 
            // lblNombreyApellido
            // 
            this.lblNombreyApellido.AutoSize = true;
            this.lblNombreyApellido.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreyApellido.Location = new System.Drawing.Point(24, 49);
            this.lblNombreyApellido.Name = "lblNombreyApellido";
            this.lblNombreyApellido.Size = new System.Drawing.Size(167, 24);
            this.lblNombreyApellido.TabIndex = 0;
            this.lblNombreyApellido.Text = "Nombre y Apellido";
            // 
            // btnCargar
            // 
            this.btnCargar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCargar.Location = new System.Drawing.Point(197, 107);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(191, 38);
            this.btnCargar.TabIndex = 1;
            this.btnCargar.Text = "Cargar";
            this.btnCargar.UseVisualStyleBackColor = true;
            this.btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            // 
            // txtNombreyApellido
            // 
            this.txtNombreyApellido.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombreyApellido.Location = new System.Drawing.Point(197, 49);
            this.txtNombreyApellido.Name = "txtNombreyApellido";
            this.txtNombreyApellido.Size = new System.Drawing.Size(191, 29);
            this.txtNombreyApellido.TabIndex = 2;
            // 
            // grbListadodeDatos
            // 
            this.grbListadodeDatos.Controls.Add(this.lstPersonas);
            this.grbListadodeDatos.Controls.Add(this.btnListarconWhile);
            this.grbListadodeDatos.Controls.Add(this.btnListarconFor);
            this.grbListadodeDatos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbListadodeDatos.Location = new System.Drawing.Point(26, 261);
            this.grbListadodeDatos.Name = "grbListadodeDatos";
            this.grbListadodeDatos.Size = new System.Drawing.Size(411, 286);
            this.grbListadodeDatos.TabIndex = 1;
            this.grbListadodeDatos.TabStop = false;
            this.grbListadodeDatos.Text = "Listado de Datos";
            // 
            // btnListarconFor
            // 
            this.btnListarconFor.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListarconFor.Location = new System.Drawing.Point(28, 241);
            this.btnListarconFor.Name = "btnListarconFor";
            this.btnListarconFor.Size = new System.Drawing.Size(146, 39);
            this.btnListarconFor.TabIndex = 0;
            this.btnListarconFor.Text = "Listar con For";
            this.btnListarconFor.UseVisualStyleBackColor = true;
            this.btnListarconFor.Click += new System.EventHandler(this.btnListarconFor_Click);
            // 
            // btnListarconWhile
            // 
            this.btnListarconWhile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListarconWhile.Location = new System.Drawing.Point(235, 240);
            this.btnListarconWhile.Name = "btnListarconWhile";
            this.btnListarconWhile.Size = new System.Drawing.Size(153, 39);
            this.btnListarconWhile.TabIndex = 1;
            this.btnListarconWhile.Text = "Listar con While";
            this.btnListarconWhile.UseVisualStyleBackColor = true;
            this.btnListarconWhile.Click += new System.EventHandler(this.btnListarconWhile_Click);
            // 
            // lstPersonas
            // 
            this.lstPersonas.FormattingEnabled = true;
            this.lstPersonas.ItemHeight = 16;
            this.lstPersonas.Location = new System.Drawing.Point(33, 27);
            this.lstPersonas.Name = "lstPersonas";
            this.lstPersonas.Size = new System.Drawing.Size(354, 180);
            this.lstPersonas.TabIndex = 2;
            // 
            // frmVectores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(499, 559);
            this.Controls.Add(this.grbListadodeDatos);
            this.Controls.Add(this.grbCargaDatos);
            this.Name = "frmVectores";
            this.Text = "Vectores";
            this.grbCargaDatos.ResumeLayout(false);
            this.grbCargaDatos.PerformLayout();
            this.grbListadodeDatos.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbCargaDatos;
        private System.Windows.Forms.TextBox txtNombreyApellido;
        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.Label lblNombreyApellido;
        private System.Windows.Forms.GroupBox grbListadodeDatos;
        private System.Windows.Forms.ListBox lstPersonas;
        private System.Windows.Forms.Button btnListarconWhile;
        private System.Windows.Forms.Button btnListarconFor;
    }
}

