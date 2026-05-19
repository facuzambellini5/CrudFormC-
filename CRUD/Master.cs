using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD
{
    //Clase para realizar crud de personas
    public class crud {
        //Creo el objeto de conexion

        MySqlConnection conectar = new MySqlConnection("Server=localhost;Database=usuario;User=root;Password=hernan1990;");


        //Creo un metodo publico que recibe 4 parametros
        public void InsertarPersona(string Nombre, string Apellido, Int64 Cuit, Int64 Telefono)
        {
            try

            {
                // VAriable insert contiene la sentencia mysql de insercion 
                string Insertar = "INSERT INTO Persona (Nombre,Apellido,Cuit,Telefono) VALUES (@Nombre,@Apellido,@Cuit,@Telefono)";

                // paso los parametros de la accion que deseo realizar y en que base de datos quiero relizarlo en este caso inserción y conexion
                MySqlCommand cmd = new MySqlCommand(Insertar, conectar);

                //parametrizo los datos que va a recibir mi sentencia.

                cmd.Parameters.AddWithValue("@Nombre", Nombre);
                cmd.Parameters.AddWithValue("@Apellido", Apellido);
                cmd.Parameters.AddWithValue("@Cuit", Cuit);
                cmd.Parameters.AddWithValue("@Telefono", Telefono);
                //Abro la conexion
                conectar.Open();
                //Ejecuto la inserción 
                cmd.ExecuteNonQuery();
                //Cierro la conexion
                conectar.Close();

                MessageBox.Show("Persona guardada con exito");
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

            //Metodo para buscar una Persona por apellido y nombre

            //Metodo para Actualizar una Persona 

            //Metodo para eliminar una persona

        }


    }

    //Clase para validar datos
    public class Validacion { 
    
    }

}
