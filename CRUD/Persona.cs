using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using MySql.Data.MySqlClient;

namespace CRUD
{
    public partial class Persona : Form
    {
        public Persona()
        {
            InitializeComponent();
        }

        //metodo limpiar

        private void limpiar() {
           
            txtApellido.Clear();
            txtCuit.Clear();
            txtNombre.Clear();  
            txtTelefono.Clear();    
        }
        
        
   
        //Me permite salir del sistema
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        //Instancio la clase Crud
        crud Accion = new crud();

        //Boton que me permite guardar personas
        private void btnGaurdar_Click(object sender, EventArgs e)
        {
            
           //Llamo a metodo insertar y le asigno los valores
            Accion.InsertarPersona(txtNombre.Text, txtApellido.Text, Int64.Parse(txtCuit.Text), Int64.Parse(txtTelefono.Text));
           limpiar();
        }
    }
}
