using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ATIVIDADE.api
{
    public class Voo
    {
                private string origem;
        private string destino;

        public int NumeroVoo { get; set; }

        public string Origem
        {
            get { return origem; }
            set
            {
                if (value == destino)
                {
                    throw new ArgumentException("A origem e o destino não podem ser a mesma cidade.");
                }

                origem = value;
            }
        }

        public string Destino
        {
            get { return destino; }
            set
            {
                destino = value;

                if (origem == destino)
                {
                    throw new ArgumentException("A origem e o destino não podem ser a mesma cidade.");
                }
            }
        }

        public Voo(int numeroVoo, string origem, string destino)
        {
            NumeroVoo = numeroVoo;
            Destino = destino;
            Origem = origem;
        }
    }
}