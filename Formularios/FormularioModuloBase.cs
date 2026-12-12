using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using SistemaInventario.Utilidades;

namespace SistemaInventario.Formularios
{
    public class FormularioModuloBase : Form
    {
        protected readonly FlowLayoutPanel PanelCampos;
        protected readonly DataGridView Tabla;
        protected event EventHandler BusquedaCambiada;
        private readonly FlowLayoutPanel _panelBotones;
        private readonly TextBox _cuadroBusqueda;

        protected FormularioModuloBase(string titulo, string descripcion)
        {
            Text = titulo;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1000, 600);
            MinimumSize = new Size(1000, 600);

            Label etiquetaTitulo = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(24, 18)
            };

            Label etiquetaDescripcion = new Label
            {
                Text = descripcion,
                Font = new Font("Segoe UI", 9),
                AutoSize = true,
                MaximumSize = new Size(930, 0),
                Location = new Point(26, 62)
            };

            PanelCampos = new FlowLayoutPanel
            {
                Location = new Point(24, 100),
                Size = new Size(940, 145),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoScroll = true,
                WrapContents = true
            };

            _panelBotones = new FlowLayoutPanel
            {
                Location = new Point(24, 250),
                Size = new Size(940, 48),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label etiquetaBusqueda = new Label
            {
                Text = "Buscar:",
                AutoSize = true,
                Location = new Point(24, 316)
            };

            _cuadroBusqueda = new TextBox
            {
                Location = new Point(85, 311),
                Size = new Size(360, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            _cuadroBusqueda.TextChanged += FiltrarTabla;

            Tabla = new DataGridView
            {
                Location = new Point(24, 345),
                Size = new Size(940, 175),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoGenerateColumns = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                BackgroundColor = Color.White
            };

            Button botonVolver = new Button
            {
                Text = "Volver al menú",
                Width = 125,
                Height = 36,
                Location = new Point(ClientSize.Width - 149, ClientSize.Height - 48),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            botonVolver.Click += (sender, args) => Close();

            Controls.Add(etiquetaTitulo);
            Controls.Add(etiquetaDescripcion);
            Controls.Add(PanelCampos);
            Controls.Add(_panelBotones);
            Controls.Add(etiquetaBusqueda);
            Controls.Add(_cuadroBusqueda);
            Controls.Add(Tabla);
            Controls.Add(botonVolver);
        }

        protected void AgregarCampo(string etiqueta, Control control)
        {
            Panel contenedor = new Panel
            {
                Width = 220,
                Height = 62,
                Margin = new Padding(4)
            };

            Label texto = new Label
            {
                Text = etiqueta,
                Location = new Point(2, 0),
                AutoSize = true
            };

            control.Location = new Point(2, 22);
            control.Width = 210;
            control.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            contenedor.Controls.Add(texto);
            contenedor.Controls.Add(control);
            PanelCampos.Controls.Add(contenedor);
        }

        protected Button AgregarBoton(string texto, EventHandler accion)
        {
            Button boton = new Button
            {
                Text = texto,
                Width = 115,
                Height = 36,
                Margin = new Padding(0, 0, 10, 0)
            };
            boton.Click += accion;
            _panelBotones.Controls.Add(boton);
            return boton;
        }

        protected void AplicarPermisosEdicion(params Button[] botonesDeEdicion)
        {
            if (SesionUsuario.EsAdministrador)
            {
                return;
            }

            foreach (Button boton in botonesDeEdicion)
            {
                boton.Visible = false;
            }
        }

        protected void EstablecerCamposHabilitados(bool habilitados)
        {
            foreach (Control contenedor in PanelCampos.Controls)
            {
                foreach (Control campo in contenedor.Controls)
                {
                    if (!(campo is Label))
                    {
                        campo.Enabled = habilitados;
                    }
                }
            }
        }

        protected void AgregarColumna(string nombre, string titulo, int ancho)
        {
            Tabla.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = nombre,
                HeaderText = titulo,
                Width = ancho,
                ReadOnly = true
            });
        }

        protected void AgregarFila(object dato, params object[] valores)
        {
            int indice = Tabla.Rows.Add(valores);
            Tabla.Rows[indice].Tag = dato;
            Tabla.Rows[indice].Visible = CoincideConBusqueda(Tabla.Rows[indice]);
        }

        private void FiltrarTabla(object sender, EventArgs e)
        {
            Tabla.CurrentCell = null;
            Tabla.ClearSelection();

            foreach (DataGridViewRow fila in Tabla.Rows)
            {
                fila.Visible = CoincideConBusqueda(fila);
            }

            EventHandler manejador = BusquedaCambiada;
            if (manejador != null)
            {
                manejador(this, EventArgs.Empty);
            }
        }

        private bool CoincideConBusqueda(DataGridViewRow fila)
        {
            string busqueda = _cuadroBusqueda.Text.Trim();
            if (busqueda.Length == 0)
            {
                return true;
            }

            foreach (DataGridViewCell celda in fila.Cells)
            {
                string valor = Convert.ToString(celda.Value);
                if (valor != null && valor.IndexOf(busqueda, StringComparison.CurrentCultureIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }

        protected void EjecutarOperacion(Action accion)
        {
            try
            {
                accion();
            }
            catch (SqliteException ex)
            {
                MostrarError("SQLite: " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                MostrarError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MostrarError(ex.Message);
            }
            catch (FormatException ex)
            {
                MostrarError("Revisa el formato de los valores ingresados. " + ex.Message);
            }
        }

        protected void MostrarError(string mensaje)
        {
            MessageBox.Show(this, mensaje, "No se pudo completar la operación",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        protected void MostrarInformacion(string mensaje)
        {
            MessageBox.Show(this, mensaje, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
