using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Arbol
    {
        public Nodo raiz_principal = null;

        public void Insertar(ref Nodo raiz, int dato) //El "ref" copia los datos originales
        {
            if (raiz == null)
            {
                Nodo nuevo = new Nodo();
                nuevo.dato = dato;

                raiz = nuevo;
            }
            else
            {
                if(dato < raiz.dato) //Se manda a la izquierda... 
                {
                    Insertar(ref raiz.izq, dato);
                }
                else if(dato > raiz.dato)//Se manda a la derecha...
                {
                    Insertar(ref raiz.der, dato);
                }
                else
                {
                    Console.WriteLine("Elemento duplicado");
                }
            }
        }
        public void DibujarArbol(Nodo raiz, int nivel) //Es como el Mostrar xd
        {
            if (raiz != null)
            {
                DibujarArbol(raiz.der, nivel+1);//Imprime para el lado derecho
                for(int i = 0; i < nivel; i++)
                {
                    Console.Write("  ");
                }
                Console.WriteLine(raiz.dato);
                DibujarArbol(raiz.izq, nivel + 1);//Imprime para el lado izquierdo
            }
        }
        public void PreOrden(Nodo raiz)
        {
            if(raiz != null)
            {
                Console.WriteLine(raiz.dato);
                PreOrden(raiz.izq);
                PreOrden(raiz.der);
            }
        }
        public void PosOrden(Nodo raiz)
        {
            PosOrden(raiz.izq);
            PosOrden(raiz.der );
            Console.WriteLine(raiz.dato);
        }
        public void InOrden(Nodo raiz)
        {
            InOrden(raiz.izq);
            Console.WriteLine(raiz.dato);
            InOrden(raiz.der );
        }
        public void Buscar(Nodo raiz, int dato) //El "ref" copia los datos originales
        {
            if (raiz == null)
            {
                Console.WriteLine("Valor  no encontrado");
            }
            else
            {
                if (dato < raiz.dato) //Se manda a la izquierda...
                {
                    Buscar(raiz.izq, dato);
                }
                else if (dato > raiz.dato)//Se manda a la derecha...
                {
                    Buscar(raiz.der, dato);
                }
                else
                {
                    Console.WriteLine("Valor encontrado");
                }
            }
        }
    }
}
