using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lista_Simple__1_
{
    internal class Lista
    {
        private Nodo primero = null;

        public void Insertar(int num)
        {

            Nodo nuevo = new Nodo();
            nuevo.Numero = num;

            if (primero == null)
            {

                primero = nuevo;

            }
            else
            {
                Nodo actual = primero;
                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente;
                }
                actual.Siguiente = nuevo;

            }
        }
        public void mostrar(ListBox lista)
        {
            Nodo actual = primero;
            while (actual != null)
            {

                lista.Items.Add(actual.Numero);
                actual = actual.Siguiente;

            }

         
        }

    }
}
