using System;
using System.Drawing;
using System.Windows.Forms;
using SistemaInventario.Formularios;
using SistemaInventario.Utilidades;

namespace SistemaInventario
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            Text = "Sistema de Inventario";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(800, 520);
            BackColor = Color.WhiteSmoke;

            Label titulo = new Label
            {
                Text = "Sistema de Inventario",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(35, 30)
            };

            Label subtitulo = new Label
            {
                Text = "Selecciona una sección para comenzar",
                Font = new Font("Segoe UI", 11),
                AutoSize = true,
                Location = new Point(39, 82)
            };

            Label usuarioActual = new Label
            {
                Text = SesionUsuario.UsuarioActual.NombreUsuario + " - " + SesionUsuario.UsuarioActual.Rol,
                AutoSize = true,
                Location = new Point(520, 40)
            };

            Button botonCerrarSesion = new Button
            {
                Text = "Cerrar sesión",
                Size = new Size(125, 32),
                Location = new Point(640, 68)
            };
            botonCerrarSesion.Click += (emisor, argumentos) => Close();

            FlowLayoutPanel opciones = new FlowLayoutPanel
            {
                Location = new Point(30, 130),
                Size = new Size(740, 330),
                AutoScroll = true
            };

            AgregarOpcion(opciones, "Productos", () => AbrirFormulario(new FrmProductos()));
            AgregarOpcion(opciones, "Categorías", () => AbrirFormulario(new FrmCategorias()));
            AgregarOpcion(opciones, "Proveedores", () => AbrirFormulario(new FrmProveedores()));
            AgregarOpcion(opciones, "Movimientos de stock", () => AbrirFormulario(new FrmMovimientosStock()));
            AgregarOpcion(opciones, "Informes", () => AbrirFormulario(new FrmInformes()));
            if (SesionUsuario.EsAdministrador)
            {
                AgregarOpcion(opciones, "Usuarios", () => AbrirFormulario(new FrmUsuarios()));
            }

            Controls.Add(titulo);
            Controls.Add(subtitulo);
            Controls.Add(usuarioActual);
            Controls.Add(botonCerrarSesion);
            Controls.Add(opciones);
        }

        private static void AgregarOpcion(FlowLayoutPanel panel, string texto, Action accion)
        {
            Button boton = new Button
            {
                Text = texto,
                Width = 330,
                Height = 75,
                Margin = new Padding(10),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.White
            };

            boton.Click += (sender, args) => accion();
            panel.Controls.Add(boton);
        }

        private void AbrirFormulario(Form formulario)
        {
            using (formulario)
            {
                formulario.ShowDialog(this);
            }
        }
    }
}