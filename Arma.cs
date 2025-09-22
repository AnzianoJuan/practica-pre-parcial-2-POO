using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_pre_parcial_2
{
    internal class Arma
    {
        public bool Estalla { get; set; }

        public string DescripcionArma { get; set; }

        public string MarcaYModelo { get; set; }

        public int CapacidadDeDisparo { get; set; }

        public bool EsArmaBlanca { get; set; }

        public Arma(string DescripcionArma,string marcaYmodelo,int capacidadDeDisparo,bool EsArmaBlanca,bool estalla)
        {
            this.DescripcionArma = DescripcionArma;
            this.Estalla = estalla;
            this.MarcaYModelo = marcaYmodelo;
            this.CapacidadDeDisparo = capacidadDeDisparo;
            this.EsArmaBlanca = EsArmaBlanca;
        }


    }
}
