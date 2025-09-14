using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SistemaRestaurante
{
    public partial class Form1 : Form
    {
        private GestorRestaurante gestor;

        public Form1()
        {
            InitializeComponent();
            gestor = new GestorRestaurante();
            ConfigurarInicio();
            AgregarDatosPrueba();
            ActualizarMenu();
        }

        private void ConfigurarInicio()
        {
            //Para ocultar controles de postre al inicio
            chkContieneAzucar.Visible = false;
            cmbTamanio.Visible = false;
            lblTamanio.Visible = false;
        }

        private void AgregarDatosPrueba()
        {
            //Plato principal de prueba jj
            var plato1 = new Plato
            {
                Nombre = "Pasta Carbonara",
                Precio = 12.99m,
                Ingredientes = new List<string> { "Pasta", "Huevo", "Queso", "Bacon" }
            };

            //Postre de prueba
            var postre1 = new Postre
            {
                Nombre = "Tiramisú",
                Precio = 6.50m,
                Ingredientes = new List<string> { "Queso mascarpone", "Café", "Cacao", "Bizcochos" },
                ContieneAzucar = true,
                TamanioPorcion = "Mediano"
            };

            gestor.AgregarPlato(plato1);
            gestor.AgregarPlato(postre1);
        }

        private void ActualizarMenu()
        {
            var menu = gestor.ObtenerMenu();

            dgvMenu.DataSource = null;
            dgvMenu.DataSource = menu;

            //para ocultar columnas
            if (dgvMenu.Columns.Contains("Ingredientes"))
                dgvMenu.Columns["Ingredientes"].Visible = false;
            if (dgvMenu.Columns.Contains("ContieneAzucar"))
                dgvMenu.Columns["ContieneAzucar"].Visible = false;
            if (dgvMenu.Columns.Contains("TamanioPorcion"))
                dgvMenu.Columns["TamanioPorcion"].Visible = false;

            MostrarEstadisticas();
        }

        private void MostrarEstadisticas()
        {
            var stats = gestor.ObtenerEstadisticas();
            lblTotal.Text = $"Total: {stats.total}";
            lblPrincipales.Text = $"Principales: {stats.principales}";
            lblPostres.Text = $"Postres: {stats.postres}";
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            lstIngredientes.Items.Clear();
            chkContieneAzucar.Checked = false;
            cmbTipoPlato.SelectedIndex = 0;
            txtIngrediente.Clear();
            txtBuscar.Clear();
        }

        private void MostrarDetalles(Plato plato)
        {
            StringBuilder sb = new StringBuilder();

            if (plato is Postre postre)
            {
                sb.AppendLine("=== POSTRE ===");
                sb.AppendLine($"Nombre: {postre.Nombre}");
                sb.AppendLine($"Precio: ${postre.Precio}");
                sb.AppendLine($"Ingredientes: {string.Join(", ", postre.Ingredientes)}");
                sb.AppendLine($"Contiene Azúcar: {(postre.ContieneAzucar ? "Sí" : "No")}");
                sb.AppendLine($"Tamaño Porción: {postre.TamanioPorcion}");
                sb.AppendLine("==================");
            }
            else
            {
                sb.AppendLine("=== PLATO PRINCIPAL ===");
                sb.AppendLine($"Nombre: {plato.Nombre}");
                sb.AppendLine($"Precio: ${plato.Precio}");
                sb.AppendLine($"Ingredientes: {string.Join(", ", plato.Ingredientes)}");
                sb.AppendLine("==================");
            }

            txtDetalles.Text = sb.ToString();
        }

        //eventos

        private void cmbTipoPlato_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool esPostre = cmbTipoPlato.SelectedIndex == 1;
            chkContieneAzucar.Visible = esPostre;
            cmbTamanio.Visible = esPostre;
            lblTamanio.Visible = esPostre;
        }

        private void btnAgregarIng_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtIngrediente.Text))
            {
                lstIngredientes.Items.Add(txtIngrediente.Text);
                txtIngrediente.Clear();
                txtIngrediente.Focus();
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("Debe ingresar un nombre para el plato");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPrecio.Text))
                {
                    MessageBox.Show("Debe ingresar un precio");
                    return;
                }

                if (lstIngredientes.Items.Count == 0)
                {
                    MessageBox.Show("Debe agregar al menos un ingrediente");
                    return;
                }

                Plato nuevoPlato;

                if (cmbTipoPlato.SelectedIndex == 0)
                {
                    nuevoPlato = new Plato();
                }
                else
                {
                    nuevoPlato = new Postre
                    {
                        ContieneAzucar = chkContieneAzucar.Checked,
                        TamanioPorcion = cmbTamanio.SelectedItem?.ToString() ?? "Mediano"
                    };
                }

                nuevoPlato.Nombre = txtNombre.Text;
                nuevoPlato.Precio = decimal.Parse(txtPrecio.Text);
                nuevoPlato.Ingredientes = lstIngredientes.Items.Cast<string>().ToList();

                gestor.AgregarPlato(nuevoPlato);
                ActualizarMenu();
                LimpiarCampos();

                MessageBox.Show("¡Plato agregado correctamente!");
            }
            catch (FormatException)
            {
                MessageBox.Show("El precio debe ser un número válido");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void dgvMenu_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMenu.SelectedRows.Count > 0 && dgvMenu.SelectedRows[0].DataBoundItem != null)
            {
                var plato = (Plato)dgvMenu.SelectedRows[0].DataBoundItem;
                MostrarDetalles(plato);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvMenu.SelectedRows.Count > 0)
            {
                var plato = (Plato)dgvMenu.SelectedRows[0].DataBoundItem;

                if (MessageBox.Show($"¿Eliminar '{plato.Nombre}'?", "Confirmar",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    gestor.EliminarPlato(plato.Id);
                    ActualizarMenu();
                    txtDetalles.Clear();
                }
            }
            else
            {
                MessageBox.Show("Selecciona un plato para eliminar");
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                ActualizarMenu();
                return;
            }

            var resultados = gestor.ObtenerMenu()
                .Where(p => p.Nombre.ToLower().Contains(txtBuscar.Text.ToLower()))
                .ToList();

            dgvMenu.DataSource = null;
            dgvMenu.DataSource = resultados;
        }

        private void txtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void lblTamanio_Click(object sender, EventArgs e)
        {

        }
    }
}