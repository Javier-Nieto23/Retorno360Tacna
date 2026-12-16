using Retorno360Tacna.MODELS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Retorno360Tacna.SERVICES;

namespace Retorno360Tacna.FORMS
{

    public partial class FrmsPruebaBMS : Form
    {

        // clase de prueba para la conexion con BMS
        public FrmsPruebaBMS()
        {
            InitializeComponent();
        }


        //aqui estara el codigo de prueba para la conexion con BMS 
        public void TestqueryBMS()
        {

        }



        private void button1_Click(object sender, EventArgs e)
        {
            ConexionBMS conexionBMS = new ConexionBMS();
            bool conexionExitosa = conexionBMS.ProbarConexion();

            if (conexionExitosa)
            {
                MessageBox.Show("Conexión exitosa a BMS.");
            }
            else
            {
                MessageBox.Show("Error al conectar a BMS.");
            }
        }
    }
}
