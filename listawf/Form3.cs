using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace listawf
{
    public partial class Form3 : Form
    {
        List<Persona> personas = new List<Persona>();
        Persona nn;
        public Form3()
        {
            InitializeComponent();
        }
            private void Form3_Load(object sender, EventArgs e)
            {
                nn = new Persona("Carlos", 44454656);
                personas.Add(nn);
                nn = new Persona("Pepe", 42004056);
                personas.Add(nn);
                nn = new Persona("Sandra", 32554785);
                personas.Add(nn);

                //listView1 = personas;
                /* foreach (Persona p in personas)
                 {
                     ListViewItem item = new ListViewItem(p.Nombre);
                     item.SubItems.Add(p.Dni.ToString());
                     listView1.Items.Add(item);
                         }*/
                listBox1.DataSource = personas;
                listBox2.DataSource = personas;
                listBox1.DisplayMember = "Nombre";
                listBox2.DisplayMember = "Dni";

            }


            private void Ocultar(object sender, FormClosingEventArgs e)
            {
                //this.Hide();
                this.Visible = false;
                e.Cancel = true;
            }

        private void nuevaVentana_TextChanged(object sender, EventArgs e)
        {

        }
    }
    }
