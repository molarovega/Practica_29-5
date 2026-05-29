namespace ej_1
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tbNombre = new System.Windows.Forms.TextBox();
            this.tbDNI = new System.Windows.Forms.TextBox();
            this.tbMonto = new System.Windows.Forms.TextBox();
            this.btnCargar = new System.Windows.Forms.Button();
            this.btnCalcularMontoTotal = new System.Windows.Forms.Button();
            this.btnVerMontoTotal = new System.Windows.Forms.Button();
            this.btnVerIngresos = new System.Windows.Forms.Button();
            this.btnVerExpedientes = new System.Windows.Forms.Button();
            this.lbMontoTotal = new System.Windows.Forms.Label();
            this.lbMontoMayor = new System.Windows.Forms.Label();
            this.lbIngresados = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.AutoSize = true;
            this.groupBox1.Controls.Add(this.btnCargar);
            this.groupBox1.Controls.Add(this.tbMonto);
            this.groupBox1.Controls.Add(this.tbDNI);
            this.groupBox1.Controls.Add(this.tbNombre);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(58, 33);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(382, 139);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Registrar datos";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombre";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 67);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "DNI";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 95);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Monto $";
            // 
            // tbNombre
            // 
            this.tbNombre.Location = new System.Drawing.Point(90, 34);
            this.tbNombre.Name = "tbNombre";
            this.tbNombre.Size = new System.Drawing.Size(100, 20);
            this.tbNombre.TabIndex = 3;
            // 
            // tbDNI
            // 
            this.tbDNI.Location = new System.Drawing.Point(90, 69);
            this.tbDNI.Name = "tbDNI";
            this.tbDNI.Size = new System.Drawing.Size(99, 20);
            this.tbDNI.TabIndex = 4;
            // 
            // tbMonto
            // 
            this.tbMonto.Location = new System.Drawing.Point(90, 100);
            this.tbMonto.Name = "tbMonto";
            this.tbMonto.Size = new System.Drawing.Size(98, 20);
            this.tbMonto.TabIndex = 5;
            // 
            // btnCargar
            // 
            this.btnCargar.Location = new System.Drawing.Point(255, 41);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(98, 38);
            this.btnCargar.TabIndex = 6;
            this.btnCargar.Text = "Cargar";
            this.btnCargar.UseVisualStyleBackColor = true;
            this.btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            // 
            // btnCalcularMontoTotal
            // 
            this.btnCalcularMontoTotal.Location = new System.Drawing.Point(57, 207);
            this.btnCalcularMontoTotal.Name = "btnCalcularMontoTotal";
            this.btnCalcularMontoTotal.Size = new System.Drawing.Size(112, 42);
            this.btnCalcularMontoTotal.TabIndex = 1;
            this.btnCalcularMontoTotal.Text = "Calcular monto total";
            this.btnCalcularMontoTotal.UseVisualStyleBackColor = true;
            // 
            // btnVerMontoTotal
            // 
            this.btnVerMontoTotal.Location = new System.Drawing.Point(59, 275);
            this.btnVerMontoTotal.Name = "btnVerMontoTotal";
            this.btnVerMontoTotal.Size = new System.Drawing.Size(109, 41);
            this.btnVerMontoTotal.TabIndex = 2;
            this.btnVerMontoTotal.Text = "Ver monto total";
            this.btnVerMontoTotal.UseVisualStyleBackColor = true;
            // 
            // btnVerIngresos
            // 
            this.btnVerIngresos.Location = new System.Drawing.Point(56, 342);
            this.btnVerIngresos.Name = "btnVerIngresos";
            this.btnVerIngresos.Size = new System.Drawing.Size(112, 38);
            this.btnVerIngresos.TabIndex = 3;
            this.btnVerIngresos.Text = "Ver ingresos";
            this.btnVerIngresos.UseVisualStyleBackColor = true;
            // 
            // btnVerExpedientes
            // 
            this.btnVerExpedientes.Location = new System.Drawing.Point(136, 393);
            this.btnVerExpedientes.Name = "btnVerExpedientes";
            this.btnVerExpedientes.Size = new System.Drawing.Size(216, 45);
            this.btnVerExpedientes.TabIndex = 4;
            this.btnVerExpedientes.Text = "Ver expedientes";
            this.btnVerExpedientes.UseVisualStyleBackColor = true;
            // 
            // lbMontoTotal
            // 
            this.lbMontoTotal.AutoSize = true;
            this.lbMontoTotal.Location = new System.Drawing.Point(196, 222);
            this.lbMontoTotal.Name = "lbMontoTotal";
            this.lbMontoTotal.Size = new System.Drawing.Size(10, 13);
            this.lbMontoTotal.TabIndex = 5;
            this.lbMontoTotal.Text = "-";
            // 
            // lbMontoMayor
            // 
            this.lbMontoMayor.AutoSize = true;
            this.lbMontoMayor.Location = new System.Drawing.Point(196, 290);
            this.lbMontoMayor.Name = "lbMontoMayor";
            this.lbMontoMayor.Size = new System.Drawing.Size(10, 13);
            this.lbMontoMayor.TabIndex = 6;
            this.lbMontoMayor.Text = "-";
            // 
            // lbIngresados
            // 
            this.lbIngresados.AutoSize = true;
            this.lbIngresados.Location = new System.Drawing.Point(196, 353);
            this.lbIngresados.Name = "lbIngresados";
            this.lbIngresados.Size = new System.Drawing.Size(10, 13);
            this.lbIngresados.TabIndex = 7;
            this.lbIngresados.Text = "-";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(471, 450);
            this.Controls.Add(this.lbIngresados);
            this.Controls.Add(this.lbMontoMayor);
            this.Controls.Add(this.lbMontoTotal);
            this.Controls.Add(this.btnVerExpedientes);
            this.Controls.Add(this.btnVerIngresos);
            this.Controls.Add(this.btnVerMontoTotal);
            this.Controls.Add(this.btnCalcularMontoTotal);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.TextBox tbMonto;
        private System.Windows.Forms.TextBox tbDNI;
        private System.Windows.Forms.TextBox tbNombre;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCalcularMontoTotal;
        private System.Windows.Forms.Button btnVerMontoTotal;
        private System.Windows.Forms.Button btnVerIngresos;
        private System.Windows.Forms.Button btnVerExpedientes;
        private System.Windows.Forms.Label lbMontoTotal;
        private System.Windows.Forms.Label lbMontoMayor;
        private System.Windows.Forms.Label lbIngresados;
    }
}

