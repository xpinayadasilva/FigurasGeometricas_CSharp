namespace ProyectoFinal.Formularios
{
    partial class FrmElipse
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
            txtRadioMenor = new TextBox();
            txtRadioMayor = new TextBox();
            SuspendLayout();
            // 
            // btnAgregarPila
            // 
            btnAgregarPila.Location = new Point(82, 217);
            btnAgregarPila.Name = "btnAgregarPila";
            btnAgregarPila.Size = new Size(112, 35);
            btnAgregarPila.TabIndex = 27;
            btnAgregarPila.Text = "Agregar a pila";
            btnAgregarPila.UseVisualStyleBackColor = true;
            btnAgregarPila.Click += btnAgregarPila_Click_1;
            // 
            // txtResultado
            // 
            txtResultado.BorderStyle = BorderStyle.None;
            txtResultado.Location = new Point(9, 184);
            txtResultado.Name = "txtResultado";
            txtResultado.Size = new Size(239, 16);
            txtResultado.TabIndex = 26;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(95, 10);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 25;
            label3.Text = "Medidas";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 87);
            label2.Name = "label2";
            label2.Size = new Size(78, 15);
            label2.TabIndex = 24;
            label2.Text = "Radio menor:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 49);
            label1.Name = "label1";
            label1.Size = new Size(77, 15);
            label1.TabIndex = 23;
            label1.Text = "Radio mayor:";
            // 
            // btnCalcularArea
            // 
            btnCalcularArea.Location = new Point(82, 132);
            btnCalcularArea.Name = "btnCalcularArea";
            btnCalcularArea.Size = new Size(112, 35);
            btnCalcularArea.TabIndex = 22;
            btnCalcularArea.Text = "Calcular area";
            btnCalcularArea.UseVisualStyleBackColor = true;
            btnCalcularArea.Click += btnElipse_Click;
            // 
            // txtRadioMenor
            // 
            txtRadioMenor.Location = new Point(105, 84);
            txtRadioMenor.Name = "txtRadioMenor";
            txtRadioMenor.Size = new Size(113, 23);
            txtRadioMenor.TabIndex = 21;
            // 
            // txtRadioMayor
            // 
            txtRadioMayor.Location = new Point(105, 46);
            txtRadioMayor.Name = "txtRadioMayor";
            txtRadioMayor.Size = new Size(113, 23);
            txtRadioMayor.TabIndex = 20;
            // 
            // FrmElipse
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(263, 270);
            Controls.Add(btnAgregarPila);
            Controls.Add(txtResultado);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCalcularArea);
            Controls.Add(txtRadioMenor);
            Controls.Add(txtRadioMayor);
            Name = "FrmElipse";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Elipse";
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
        private TextBox txtRadioMenor;
        private TextBox txtRadioMayor;
    }
}