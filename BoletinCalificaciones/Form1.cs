using System;
using System.Windows.Forms;

namespace BoletinCalificaciones
{
    public partial class Form1 : Form
    {
        // ------------------------------------------------------------
        // CONSTANTES (para no repetir valores fijos en el código)
        // ------------------------------------------------------------
        private const double NOTA_APROBADA = 70;      // Desde 70 la asignatura está aprobada
        private const double NOTA_RECUPERACION = 60;  // De 60 a 69.99 queda en recuperación
        private const int CANTIDAD_PERIODOS = 4;      // Cantidad de períodos (P1 a P4)
        private const double NOTA_MINIMA = 0;         // Calificación más baja permitida
        private const double NOTA_MAXIMA = 100;       // Calificación más alta permitida

        // ------------------------------------------------------------
        // VARIABLES A NIVEL DE FORMULARIO (contadores y acumuladores)
        // ------------------------------------------------------------
        private int cantidadAprobadas = 0;      // Cuántas asignaturas aprobó
        private int cantidadRecuperacion = 0;   // Cuántas están en recuperación
        private int cantidadReprobadas = 0;     // Cuántas reprobó
        private int totalAsignaturas = 0;       // Total de asignaturas registradas
        private double sumaPromedios = 0;       // Suma de los promedios (para el promedio general)

        public Form1()
        {
            InitializeComponent();
        }

        // ------------------------------------------------------------
        // EVENTO LOAD: se ejecuta una vez cuando se abre el formulario.
        // Aquí se cargan las asignaturas en el ComboBox.
        // ------------------------------------------------------------
        private void Form1_Load(object sender, EventArgs e)
        {
            // El primer elemento sirve de texto guía (no es una asignatura real)
            cmbAsignatura.Items.Add("Seleccione una asignatura");
            cmbAsignatura.Items.Add("Matemática");
            cmbAsignatura.Items.Add("Lengua Española");
            cmbAsignatura.Items.Add("Ciencias Naturales");
            cmbAsignatura.Items.Add("Inglés");
            cmbAsignatura.Items.Add("Informática");

            // Dejar el formulario en su estado inicial
            LimpiarFormulario();
        }

        // ------------------------------------------------------------
        // EVENTO CLICK de btnRegistrar: valida los datos, calcula el
        // promedio y la situación, y agrega la línea al ListBox.
        // ------------------------------------------------------------
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // ----- VALIDACIONES -----

