using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsAppListaDoble
{
    public class Nodo
    {

        public string Dato; // Aquí guardamos el nombre de la canción
        public Nodo Siguiente;
        public Nodo Anterior;

        public Nodo(string dato)
        {
            Dato = dato;
            Siguiente = null;
            Anterior = null;
        }

    }
}
