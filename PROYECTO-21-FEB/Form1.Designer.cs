namespace PROYECTO_21_FEB
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnpolicia = new System.Windows.Forms.RadioButton();
            this.btnbomberos = new System.Windows.Forms.RadioButton();
            this.btnambulancia = new System.Windows.Forms.RadioButton();
            this.btnHistorial = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtincidente = new System.Windows.Forms.TextBox();
            this.txtdescripcion = new System.Windows.Forms.TextBox();
            this.txtUBI = new System.Windows.Forms.TextBox();
            this.txtNvG = new System.Windows.Forms.TextBox();
            this.btnalarma = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(40, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(177, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "David Abimael Alonso Uribe";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(40, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(142, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tijuana Baja California";
            // 
            // btnpolicia
            // 
            this.btnpolicia.AutoSize = true;
            this.btnpolicia.Location = new System.Drawing.Point(43, 109);
            this.btnpolicia.Name = "btnpolicia";
            this.btnpolicia.Size = new System.Drawing.Size(69, 20);
            this.btnpolicia.TabIndex = 2;
            this.btnpolicia.TabStop = true;
            this.btnpolicia.Text = "Policia";
            this.btnpolicia.UseVisualStyleBackColor = true;
            // 
            // btnbomberos
            // 
            this.btnbomberos.AutoSize = true;
            this.btnbomberos.Location = new System.Drawing.Point(126, 109);
            this.btnbomberos.Name = "btnbomberos";
            this.btnbomberos.Size = new System.Drawing.Size(91, 20);
            this.btnbomberos.TabIndex = 3;
            this.btnbomberos.TabStop = true;
            this.btnbomberos.Text = "Bomberos";
            this.btnbomberos.UseVisualStyleBackColor = true;
            // 
            // btnambulancia
            // 
            this.btnambulancia.AutoSize = true;
            this.btnambulancia.Location = new System.Drawing.Point(233, 109);
            this.btnambulancia.Name = "btnambulancia";
            this.btnambulancia.Size = new System.Drawing.Size(99, 20);
            this.btnambulancia.TabIndex = 4;
            this.btnambulancia.TabStop = true;
            this.btnambulancia.Text = "Ambulancia";
            this.btnambulancia.UseVisualStyleBackColor = true;
            // 
            // btnHistorial
            // 
            this.btnHistorial.Location = new System.Drawing.Point(359, 21);
            this.btnHistorial.Name = "btnHistorial";
            this.btnHistorial.Size = new System.Drawing.Size(146, 57);
            this.btnHistorial.TabIndex = 5;
            this.btnHistorial.Text = "Historial de Incidentes";
            this.btnHistorial.UseVisualStyleBackColor = true;
            this.btnHistorial.Click += new System.EventHandler(this.btnHistorial_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 166);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Incidente:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 204);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(164, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Descripcion del Incidente: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 242);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(124, 16);
            this.label5.TabIndex = 8;
            this.label5.Text = "Nivel de Gravedad:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 281);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(153, 16);
            this.label6.TabIndex = 9;
            this.label6.Text = "Ubicacion del Incidente: ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(54, 324);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(98, 16);
            this.label7.TabIndex = 10;
            this.label7.Text = "ID del Usuario: ";
            // 
            // txtincidente
            // 
            this.txtincidente.Location = new System.Drawing.Point(82, 166);
            this.txtincidente.Name = "txtincidente";
            this.txtincidente.Size = new System.Drawing.Size(267, 22);
            this.txtincidente.TabIndex = 11;
            // 
            // txtdescripcion
            // 
            this.txtdescripcion.Location = new System.Drawing.Point(182, 201);
            this.txtdescripcion.Name = "txtdescripcion";
            this.txtdescripcion.Size = new System.Drawing.Size(236, 22);
            this.txtdescripcion.TabIndex = 12;
            // 
            // txtUBI
            // 
            this.txtUBI.Location = new System.Drawing.Point(171, 278);
            this.txtUBI.Name = "txtUBI";
            this.txtUBI.Size = new System.Drawing.Size(247, 22);
            this.txtUBI.TabIndex = 13;
            // 
            // txtNvG
            // 
            this.txtNvG.Location = new System.Drawing.Point(142, 236);
            this.txtNvG.Name = "txtNvG";
            this.txtNvG.Size = new System.Drawing.Size(257, 22);
            this.txtNvG.TabIndex = 14;
            // 
            // btnalarma
            // 
            this.btnalarma.Location = new System.Drawing.Point(148, 378);
            this.btnalarma.Name = "btnalarma";
            this.btnalarma.Size = new System.Drawing.Size(142, 33);
            this.btnalarma.TabIndex = 15;
            this.btnalarma.Text = "Enviar alarma";
            this.btnalarma.UseVisualStyleBackColor = true;
            this.btnalarma.Click += new System.EventHandler(this.btnalarma_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(168, 324);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(100, 16);
            this.label8.TabIndex = 16;
            this.label8.Text = "DAAU0311TBC";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 450);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnalarma);
            this.Controls.Add(this.txtNvG);
            this.Controls.Add(this.txtUBI);
            this.Controls.Add(this.txtdescripcion);
            this.Controls.Add(this.txtincidente);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnHistorial);
            this.Controls.Add(this.btnambulancia);
            this.Controls.Add(this.btnbomberos);
            this.Controls.Add(this.btnpolicia);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton btnpolicia;
        private System.Windows.Forms.RadioButton btnbomberos;
        private System.Windows.Forms.RadioButton btnambulancia;
        private System.Windows.Forms.Button btnHistorial;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtincidente;
        private System.Windows.Forms.TextBox txtdescripcion;
        private System.Windows.Forms.TextBox txtUBI;
        private System.Windows.Forms.TextBox txtNvG;
        private System.Windows.Forms.Button btnalarma;
        private System.Windows.Forms.Label label8;
    }
}

