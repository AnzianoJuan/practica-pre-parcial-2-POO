using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_pre_parcial_2
{
    internal class Basquetbolista : Personaje
    {
        public bool EstaExpulsado { get; set; }

        public float PorcentajeDeAcierto { get; set; }

        public string PosicionEnCancha { get; set; }

        public bool EsJugadorEstrella { get; set; }

        public Basquetbolista(string nombre, Genero genero,bool estaExpulsado,float porcentajeDeAcierto,string posicionEnCancha,bool esJugadorEstrella) : base(nombre, genero) 
        { 
            this.EstaExpulsado = estaExpulsado;
            this.PorcentajeDeAcierto = porcentajeDeAcierto;
            this.PosicionEnCancha = posicionEnCancha;
            this.EsJugadorEstrella = esJugadorEstrella;
        
        }

        public void BloquearLanzamiento()
        {
            Console.WriteLine("BLOQUEANDO LANZAMIENTO....");
        }

        public override void Correr()
        {
            Console.WriteLine("BASQUETBOLISTA SALTANDO....");
        }

        public override void Saltar()
        {
            Console.WriteLine("BASQUETBOLISTA SALTANDO...");
        }

        public void LanzarPelota()
        {
            Console.WriteLine("LANZANDO PELOTA....");
        }

    }
}
