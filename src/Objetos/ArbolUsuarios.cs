using System;
using System.Collections.Generic;

namespace Cabral_FROGGER.Datos
{
    /// <summary>
    /// Arbol binario de busqueda de usuarios, ordenado por nombre.
    /// Insertar, buscar y recorrer se hacen de forma recursiva.
    /// </summary>
    internal class ArbolUsuarios
    {
        private class Nodo
        {
            public Usuario Dato;
            public Nodo Izquierdo;
            public Nodo Derecho;

            public Nodo(Usuario dato)
            {
                Dato = dato;
            }
        }

        private Nodo raiz;

        public int Cantidad { get; private set; }

        public void Insertar(Usuario usuario)
        {
            raiz = Insertar(raiz, usuario);
        }

        private Nodo Insertar(Nodo nodo, Usuario usuario)
        {
            // Caso base: encontro el lugar vacio
            if (nodo == null)
            {
                Cantidad++;
                return new Nodo(usuario);
            }

            int comparacion = Comparar(usuario.Nombre, nodo.Dato.Nombre);

            if (comparacion < 0)
                nodo.Izquierdo = Insertar(nodo.Izquierdo, usuario);
            else if (comparacion > 0)
                nodo.Derecho = Insertar(nodo.Derecho, usuario);
            // Si es igual, el usuario ya esta en el arbol y no se repite

            return nodo;
        }

        /// <summary>Devuelve el usuario con ese nombre, o null si no esta.</summary>
        public Usuario Buscar(string nombre)
        {
            return Buscar(raiz, nombre);
        }

        private Usuario Buscar(Nodo nodo, string nombre)
        {
            if (nodo == null)
                return null;                    // llego al final: no esta

            int comparacion = Comparar(nombre, nodo.Dato.Nombre);

            if (comparacion == 0)
                return nodo.Dato;               // lo encontro

            // Descarta la mitad del arbol en cada paso
            return comparacion < 0
                ? Buscar(nodo.Izquierdo, nombre)
                : Buscar(nodo.Derecho, nombre);
        }

        /// <summary>Todos los usuarios ordenados alfabeticamente (recorrido inorden).</summary>
        public List<Usuario> EnOrden()
        {
            List<Usuario> resultado = new List<Usuario>();
            EnOrden(raiz, resultado);
            return resultado;
        }

        private void EnOrden(Nodo nodo, List<Usuario> resultado)
        {
            if (nodo == null)
                return;

            EnOrden(nodo.Izquierdo, resultado);
            resultado.Add(nodo.Dato);
            EnOrden(nodo.Derecho, resultado);
        }

        // Sin distinguir mayusculas: igual que la base de datos
        private static int Comparar(string a, string b)
        {
            return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
        }
    }
}