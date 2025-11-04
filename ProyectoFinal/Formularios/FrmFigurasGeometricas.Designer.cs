namespace ProyectoFinal
{
    partial class FrmFigurasGeometricas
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
            panel1 = new Panel();
            label2 = new Label();
            btnTriangulo = new Button();
            btnRectangulo = new Button();
            btnElipse = new Button();
            panel2 = new Panel();
            btnVaciarPila = new Button();
            btnMostrarPila = new Button();
            label1 = new Label();
            ListaFiguras = new ListBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnTriangulo);
            panel1.Controls.Add(btnRectangulo);
            panel1.Controls.Add(btnElipse);
            panel1.Location = new Point(12, 21);
            panel1.Name = "panel1";
            panel1.Size = new Size(598, 99);
            panel1.TabIndex = 3;
            panel1.Tag = "Calcular area";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(208, 4);
            label2.Name = "label2";
            label2.Size = new Size(173, 15);
            label2.TabIndex = 6;
            label2.Text = "Calcular area y agregar a la pila:";
            // 
            // btnTriangulo
            // 
            btnTriangulo.Location = new Point(406, 40);
            btnTriangulo.Name = "btnTriangulo";
            btnTriangulo.Size = new Size(112, 35);
            btnTriangulo.TabIndex = 5;
            btnTriangulo.Text = "Triangulo";
            btnTriangulo.UseVisualStyleBackColor = true;
            btnTriangulo.Click += btnTriangulo_Click;
            // 
            // btnRectangulo
            // 
            btnRectangulo.Location = new Point(246, 40);
            btnRectangulo.Name = "btnRectangulo";
            btnRectangulo.Size = new Size(112, 35);
            btnRectangulo.TabIndex = 4;
            btnRectangulo.Text = "Rectangulo";
            btnRectangulo.UseVisualStyleBackColor = true;
            btnRectangulo.Click += btnRectangulo_Click;
            // 
            // btnElipse
            // 
            btnElipse.Location = new Point(91, 40);
            btnElipse.Name = "btnElipse";
            btnElipse.Size = new Size(112, 35);
            btnElipse.TabIndex = 3;
            btnElipse.Text = "Elipse";
            btnElipse.UseVisualStyleBackColor = true;
            btnElipse.Click += btnElipse_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnVaciarPila);
            panel2.Controls.Add(btnMostrarPila);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(ListaFiguras);
            panel2.Location = new Point(12, 126);
            panel2.Name = "panel2";
            panel2.Size = new Size(598, 295);
            panel2.TabIndex = 4;
            // 
            // btnVaciarPila
            // 
            btnVaciarPila.Location = new Point(153, 121);
            btnVaciarPila.Name = "btnVaciarPila";
            btnVaciarPila.Size = new Size(112, 35);
            btnVaciarPila.TabIndex = 5;
            btnVaciarPila.Text = "Vaciar pila";
            btnVaciarPila.UseVisualStyleBackColor = true;
            btnVaciarPila.Click += btnVaciarPila_Click;
            // 
            // btnMostrarPila
            // 
            btnMostrarPila.Location = new Point(153, 70);
            btnMostrarPila.Name = "btnMostrarPila";
            btnMostrarPila.Size = new Size(112, 35);
            btnMostrarPila.TabIndex = 4;
            btnMostrarPila.Text = "Mostrar pila";
            btnMostrarPila.UseVisualStyleBackColor = true;
            btnMostrarPila.Click += btnMostrarPila_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(311, 26);
            label1.Name = "label1";
            label1.Size = new Size(152, 15);
            label1.TabIndex = 1;
            label1.Text = "Pila de Figuras Geometricas";
            // 
            // ListaFiguras
            // 
            ListaFiguras.FormattingEnabled = true;
            ListaFiguras.ItemHeight = 15;
            ListaFiguras.Location = new Point(271, 44);
            ListaFiguras.Name = "ListaFiguras";
            ListaFiguras.Size = new Size(280, 229);
            ListaFiguras.TabIndex = 0;
            // 
            // FrmFigurasGeometricas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(627, 435);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FrmFigurasGeometricas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FIGURAS GEOMETRICAS";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label2;
        private Button btnTriangulo;
        private Button btnRectangulo;
        private Button btnElipse;
        private Panel panel2;
        private Button btnVaciarPila;
        private Button btnMostrarPila;
        private Label label1;
        private ListBox ListaFiguras;
    }
}