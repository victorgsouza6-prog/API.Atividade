using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ATIVIDADE.api
{
    public class Circulo
    {
                public double Raio { get; set; }

        public double Diametro
        {
            get { return 2 * Raio; }
        }

        public double Area
        {
            get { return Math.PI * Raio * Raio; }
        }

        public Circulo(double raio)
        {
            Raio = raio;
        }
    }
}