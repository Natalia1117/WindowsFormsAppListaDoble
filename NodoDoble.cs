using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsAppListaDoble
{
    public class NodoDoble
    {

        private Nodo cabeza;
        private Nodo actual;

        public void InsertarFinal(string dato)
        {
            Nodo nuevo = new Nodo(dato);
            if (cabeza == null)
            {
                cabeza = nuevo;
                actual = nuevo;
            }
            else
            {
                Nodo temp = cabeza;
                while(temp.Siguiente != null)
                {
                    temp = temp.Siguiente;
                }
                temp.Siguiente = nuevo;
                nuevo.Anterior = temp;
            }
        }

        public string ObtenerActual()
        {
            return actual != null ? actual.Dato : "No hay canción";
        }


        public bool Siguiente()
        {
            if (actual != null && actual.Siguiente != null)
            {
                actual = actual.Siguiente;
                return true;
            }
            return false;
        }

        public bool Anterior()
        {
            if (actual != null && actual.Anterior != null)
            {
                actual = actual.Anterior;
                return true;
            }
            return false;
        }


  

    }
}
