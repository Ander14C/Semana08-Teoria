using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana08_Teoria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Arbol abb=new Arbol();

            abb.Insertar(ref abb.raiz_principal, 10);
            abb.Insertar(ref abb.raiz_principal, 15);
            abb.Insertar(ref abb.raiz_principal, 6);
            abb.Insertar(ref abb.raiz_principal, 7);

            abb.DibujarArbol(abb.raiz_principal, 0);

            abb.InOrden(abb.raiz_principal);
        }
    }
}