            // 1) El nombre no puede estar vacío
            if (string.IsNullOrWhiteSpace(txtEstudiante.Text))
            {
                MessageBox.Show("Debe escribir el nombre del estudiante.",
                                "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEstudiante.Focus();
                return;
            }

            // 2) Debe seleccionar una tanda
            if (!rdbMatutina.Checked && !rdbVespertina.Checked)
            {
                MessageBox.Show("Debe seleccionar la tanda del estudiante.",
                                "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3) Debe seleccionar una asignatura (el índice 0 es el texto guía)
            if (cmbAsignatura.SelectedIndex <= 0)
            {
                MessageBox.Show("Debe seleccionar una asignatura.",
                                "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbAsignatura.Focus();
                return;
            }

            // 4) Las 4 calificaciones deben ser números entre 0 y 100
            double p1, p2, p3, p4;

            if (!double.TryParse(txtP1.Text, out p1) || p1 < NOTA_MINIMA || p1 > NOTA_MAXIMA)
            {
                MessageBox.Show("La calificación P1 debe ser un número entre " + NOTA_MINIMA + " y " + NOTA_MAXIMA + ".",
                                "Calificación inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtP1.Focus();
                return;
            }

            if (!double.TryParse(txtP2.Text, out p2) || p2 < NOTA_MINIMA || p2 > NOTA_MAXIMA)
            {
                MessageBox.Show("La calificación P2 debe ser un número entre " + NOTA_MINIMA + " y " + NOTA_MAXIMA + ".",
                                "Calificación inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtP2.Focus();
                return;
            }

            if (!double.TryParse(txtP3.Text, out p3) || p3 < NOTA_MINIMA || p3 > NOTA_MAXIMA)
            {
                MessageBox.Show("La calificación P3 debe ser un número entre " + NOTA_MINIMA + " y " + NOTA_MAXIMA + ".",
                                "Calificación inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtP3.Focus();
                return;
            }

            if (!double.TryParse(txtP4.Text, out p4) || p4 < NOTA_MINIMA || p4 > NOTA_MAXIMA)
            {
                MessageBox.Show("La calificación P4 debe ser un número entre " + NOTA_MINIMA + " y " + NOTA_MAXIMA + ".",
                                "Calificación inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtP4.Focus();
                return;
            }

            // ----- CÁLCULO DEL PROMEDIO -----
            // Promedio = suma de las 4 calificaciones / 4
            double promedio = (p1 + p2 + p3 + p4) / CANTIDAD_PERIODOS;

            // ----- SITUACIÓN DE LA ASIGNATURA -----
            string situacion;

            if (!chkAsistencia.Checked)
            {
                // Sin asistencia mínima: reprobada sin importar el promedio
                situacion = "Reprobada por asistencia";
                cantidadReprobadas++;
            }
            else if (promedio >= NOTA_APROBADA)
            {
                situacion = "Aprobada";
                cantidadAprobadas++;
            }
            else if (promedio >= NOTA_RECUPERACION)
            {
                situacion = "En recuperación";
                cantidadRecuperacion++;
            }
            else
            {
                situacion = "Reprobada";
                cantidadReprobadas++;
            }

            // ----- ACTUALIZAR ACUMULADORES -----
            totalAsignaturas++;
            sumaPromedios = sumaPromedios + promedio;

            // ----- AGREGAR LA LÍNEA AL LISTBOX -----
            // Ejemplo: Matemática · 85.50 · Aprobada
            lstBoletin.Items.Add(cmbAsignatura.Text + " · " + promedio.ToString("F2") + " · " + situacion);

            // ----- PREPARAR LA SIGUIENTE ASIGNATURA -----
            // (el nombre y la tanda del estudiante se mantienen)
            cmbAsignatura.SelectedIndex = 0;
            txtP1.Clear();
            txtP2.Clear();
            txtP3.Clear();
            txtP4.Clear();
            chkAsistencia.Checked = true;
            cmbAsignatura.Focus();
        }

        // ------------------------------------------------------------
        // EVENTO CLICK de btnResumen: muestra el promedio general,
        // las cantidades y la situación general del estudiante.
        // ------------------------------------------------------------
        private void btnResumen_Click(object sender, EventArgs e)
        {
            // No se puede mostrar el resumen si no hay asignaturas registradas
            if (totalAsignaturas == 0)
            {
                MessageBox.Show("Debe registrar al menos una asignatura antes de mostrar el resumen.",
                                "Sin asignaturas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Promedio general = promedio de los promedios registrados
            double promedioGeneral = sumaPromedios / totalAsignaturas;

            lblPromedioGeneral.Text = promedioGeneral.ToString("F2");
            lblAprobadas.Text = cantidadAprobadas.ToString();
            lblRecuperacion.Text = cantidadRecuperacion.ToString();
            lblReprobadas.Text = cantidadReprobadas.ToString();

            // Situación general
            if (cantidadReprobadas > 0)
            {
                // Al menos una reprobada
                lblSituacion.Text = "Situación: Tiene asignaturas reprobadas";
            }
            else if (cantidadRecuperacion > 0)
            {
                // Alguna en recuperación y ninguna reprobada
                lblSituacion.Text = "Situación: Tiene asignaturas en recuperación";
            }
            else
            {
                // Todas aprobadas
                lblSituacion.Text = "Situación: Aprobó todas las asignaturas";
            }
        }

        // ------------------------------------------------------------
        // EVENTO CLICK de btnLimpiar: deja el formulario como al iniciar.
        // ------------------------------------------------------------
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        // ------------------------------------------------------------
        // EVENTO CLICK de btnSalir: cierra la aplicación.
        // ------------------------------------------------------------
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ------------------------------------------------------------
        // MÉTODO AUXILIAR: pone todo en su estado inicial.
        // Se usa al abrir el formulario y al presionar Limpiar.
        // ------------------------------------------------------------
        private void LimpiarFormulario()
        {
            // Datos del estudiante
            txtEstudiante.Clear();
            rdbMatutina.Checked = false;
            rdbVespertina.Checked = false;

            // Registro de asignatura
            cmbAsignatura.SelectedIndex = 0;
            txtP1.Clear();
            txtP2.Clear();
            txtP3.Clear();
            txtP4.Clear();
            chkAsistencia.Checked = true;

            // Lista del boletín
            lstBoletin.Items.Clear();

            // Contadores y acumuladores en cero
            cantidadAprobadas = 0;
            cantidadRecuperacion = 0;
            cantidadReprobadas = 0;
            totalAsignaturas = 0;
            sumaPromedios = 0;

            // Resumen en su estado inicial
            lblPromedioGeneral.Text = "0.00";
            lblAprobadas.Text = "0";
            lblRecuperacion.Text = "0";
            lblReprobadas.Text = "0";
            lblSituacion.Text = "Situación: ";

            txtEstudiante.Focus();
        }
    }
}