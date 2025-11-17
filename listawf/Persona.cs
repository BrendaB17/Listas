using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace listawf
{
    internal class Persona
    {
      public string Nombre { get; set; }
       public int Dni { get; set; }

        public Persona(string n, int num) 
        {
            Nombre = n;
            Dni = num;
        }
        public Persona()
        {
         
        }
    }
}
