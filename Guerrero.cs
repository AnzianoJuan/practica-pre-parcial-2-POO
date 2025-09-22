using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_pre_parcial_2
{
    internal class Guerrero : Personaje
    {
        public Arma ArmaEnUso { get; set; }

        public List<Arma> ArmasCapturadas { get; set; }

        public bool EsInmortal { get; set; }

        public int CantidadDeVidas { get; set; }

        public int CantArmasCapturadas 
        {
            get
            {
                return this.ArmasCapturadas.Count;
            }
                
        }


        public Guerrero(string nombre,Genero genero,int cantVidas,bool esInmortal) : base(nombre, genero)
        {
            this.ArmasCapturadas = new List<Arma>();
            this.CantidadDeVidas = cantVidas;
            this.EsInmortal = esInmortal;
        }

        public void AtacarEnemigo()
        {
            Console.WriteLine("ATACANDO....");
        }

        public override void Correr()
        {
            Console.WriteLine($"GUERRERO ATACANDO....");
        }

        public override void Saltar()
        {
            Console.WriteLine($"GUERRERO SALTANDO....");
        }

        public void CambiarDeArma(Arma arma)
        {
            Console.WriteLine($"CAMBIANDO ARMA : {this.ArmaEnUso} - POR ARMA : {arma.DescripcionArma}");
            this.ArmaEnUso = arma;
        }
    }
}
