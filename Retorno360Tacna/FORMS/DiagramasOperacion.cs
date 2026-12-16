using System;
using System.Drawing;
using System.Windows.Forms;
using Retorno360Tacna.MODELS;
using Retorno360Tacna.SERVICES;

namespace Retorno360Tacna.FORMS
{
    /// <summary>
    /// Pantalla de bienvenida del sistema
    /// Se muestra al iniciar la aplicación
    /// </summary>
    public partial class DiagramasOperacion : Form
    {
        private Usuario? usuarioActual;



        public DiagramasOperacion()
        {
            InitializeComponent();
            KeyPreview = true;
        }

        public DiagramasOperacion(ConexionInfo conexion, Usuario? usuario = null)
        {
            InitializeComponent();
            usuarioActual = usuario;
            KeyPreview = true;
        }

        private void DiagramasOperacion_Load(object sender, EventArgs e)
        {
            button1.Visible = false;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Shift | Keys.P))
            {
                ToggleDebugButton();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        public void ToggleDebugButton()
        {
            button1.Visible = !button1.Visible;
            button1.BringToFront();
            button1.Focus();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmsPruebaBMS prueba = new FrmsPruebaBMS();
            prueba.Show();
        }
    }
}