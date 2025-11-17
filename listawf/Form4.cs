using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace listawf
{
 
    public partial class Form4 : Form
    {
        List<Persona> personas = new List<Persona>();

        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            string rutasDeArchivos = "archivo.txt"; 
            try
            {
                personas = LeerPersonas(rutasDeArchivos);
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                TextWriter archivo = new StreamWriter(rutasDeArchivos);
                archivo.Close();
            }
        }
        private void Ocultar(object sender, FormClosingEventArgs e)
        {
            this.Visible = false;
            e.Cancel = true;
        }

        private static List<Persona> LeerPersonas(string ruta)
        {
            var listaDePersonas = new List<Persona>();
           
            if (!File.Exists(ruta))
            {
                throw new FileNotFoundException("El archivo no existe en la ruta: {ruta}");
            }

            using (TextReader lector = new StreamReader(ruta)) 
            {
                string linea;
                while ((linea = lector.ReadLine()) != null) 
                {
                    string[] partes = linea.Split(',');

                    if (partes.Length == 2)
                    {
                        var persona = new Persona
                           (
                           partes[0],
                           int.Parse(partes[1])
                           );
                        listaDePersonas.Add(persona);
                    }
                    return listaDePersonas;
                }
            
            }
            return listaDePersonas;
        }
    }
}

