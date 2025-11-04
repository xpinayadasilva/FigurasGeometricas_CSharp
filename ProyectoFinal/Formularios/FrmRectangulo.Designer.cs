namespace ProyectoFinal.Formularios
{
    partial class FrmRectangulo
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
            btnAgregarPila = new Button();
            txtResultado = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnCalcularArea = new Button();
            txtAltura = new TextBox();
            txtBase = new TextBox();
            SuspendLayout();
            // 
            // btnAgregarPila
            // 
            btnAgregarPila.Location = new Point(86, 216);
            btnAgregarPila.Name = "btnAgregarPila";
            btnAgregarPila.Size = new Size(112, 35);
            btnAgregarPila.TabIndex = 19;
            btnAgregarPila.Text = "Agregar a pila";
            btnAgregarPila.UseVisualStyleBackColor = true;
            btnAgregarPila.Click += btnAgregarPila_Click;
            // 
            // txtResultado
            // 
            txtResultado.BorderStyle = BorderStyle.None;
            txtResultado.Location = new Point(13, 183);
            txtResultado.Name = "txtResultado";
            txtResultado.Size = new Size(239, 16);
            txtResultado.TabIndex = 18;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(99, 9);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 17;
            label3.Text = "Medidas";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(58, 86);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 16;
            label2.Text = "Altura:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(58, 48);
            label1.Name = "label1";
            label1.Size = new Size(34, 15);
            label1.TabIndex = 15;
            label1.Text = "Base:";
            // 
            // btnCalcularArea
            // 
            btnCalcularArea.Location = new Point(86, 131);
            btnCalcularArea.Name = "btnCalcularArea";
            btnCalcularArea.Size = new Size(112, 35);
            btnCalcularArea.TabIndex = 14;
            btnCalcularArea.Text = "Calcular area";
            btnCalcularArea.UseVisualStyleBackColor = true;
            btnCalcularArea.Click += btnRectangulo_Click;
            // 
            // txtAltura
            // 
            txtAltura.Location = new Point(109, 83);
            txtAltura.Name = "txtAltura";
            txtAltura.Size = new Size(113, 23);
            txtAltura.TabIndex = 13;
            // 
            // txtBase
            // 
            txtBase.Location = new Point(109, 45);
            txtBase.Name = "txtBase";
            txtBase.Size = new Size(113, 23);
            txtBase.TabIndex = 12;
            // 
            // FrmRectangulo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(275, 283);
            Controls.Add(btnAgregarPila);
            Controls.Add(txtResultado);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCalcularArea);
            Controls.Add(txtAltura);
            Controls.Add(txtBase);
            Name = "FrmRectangulo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rectangulo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAgregarPila;
        private TextBox txtResultado;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnCalcularArea;
        private TextBox txtAltura;
        private TextBox txtBase;
    }
}