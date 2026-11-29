using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Sistena_de_Registro_de_Calificaciones.models;
using Sistena_de_Registro_de_Calificaciones.Services;

namespace Sistena_de_Registro_de_Calificaciones
{
    public partial class FrmPrincipal : Form
    {
        private sealed class RegistroCalificacion
        {
            public string Codigo { get; set; } = string.Empty;
            public string Nombre { get; set; } = string.Empty;
            public int Periodo1 { get; set; }
            public int Periodo2 { get; set; }
            public int Periodo3 { get; set; }
            public int Periodo4 { get; set; }
            public int Promedio { get; set; }
            public string Estado { get; set; } = string.Empty;
        }

        private readonly GestorCalificaciones _gestor = new();
        private readonly List<RegistroCalificacion> _registros = [];

        public FrmPrincipal()
        {
            InitializeComponent();
            ConfigurarTabla();
            ConfigurarBarraLateral();
        }

        private void ConfigurarTabla()
        {
            dgvCalificaciones.ReadOnly = true;
            dgvCalificaciones.AllowUserToAddRows = false;
            dgvCalificaciones.MultiSelect = false;
            dgvCalificaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCalificaciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ConfigurarBarraLateral()
        {
            if (cmbFiltroEstado.Items.Count == 0)
            {
                cmbFiltroEstado.Items.AddRange(["Todos", "Aprobados", "Reprobados"]);
            }

            if (cmbFiltroEstado.SelectedIndex < 0)
            {
                cmbFiltroEstado.SelectedIndex = 0;
            }

            txtBuscarSidebar.TextChanged -= TxtBuscarSidebar_TextChanged;
            txtBuscarSidebar.TextChanged += TxtBuscarSidebar_TextChanged;

            cmbFiltroEstado.SelectedIndexChanged -= CmbFiltroEstado_SelectedIndexChanged;
            cmbFiltroEstado.SelectedIndexChanged += CmbFiltroEstado_SelectedIndexChanged;

            btnCargarFila.Click -= BtnCargarFila_Click;
            btnCargarFila.Click += BtnCargarFila_Click;

            btnEliminarFila.Click -= BtnEliminarFila_Click;
            btnEliminarFila.Click += BtnEliminarFila_Click;

            btnLimpiarTabla.Click -= BtnLimpiarTabla_Click;
            btnLimpiarTabla.Click += BtnLimpiarTabla_Click;
        }

        private void RefrescarTabla()
        {
            string textoBusqueda = txtBuscarSidebar.Text.Trim().ToLowerInvariant();
            string filtroEstado = cmbFiltroEstado.SelectedItem?.ToString() ?? "Todos";

            var filtrados = _registros.Where(r =>
            {
                bool coincideTexto = string.IsNullOrEmpty(textoBusqueda) ||
                    r.Codigo.ToLowerInvariant().Contains(textoBusqueda) ||
                    r.Nombre.ToLowerInvariant().Contains(textoBusqueda);

                bool coincideEstado = filtroEstado == "Todos" ||
                    (filtroEstado == "Aprobados" && r.Estado == "Aprobado") ||
                    (filtroEstado == "Reprobados" && r.Estado == "Reprobado");

                return coincideTexto && coincideEstado;
            });

            dgvCalificaciones.Rows.Clear();
            foreach (var r in filtrados)
            {
                dgvCalificaciones.Rows.Add(
                    r.Codigo,
                    r.Nombre,
                    r.Periodo1,
                    r.Periodo2,
                    r.Periodo3,
                    r.Periodo4,
                    r.Promedio,
                    r.Estado
                );
            }
        }

        private bool TryObtenerDatos(bool exigirCodigoYNombre, out Estudiante? estudiante)
        {
            estudiante = null;

            string codigo = txtCodigo.Text.Trim();
            string nombre = txtNombre.Text.Trim();

            if (exigirCodigoYNombre && (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(nombre)))
            {
                MessageBox.Show(
                    "Ingresa el código y el nombre del estudiante.",
                    "Datos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }

            if (!int.TryParse(txtPeriodo1.Text.Trim(), out int p1) ||
                !int.TryParse(txtPeriodo2.Text.Trim(), out int p2) ||
                !int.TryParse(txtPeriodo3.Text.Trim(), out int p3) ||
                !int.TryParse(txtPeriodo4.Text.Trim(), out int p4))
            {
                MessageBox.Show(
                    "Las cuatro calificaciones de período deben ser números enteros.",
                    "Formato no válido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }

            estudiante = new Estudiante
            {
                Codigo = string.IsNullOrWhiteSpace(codigo) ? "000" : codigo,
                Nombre = string.IsNullOrWhiteSpace(nombre) ? "Estudiante" : nombre,
                Periodo1 = p1,
                Periodo2 = p2,
                Periodo3 = p3,
                Periodo4 = p4
            };

            if (!_gestor.ValidarCalificaciones(estudiante))
            {
                MessageBox.Show(
                    "Cada período debe tener una calificación entre 0 y 100.",
                    "Calificación fuera de rango",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }

            return true;
        }

        private void ActualizarTarjetaResultado(int promedio, string estado)
        {
            lblPromedioValor.Text = promedio.ToString();
            lblEstadoValor.Text = estado;
            lblEstadoValor.ForeColor = estado == "Aprobado" ? Color.SeaGreen : Color.Firebrick;
        }

        private void BtnCalcular_Click(object? sender, EventArgs e)
        {
            if (!TryObtenerDatos(exigirCodigoYNombre: false, out Estudiante? estudiante) || estudiante is null)
            {
                return;
            }

            int promedio = (int)_gestor.CalcularPromedio(estudiante);
            string estado = _gestor.DeterminarEstado(promedio);
            ActualizarTarjetaResultado(promedio, estado);
        }

        private void BtnRegistrar_Click(object? sender, EventArgs e)
        {
            if (!TryObtenerDatos(exigirCodigoYNombre: true, out Estudiante? estudiante) || estudiante is null)
            {
                return;
            }

            int promedio = (int)_gestor.CalcularPromedio(estudiante);
            string estado = _gestor.DeterminarEstado(promedio);

            ActualizarTarjetaResultado(promedio, estado);

            _registros.Add(new RegistroCalificacion
            {
                Codigo = estudiante.Codigo,
                Nombre = estudiante.Nombre,
                Periodo1 = (int)estudiante.Periodo1,
                Periodo2 = (int)estudiante.Periodo2,
                Periodo3 = (int)estudiante.Periodo3,
                Periodo4 = (int)estudiante.Periodo4,
                Promedio = promedio,
                Estado = estado
            });

            RefrescarTabla();
            LimpiarEntradas();
        }

        private void BtnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarEntradas();
            lblPromedioValor.Text = "0";
            lblEstadoValor.Text = "Pendiente";
            lblEstadoValor.ForeColor = SystemColors.ControlText;
        }

        private void TxtBuscarSidebar_TextChanged(object? sender, EventArgs e)
        {
            RefrescarTabla();
        }

        private void CmbFiltroEstado_SelectedIndexChanged(object? sender, EventArgs e)
        {
            RefrescarTabla();
        }

        private void BtnCargarFila_Click(object? sender, EventArgs e)
        {
            if (dgvCalificaciones.CurrentRow is null || dgvCalificaciones.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Selecciona una fila en la tabla para cargarla.", "Sin selección",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var fila = dgvCalificaciones.CurrentRow;
            txtCodigo.Text = fila.Cells[0].Value?.ToString() ?? string.Empty;
            txtNombre.Text = fila.Cells[1].Value?.ToString() ?? string.Empty;
            txtPeriodo1.Text = fila.Cells[2].Value?.ToString() ?? string.Empty;
            txtPeriodo2.Text = fila.Cells[3].Value?.ToString() ?? string.Empty;
            txtPeriodo3.Text = fila.Cells[4].Value?.ToString() ?? string.Empty;
            txtPeriodo4.Text = fila.Cells[5].Value?.ToString() ?? string.Empty;

            if (int.TryParse(fila.Cells[6].Value?.ToString(), out int prom))
            {
                string estado = fila.Cells[7].Value?.ToString() ?? "Pendiente";
                ActualizarTarjetaResultado(prom, estado);
            }
        }

        private void BtnEliminarFila_Click(object? sender, EventArgs e)
        {
            if (dgvCalificaciones.CurrentRow is null || dgvCalificaciones.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Selecciona una fila en la tabla para eliminarla.", "Sin selección",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string codigo = dgvCalificaciones.CurrentRow.Cells[0].Value?.ToString() ?? string.Empty;
            string nombre = dgvCalificaciones.CurrentRow.Cells[1].Value?.ToString() ?? string.Empty;

            var objetivo = _registros.FirstOrDefault(r => r.Codigo == codigo && r.Nombre == nombre);
            if (objetivo is not null)
            {
                _registros.Remove(objetivo);
                RefrescarTabla();
            }
        }

        private void BtnLimpiarTabla_Click(object? sender, EventArgs e)
        {
            if (_registros.Count == 0)
            {
                return;
            }

            var respuesta = MessageBox.Show(
                "¿Deseas vaciar todos los registros de la tabla?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                _registros.Clear();
                RefrescarTabla();
            }
        }

        private void LimpiarEntradas()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtPeriodo1.Clear();
            txtPeriodo2.Clear();
            txtPeriodo3.Clear();
            txtPeriodo4.Clear();
            txtCodigo.Focus();
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }
    }
}