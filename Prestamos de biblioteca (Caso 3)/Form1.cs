using System;
using System.Linq;
using System.Windows.Forms;

namespace Prestamos_de_biblioteca__Caso_3_
{
    public partial class Form1 : Form
    {
        private const decimal MORA_POR_DIA = 25m;
        private bool prestamoActivo = false;
        private DateTime fechaPrestamo;
        private DateTime fechaLimite;
        private decimal moraAcumulada = 0m;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnPrestar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool valido = true;

            string estudiante = txtEstudiante.Text.Trim();
            if (string.IsNullOrWhiteSpace(estudiante) ||
                !estudiante.All(c => char.IsLetter(c) || c == ' '))
            {
                errorProvider1.SetError(txtEstudiante, "Ingrese solo letras y espacios.");
                valido = false;
            }

            string codigo = txtCodigo.Text.Trim();
            if (codigo.Length != 4 || !codigo.All(c => c >= '0' && c <= '9'))
            {
                errorProvider1.SetError(txtCodigo, "El código debe tener exactamente 4 dígitos.");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                errorProvider1.SetError(txtTitulo, "El título no puede estar vacío.");
                valido = false;
            }

            if (!int.TryParse(txtDias.Text.Trim(), out int dias) || dias < 1 || dias > 15)
            {
                errorProvider1.SetError(txtDias, "Ingrese un entero entre 1 y 15.");
                valido = false;
            }

            if (!valido)
            {
                MessageBox.Show("Hay campos inválidos. Revise los errores marcados.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            fechaPrestamo = dtpFecha.Value.Date;
            fechaLimite = fechaPrestamo.AddDays(dias);
            prestamoActivo = true;

            lblFechaLimite.Text = $"Fecha límite: {fechaLimite:dd/MM/yyyy}";
            lblResultado.Text = "Retraso: 0 días  Mora: RD$ 0.00";
            BloquearCampos(true);
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
            if (!prestamoActivo)
            {
                MessageBox.Show("No hay un préstamo registrado.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            errorProvider1.SetError(dtpDevolucion, "");
            if (dtpDevolucion.Value.Date < fechaPrestamo.Date)
            {
                errorProvider1.SetError(dtpDevolucion, "La devolución no puede ser anterior al préstamo.");
                MessageBox.Show("Hay campos inválidos. Revise la fecha de devolución.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult confirm = MessageBox.Show("¿Confirmar la devolución del libro?",
                "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            int diasRetraso = Math.Max(0, (dtpDevolucion.Value.Date - fechaLimite.Date).Days);
            decimal mora = diasRetraso * MORA_POR_DIA;
            moraAcumulada += mora;

            lblResultado.Text = $"Retraso: {diasRetraso} días  Mora: RD$ {mora:N2}";
            lblMoraAcumulada.Text = $"Mora acumulada: RD$ {moraAcumulada:N2}";

            if (diasRetraso > 0)
            {
                MessageBox.Show($"El libro se entrega con {diasRetraso} día(s) de retraso.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            MessageBox.Show(
                $"Días de retraso: {diasRetraso}\nMora a pagar: RD$ {mora:N2}\nMora acumulada: RD$ {moraAcumulada:N2}",
                "Información de devolución", MessageBoxButtons.OK, MessageBoxIcon.Information);

            prestamoActivo = false;
            BloquearCampos(false);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult resp = MessageBox.Show("¿Desea salir de la aplicación?",
                "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resp == DialogResult.Yes)
            {
                Close();
            }
        }

        private void BloquearCampos(bool bloquear)
        {
            txtEstudiante.Enabled = !bloquear;
            txtCodigo.Enabled = !bloquear;
            txtTitulo.Enabled = !bloquear;
            dtpFecha.Enabled = !bloquear;
            txtDias.Enabled = !bloquear;
            btnPrestar.Enabled = !bloquear;
        }
    }
}