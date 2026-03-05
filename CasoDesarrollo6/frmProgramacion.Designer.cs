namespace CasoDesarrollo6
{
    partial class frmProgramacion
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            button1 = new Button();
            button2 = new Button();
            txtEstudiante = new TextBox();
            txtEva1 = new TextBox();
            txtEva2 = new TextBox();
            txtEva3 = new TextBox();
            txtActitudinal = new TextBox();
            lvEvaluaciones = new ListView();
            estudiante = new ColumnHeader();
            evaluacion1 = new ColumnHeader();
            evaluacion2 = new ColumnHeader();
            evaluacion3 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            lstR = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.CausesValidation = false;
            label1.Font = new Font("Leelawadee", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(199, 21);
            label1.Name = "label1";
            label1.Size = new Size(284, 14);
            label1.TabIndex = 0;
            label1.Text = "CONTROL DE EVALUACIONES - PROGRAMACION l";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Black;
            label2.CausesValidation = false;
            label2.Font = new Font("Leelawadee", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Red;
            label2.Location = new Point(26, 56);
            label2.Name = "label2";
            label2.Size = new Size(128, 14);
            label2.TabIndex = 1;
            label2.Text = "DATOS DEL ALUMNO ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Black;
            label3.CausesValidation = false;
            label3.Font = new Font("Leelawadee", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Red;
            label3.Location = new Point(26, 85);
            label3.Name = "label3";
            label3.Size = new Size(82, 14);
            label3.TabIndex = 2;
            label3.Text = "ESTUDIANTE ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Black;
            label4.CausesValidation = false;
            label4.Font = new Font("Leelawadee", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Red;
            label4.Location = new Point(312, 85);
            label4.Name = "label4";
            label4.Size = new Size(42, 14);
            label4.TabIndex = 3;
            label4.Text = "EVA 1 \r\n";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Black;
            label5.CausesValidation = false;
            label5.Font = new Font("Leelawadee", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Red;
            label5.Location = new Point(420, 85);
            label5.Name = "label5";
            label5.Size = new Size(42, 14);
            label5.TabIndex = 4;
            label5.Text = "EVA 2 ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Black;
            label6.CausesValidation = false;
            label6.Font = new Font("Leelawadee", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Red;
            label6.Location = new Point(538, 85);
            label6.Name = "label6";
            label6.Size = new Size(39, 14);
            label6.TabIndex = 5;
            label6.Text = "EVA 3";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Black;
            label7.CausesValidation = false;
            label7.Font = new Font("Leelawadee", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Red;
            label7.Location = new Point(629, 85);
            label7.Name = "label7";
            label7.Size = new Size(85, 14);
            label7.TabIndex = 6;
            label7.Text = "ACTITUDINAL";
            // 
            // button1
            // 
            button1.BackColor = Color.Black;
            button1.CausesValidation = false;
            button1.Font = new Font("Ink Free", 9F, FontStyle.Bold);
            button1.ForeColor = Color.FromArgb(255, 128, 0);
            button1.Location = new Point(788, 52);
            button1.Margin = new Padding(3, 2, 3, 2);
            button1.Name = "button1";
            button1.Size = new Size(102, 22);
            button1.TabIndex = 7;
            button1.Text = "NUEVO DATO";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.Black;
            button2.CausesValidation = false;
            button2.Font = new Font("Ink Free", 9F, FontStyle.Bold);
            button2.ForeColor = Color.FromArgb(255, 128, 0);
            button2.Location = new Point(788, 82);
            button2.Margin = new Padding(3, 2, 3, 2);
            button2.Name = "button2";
            button2.Size = new Size(102, 22);
            button2.TabIndex = 8;
            button2.Text = "REGISTRAR";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // txtEstudiante
            // 
            txtEstudiante.BackColor = Color.Lime;
            txtEstudiante.CausesValidation = false;
            txtEstudiante.Font = new Font("Ink Free", 9F, FontStyle.Bold);
            txtEstudiante.ForeColor = Color.Red;
            txtEstudiante.Location = new Point(26, 116);
            txtEstudiante.Margin = new Padding(3, 2, 3, 2);
            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.Size = new Size(223, 22);
            txtEstudiante.TabIndex = 9;
            // 
            // txtEva1
            // 
            txtEva1.BackColor = Color.Lime;
            txtEva1.CausesValidation = false;
            txtEva1.Font = new Font("Ink Free", 9F, FontStyle.Bold);
            txtEva1.ForeColor = Color.FromArgb(255, 128, 0);
            txtEva1.Location = new Point(304, 116);
            txtEva1.Margin = new Padding(3, 2, 3, 2);
            txtEva1.Name = "txtEva1";
            txtEva1.Size = new Size(53, 22);
            txtEva1.TabIndex = 10;
            // 
            // txtEva2
            // 
            txtEva2.BackColor = Color.Lime;
            txtEva2.CausesValidation = false;
            txtEva2.Font = new Font("Ink Free", 9F, FontStyle.Bold);
            txtEva2.ForeColor = Color.FromArgb(255, 128, 0);
            txtEva2.Location = new Point(412, 116);
            txtEva2.Margin = new Padding(3, 2, 3, 2);
            txtEva2.Name = "txtEva2";
            txtEva2.Size = new Size(53, 22);
            txtEva2.TabIndex = 11;
            // 
            // txtEva3
            // 
            txtEva3.BackColor = Color.Lime;
            txtEva3.CausesValidation = false;
            txtEva3.Font = new Font("Ink Free", 9F, FontStyle.Bold);
            txtEva3.ForeColor = Color.FromArgb(255, 128, 0);
            txtEva3.Location = new Point(538, 116);
            txtEva3.Margin = new Padding(3, 2, 3, 2);
            txtEva3.Name = "txtEva3";
            txtEva3.Size = new Size(53, 22);
            txtEva3.TabIndex = 12;
            // 
            // txtActitudinal
            // 
            txtActitudinal.BackColor = Color.Lime;
            txtActitudinal.CausesValidation = false;
            txtActitudinal.Font = new Font("Ink Free", 9F, FontStyle.Bold);
            txtActitudinal.ForeColor = Color.FromArgb(255, 128, 0);
            txtActitudinal.Location = new Point(648, 116);
            txtActitudinal.Margin = new Padding(3, 2, 3, 2);
            txtActitudinal.Name = "txtActitudinal";
            txtActitudinal.Size = new Size(53, 22);
            txtActitudinal.TabIndex = 13;
            // 
            // lvEvaluaciones
            // 
            lvEvaluaciones.BackColor = Color.Navy;
            lvEvaluaciones.CausesValidation = false;
            lvEvaluaciones.Columns.AddRange(new ColumnHeader[] { estudiante, evaluacion1, evaluacion2, evaluacion3, columnHeader5, columnHeader6, columnHeader7 });
            lvEvaluaciones.Font = new Font("Ink Free", 9F, FontStyle.Bold);
            lvEvaluaciones.ForeColor = Color.FromArgb(255, 128, 0);
            lvEvaluaciones.Location = new Point(26, 153);
            lvEvaluaciones.Margin = new Padding(3, 2, 3, 2);
            lvEvaluaciones.Name = "lvEvaluaciones";
            lvEvaluaciones.Size = new Size(863, 92);
            lvEvaluaciones.TabIndex = 14;
            lvEvaluaciones.UseCompatibleStateImageBehavior = false;
            lvEvaluaciones.View = View.Details;
            // 
            // estudiante
            // 
            estudiante.Text = "Estudiante ";
            estudiante.Width = 200;
            // 
            // evaluacion1
            // 
            evaluacion1.Text = "EVA 1";
            evaluacion1.TextAlign = HorizontalAlignment.Center;
            evaluacion1.Width = 100;
            // 
            // evaluacion2
            // 
            evaluacion2.Text = "EVA 2";
            evaluacion2.TextAlign = HorizontalAlignment.Center;
            evaluacion2.Width = 100;
            // 
            // evaluacion3
            // 
            evaluacion3.Text = "EVA 3";
            evaluacion3.TextAlign = HorizontalAlignment.Center;
            evaluacion3.Width = 100;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "ACTITUDINAL";
            columnHeader5.TextAlign = HorizontalAlignment.Center;
            columnHeader5.Width = 150;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "PROMEDIO";
            columnHeader6.TextAlign = HorizontalAlignment.Center;
            columnHeader6.Width = 150;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "CONDICION";
            columnHeader7.TextAlign = HorizontalAlignment.Center;
            columnHeader7.Width = 200;
            // 
            // lstR
            // 
            lstR.BackColor = Color.Navy;
            lstR.CausesValidation = false;
            lstR.Font = new Font("Ink Free", 9F, FontStyle.Bold);
            lstR.ForeColor = Color.Navy;
            lstR.FormattingEnabled = true;
            lstR.Location = new Point(35, 275);
            lstR.Margin = new Padding(3, 2, 3, 2);
            lstR.Name = "lstR";
            lstR.Size = new Size(837, 124);
            lstR.TabIndex = 15;
            // 
            // frmProgramacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(919, 446);
            Controls.Add(lstR);
            Controls.Add(lvEvaluaciones);
            Controls.Add(txtActitudinal);
            Controls.Add(txtEva3);
            Controls.Add(txtEva2);
            Controls.Add(txtEva1);
            Controls.Add(txtEstudiante);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "frmProgramacion";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button button1;
        private Button button2;
        private TextBox txtEstudiante;
        private TextBox txtEva1;
        private TextBox txtEva2;
        private TextBox txtEva3;
        private TextBox txtActitudinal;
        private ListView lvEvaluaciones;
        private ColumnHeader estudiante;
        private ColumnHeader evaluacion1;
        private ColumnHeader evaluacion2;
        private ColumnHeader evaluacion3;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
        private ListBox lstR;
    }
}
