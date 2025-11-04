namespace ProyectoFinal.Formularios
{
    partial class FrmTriangulo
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
            txtBase = new TextBox();
            txtAltura = new TextBox();
            btnRectangulo = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtResultado = new TextBox();
            btnAgregarPila = new Button();
            SuspendLayout();
            // 
            // txtBase
            // 
            txtBase.Location = new Point(113, 38);
            txtBase.Name = "txtBase";
            txtBase.Size = new Size(113, 23);
            txtBase.TabIndex = 0;
            // 
            // txtAltura
            // 
            txtAltura.Location = new Point(113, 76);
            txtAltura.Name = "txtAltura";
            txtAltura.Size = new Size(113, 23);
            txtAltura.TabIndex = 1;
            // 
            // btnRectangulo
            // 
            btnRectangulo.Location = new Point(90, 124);
            btnRectangulo.Name = "btnRectangulo";
            btnRectangulo.Size = new Size(112, 35);
            btnRectangulo.TabIndex = 6;
            btnRectangulo.Text = "Calcular area";
            btnRectangulo.UseVisualStyleBackColor = true;
            btnRectangulo.Click += btnTriangulo_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 41);
            label1.Name = "label1";
            label1.Size = new Size(34, 15);
            label1.TabIndex = 7;
            label1.Text = "Base:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 79);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 8;
            label2.Text = "Altura:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(78, 7);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 9;
            label3.Text = "Medidas";
            // 
            // txtResultado
            // 
            txtResultado.BorderStyle = BorderStyle.None;
            txtResultado.Location = new Point(17, 176);
            txtResultado.Name = "txtResultado";
            txtResultado.Size = new Size(239, 16);
            txtResultado.TabIndex = 10;
            // 
            // btnAgregarPila
            // 
            btnAgregarPila.Location = new Point(90, 209);
            btnAgregarPila.Name = "btnAgregarPila";
            btnAgregarPila.Size = new Size(112, 35);
            btnAgregarPila.TabIndex = 11;
            btnAgregarPila.Text = "Agregar a pila";
            btnAgregarPila.TextAlign = ContentAlignment.MiddleLeft;
            btnAgregarPila.UseVisualStyleBackColor = true;
            btnAgregarPila.Click += btnAgregarPila_Click_1;
            // 
            // FrmTriangulo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(268, 262);
            Controls.Add(btnAgregarPila);
            Controls.Add(txtResultado);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnRectangulo);
            Controls.Add(txtAltura);
            Controls.Add(txtBase);
            Name = "FrmTriangulo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Triangulo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBase;
        private TextBox txtAltura;
        private Button btnRectangulo;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtResultado;
        private Button btnAgregarPila;
    }
}