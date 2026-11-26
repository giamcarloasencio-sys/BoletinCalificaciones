namespace BoletinCalificaciones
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
        /// Crea y configura todos los controles del formulario.
        /// </summary>
        private void InitializeComponent()
        {
            grpEstudiante = new GroupBox();
            lblNombre = new Label();
            txtEstudiante = new TextBox();
            lblTanda = new Label();
            rdbMatutina = new RadioButton();
            rdbVespertina = new RadioButton();
            grpRegistro = new GroupBox();
            lblAsignatura = new Label();
            cmbAsignatura = new ComboBox();
            lblCalificaciones = new Label();
            lblP1 = new Label();
            lblP2 = new Label();
            lblP3 = new Label();
            lblP4 = new Label();
            txtP1 = new TextBox();
            txtP2 = new TextBox();
            txtP3 = new TextBox();
            txtP4 = new TextBox();
            chkAsistencia = new CheckBox();
            btnRegistrar = new Button();
            grpBoletin = new GroupBox();
            lstBoletin = new ListBox();
            grpResumen = new GroupBox();
            lblTextoPromedio = new Label();
            lblTextoAprobadas = new Label();
            lblTextoRecuperacion = new Label();
            lblTextoReprobadas = new Label();
            lblPromedioGeneral = new Label();
            lblAprobadas = new Label();
            lblRecuperacion = new Label();
            lblReprobadas = new Label();
            lblSituacion = new Label();
            btnResumen = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            grpEstudiante.SuspendLayout();
            grpRegistro.SuspendLayout();
            grpBoletin.SuspendLayout();
            grpResumen.SuspendLayout();
            SuspendLayout();
            // 
            // grpEstudiante
            // 
            grpEstudiante.Controls.Add(lblNombre);
            grpEstudiante.Controls.Add(txtEstudiante);
            grpEstudiante.Controls.Add(lblTanda);
            grpEstudiante.Controls.Add(rdbMatutina);
            grpEstudiante.Controls.Add(rdbVespertina);
            grpEstudiante.Location = new Point(15, 15);
            grpEstudiante.Name = "grpEstudiante";
            grpEstudiante.Size = new Size(380, 120);
            grpEstudiante.TabIndex = 0;
            grpEstudiante.TabStop = false;
            grpEstudiante.Text = "Datos del estudiante";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(15, 35);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(82, 25);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre:";
            // 
            // txtEstudiante
            // 
            txtEstudiante.Location = new Point(100, 32);
            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.Size = new Size(275, 31);
            txtEstudiante.TabIndex = 1;
            // 
            // lblTanda
            // 
            lblTanda.AutoSize = true;
            lblTanda.Location = new Point(15, 80);
            lblTanda.Name = "lblTanda";
            lblTanda.Size = new Size(62, 25);
            lblTanda.TabIndex = 2;
            lblTanda.Text = "Tanda:";
            // 
            // rdbMatutina
            // 
            rdbMatutina.AutoSize = true;
            rdbMatutina.Location = new Point(80, 78);
            rdbMatutina.Name = "rdbMatutina";
            rdbMatutina.Size = new Size(107, 29);
            rdbMatutina.TabIndex = 3;
            rdbMatutina.Text = "Matutina";
            rdbMatutina.UseVisualStyleBackColor = true;
            // 
            // rdbVespertina
            // 
            rdbVespertina.AutoSize = true;
            rdbVespertina.Location = new Point(190, 78);
            rdbVespertina.Name = "rdbVespertina";
            rdbVespertina.Size = new Size(119, 29);
            rdbVespertina.TabIndex = 4;
            rdbVespertina.Text = "Vespertina";
            rdbVespertina.UseVisualStyleBackColor = true;
            // 
            // grpRegistro
            // 
            grpRegistro.Controls.Add(lblAsignatura);
            grpRegistro.Controls.Add(cmbAsignatura);
            grpRegistro.Controls.Add(lblCalificaciones);
            grpRegistro.Controls.Add(lblP1);
            grpRegistro.Controls.Add(lblP2);
            grpRegistro.Controls.Add(lblP3);
            grpRegistro.Controls.Add(lblP4);
            grpRegistro.Controls.Add(txtP1);
            grpRegistro.Controls.Add(txtP2);
            grpRegistro.Controls.Add(txtP3);
            grpRegistro.Controls.Add(txtP4);
            grpRegistro.Controls.Add(chkAsistencia);
            grpRegistro.Controls.Add(btnRegistrar);
            grpRegistro.Location = new Point(15, 145);
            grpRegistro.Name = "grpRegistro";
            grpRegistro.Size = new Size(380, 278);
            grpRegistro.TabIndex = 1;
            grpRegistro.TabStop = false;
            grpRegistro.Text = "Registro de asignatura";
            // 
            // lblAsignatura
            // 
            lblAsignatura.AutoSize = true;
            lblAsignatura.Location = new Point(15, 35);
            lblAsignatura.Name = "lblAsignatura";
            lblAsignatura.Size = new Size(101, 25);
            lblAsignatura.TabIndex = 0;
            lblAsignatura.Text = "Asignatura:";
            // 
            // cmbAsignatura
            // 
            cmbAsignatura.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAsignatura.FormattingEnabled = true;
            cmbAsignatura.Location = new Point(114, 32);
            cmbAsignatura.Name = "cmbAsignatura";
            cmbAsignatura.Size = new Size(260, 33);
            cmbAsignatura.TabIndex = 1;
            // 
            // lblCalificaciones
            // 
            lblCalificaciones.AutoSize = true;
            lblCalificaciones.Location = new Point(15, 72);
            lblCalificaciones.Name = "lblCalificaciones";
            lblCalificaciones.Size = new Size(296, 25);
            lblCalificaciones.TabIndex = 2;
            lblCalificaciones.Text = "Calificaciones por período (0 a 100):";
            // 
            // lblP1
            // 
            lblP1.AutoSize = true;
            lblP1.Location = new Point(40, 100);
            lblP1.Name = "lblP1";
            lblP1.Size = new Size(32, 25);
            lblP1.TabIndex = 3;
            lblP1.Text = "P1";
            // 
            // lblP2
            // 
            lblP2.AutoSize = true;
            lblP2.Location = new Point(125, 100);
            lblP2.Name = "lblP2";
            lblP2.Size = new Size(32, 25);
            lblP2.TabIndex = 4;
            lblP2.Text = "P2";
            // 
            // lblP3
            // 
            lblP3.AutoSize = true;
            lblP3.Location = new Point(210, 100);
            lblP3.Name = "lblP3";
            lblP3.Size = new Size(32, 25);
            lblP3.TabIndex = 5;
            lblP3.Text = "P3";
            // 
            // lblP4
            // 
            lblP4.AutoSize = true;
            lblP4.Location = new Point(295, 100);
            lblP4.Name = "lblP4";
            lblP4.Size = new Size(32, 25);
            lblP4.TabIndex = 6;
            lblP4.Text = "P4";
            // 
            // txtP1
            // 
            txtP1.Location = new Point(15, 126);
            txtP1.Name = "txtP1";
            txtP1.Size = new Size(70, 31);
            txtP1.TabIndex = 7;
            txtP1.TextAlign = HorizontalAlignment.Center;
            // 
            // txtP2
            // 
            txtP2.Location = new Point(100, 126);
            txtP2.Name = "txtP2";
            txtP2.Size = new Size(70, 31);
            txtP2.TabIndex = 8;
            txtP2.TextAlign = HorizontalAlignment.Center;
            // 
            // txtP3
            // 
            txtP3.Location = new Point(185, 126);
            txtP3.Name = "txtP3";
            txtP3.Size = new Size(70, 31);
            txtP3.TabIndex = 9;
            txtP3.TextAlign = HorizontalAlignment.Center;
            // 
            // txtP4
            // 
            txtP4.Location = new Point(270, 126);
            txtP4.Name = "txtP4";
            txtP4.Size = new Size(70, 31);
            txtP4.TabIndex = 10;
            txtP4.TextAlign = HorizontalAlignment.Center;
            // 
            // chkAsistencia
            // 
            chkAsistencia.AutoSize = true;
            chkAsistencia.Checked = true;
            chkAsistencia.CheckState = CheckState.Checked;
            chkAsistencia.Location = new Point(15, 166);
            chkAsistencia.Name = "chkAsistencia";
            chkAsistencia.Size = new Size(316, 29);
            chkAsistencia.TabIndex = 11;
            chkAsistencia.Text = "Cumple la asistencia mínima (80 %)";
            chkAsistencia.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(15, 201);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(340, 40);
            btnRegistrar.TabIndex = 12;
            btnRegistrar.Text = "Registrar asignatura";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // grpBoletin
            // 
            grpBoletin.Controls.Add(lstBoletin);
            grpBoletin.Location = new Point(428, 15);
            grpBoletin.Name = "grpBoletin";
            grpBoletin.Size = new Size(365, 200);
            grpBoletin.TabIndex = 2;
            grpBoletin.TabStop = false;
            grpBoletin.Text = "Boletín del estudiante";
            // 
            // lstBoletin
            // 
            lstBoletin.FormattingEnabled = true;
            lstBoletin.Location = new Point(15, 28);
            lstBoletin.Name = "lstBoletin";
            lstBoletin.Size = new Size(335, 154);
            lstBoletin.TabIndex = 0;
            // 
            // grpResumen
            // 
            grpResumen.Controls.Add(lblTextoPromedio);
            grpResumen.Controls.Add(lblTextoAprobadas);
            grpResumen.Controls.Add(lblTextoRecuperacion);
            grpResumen.Controls.Add(lblTextoReprobadas);
            grpResumen.Controls.Add(lblPromedioGeneral);
            grpResumen.Controls.Add(lblAprobadas);
            grpResumen.Controls.Add(lblRecuperacion);
            grpResumen.Controls.Add(lblReprobadas);
            grpResumen.Controls.Add(lblSituacion);
            grpResumen.Location = new Point(428, 225);
            grpResumen.Name = "grpResumen";
            grpResumen.Size = new Size(365, 183);
            grpResumen.TabIndex = 3;
            grpResumen.TabStop = false;
            grpResumen.Text = "Resumen";
            // 
            // lblTextoPromedio
            // 
            lblTextoPromedio.AutoSize = true;
            lblTextoPromedio.Location = new Point(15, 30);
            lblTextoPromedio.Name = "lblTextoPromedio";
            lblTextoPromedio.Size = new Size(157, 25);
            lblTextoPromedio.TabIndex = 0;
            lblTextoPromedio.Text = "Promedio general:";
            // 
            // lblTextoAprobadas
            // 
            lblTextoAprobadas.AutoSize = true;
            lblTextoAprobadas.Location = new Point(15, 58);
            lblTextoAprobadas.Name = "lblTextoAprobadas";
            lblTextoAprobadas.Size = new Size(104, 25);
            lblTextoAprobadas.TabIndex = 1;
            lblTextoAprobadas.Text = "Aprobadas:";
            // 
            // lblTextoRecuperacion
            // 
            lblTextoRecuperacion.AutoSize = true;
            lblTextoRecuperacion.Location = new Point(15, 86);
            lblTextoRecuperacion.Name = "lblTextoRecuperacion";
            lblTextoRecuperacion.Size = new Size(141, 25);
            lblTextoRecuperacion.TabIndex = 2;
            lblTextoRecuperacion.Text = "En recuperación:";
            // 
            // lblTextoReprobadas
            // 
            lblTextoReprobadas.AutoSize = true;
            lblTextoReprobadas.Location = new Point(15, 114);
            lblTextoReprobadas.Name = "lblTextoReprobadas";
            lblTextoReprobadas.Size = new Size(111, 25);
            lblTextoReprobadas.TabIndex = 3;
            lblTextoReprobadas.Text = "Reprobadas:";
            // 
            // lblPromedioGeneral
            // 
            lblPromedioGeneral.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPromedioGeneral.Location = new Point(250, 30);
            lblPromedioGeneral.Name = "lblPromedioGeneral";
            lblPromedioGeneral.Size = new Size(100, 28);
            lblPromedioGeneral.TabIndex = 4;
            lblPromedioGeneral.Text = "0.00";
            lblPromedioGeneral.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblAprobadas
            // 
            lblAprobadas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAprobadas.Location = new Point(250, 58);
            lblAprobadas.Name = "lblAprobadas";
            lblAprobadas.Size = new Size(100, 28);
            lblAprobadas.TabIndex = 5;
            lblAprobadas.Text = "0";
            lblAprobadas.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblRecuperacion
            // 
            lblRecuperacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRecuperacion.Location = new Point(250, 86);
            lblRecuperacion.Name = "lblRecuperacion";
            lblRecuperacion.Size = new Size(100, 23);
            lblRecuperacion.TabIndex = 6;
            lblRecuperacion.Text = "0";
            lblRecuperacion.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblReprobadas
            // 
            lblReprobadas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblReprobadas.Location = new Point(250, 114);
            lblReprobadas.Name = "lblReprobadas";
            lblReprobadas.Size = new Size(100, 25);
            lblReprobadas.TabIndex = 7;
            lblReprobadas.Text = "0";
            lblReprobadas.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSituacion
            // 
            lblSituacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSituacion.Location = new Point(15, 139);
            lblSituacion.Name = "lblSituacion";
            lblSituacion.Size = new Size(335, 20);
            lblSituacion.TabIndex = 8;
            lblSituacion.Text = "Situación: ";
            // 
            // btnResumen
            // 
            btnResumen.Location = new Point(14, 429);
            btnResumen.Name = "btnResumen";
            btnResumen.Size = new Size(240, 40);
            btnResumen.TabIndex = 4;
            btnResumen.Text = "Mostrar resumen";
            btnResumen.UseVisualStyleBackColor = true;
            btnResumen.Click += btnResumen_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(269, 429);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(240, 40);
            btnLimpiar.TabIndex = 5;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(524, 429);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(240, 40);
            btnSalir.TabIndex = 6;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(833, 524);
            Controls.Add(grpEstudiante);
            Controls.Add(grpRegistro);
            Controls.Add(grpBoletin);
            Controls.Add(grpResumen);
            Controls.Add(btnResumen);
            Controls.Add(btnLimpiar);
            Controls.Add(btnSalir);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Boletín de Calificaciones";
            Load += Form1_Load;
            grpEstudiante.ResumeLayout(false);
            grpEstudiante.PerformLayout();
            grpRegistro.ResumeLayout(false);
            grpRegistro.PerformLayout();
            grpBoletin.ResumeLayout(false);
            grpResumen.ResumeLayout(false);
            grpResumen.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpEstudiante;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtEstudiante;
        private System.Windows.Forms.Label lblTanda;
        private System.Windows.Forms.RadioButton rdbMatutina;
        private System.Windows.Forms.RadioButton rdbVespertina;
        private System.Windows.Forms.GroupBox grpRegistro;
        private System.Windows.Forms.Label lblAsignatura;
        private System.Windows.Forms.ComboBox cmbAsignatura;
        private System.Windows.Forms.Label lblCalificaciones;
        private System.Windows.Forms.Label lblP1;
        private System.Windows.Forms.Label lblP2;
        private System.Windows.Forms.Label lblP3;
        private System.Windows.Forms.Label lblP4;
        private System.Windows.Forms.TextBox txtP1;
        private System.Windows.Forms.TextBox txtP2;
        private System.Windows.Forms.TextBox txtP3;
        private System.Windows.Forms.TextBox txtP4;
        private System.Windows.Forms.CheckBox chkAsistencia;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.GroupBox grpBoletin;
        private System.Windows.Forms.ListBox lstBoletin;
        private System.Windows.Forms.GroupBox grpResumen;
        private System.Windows.Forms.Label lblTextoPromedio;
        private System.Windows.Forms.Label lblTextoAprobadas;
        private System.Windows.Forms.Label lblTextoRecuperacion;
        private System.Windows.Forms.Label lblTextoReprobadas;
        private System.Windows.Forms.Label lblPromedioGeneral;
        private System.Windows.Forms.Label lblAprobadas;
        private System.Windows.Forms.Label lblRecuperacion;
        private System.Windows.Forms.Label lblReprobadas;
        private System.Windows.Forms.Label lblSituacion;
        private System.Windows.Forms.Button btnResumen;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;
    }
}