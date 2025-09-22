using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_pre_parcial_2
{
    internal abstract class Personaje
    {
        public Genero Genero { get; set; }

        public string Nombre { get; set; }

        public Personaje(string nombre,Genero genero)
        {
            this.Nombre = nombre;
            this.Genero = genero;  
        }


        public abstract void Correr();

        public abstract void Saltar();

    
    }

    enum Genero
    {
        Masculino,
        Femenino
    }
}
