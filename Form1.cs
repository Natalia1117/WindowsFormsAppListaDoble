using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsAppListaDoble
{
    public partial class Form1 : Form
    {
        NodoDoble lista = new NodoDoble();

        public Form1()
        {
            InitializeComponent();

        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {

            string nombre = txtCancion.Text;
            if (!string.IsNullOrEmpty(nombre))
            {
                lista.InsertarFinal(nombre);
                listBox1.Items.Insert(0, nombre); // Mostrar en la lista
                lblActual.Text = "Sonando: " + lista.ObtenerActual();
                txtCancion.Clear();
            }
            else
            {
                MessageBox.Show("Escribe el nombre de la canción.");
            }
        }

        private void bntSiguiente_Click(object sender, EventArgs e)
        {


            if (!lista.Siguiente())
            {
                MessageBox.Show("Ya estás en la última canción.");
            }
            lblActual.Text = "Sonando: " + lista.ObtenerActual();


        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {

            if (!lista.Anterior())
            {
                MessageBox.Show("Ya estás en la primera canción.");
            }
            lblActual.Text = "Sonando: " + lista.ObtenerActual();


        }
    }
}
