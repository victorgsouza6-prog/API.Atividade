using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ATIVIDADE.api
{
    public class Data
    {
                private int dia;

        public int Dia
        {
            get { return dia; }
            set
            {
                if (value < 1 || value > 31)
                {
                    throw new ArgumentException("O dia deve estar entre 1 e 31.");
                }

                dia = value;
            }
        }

        public int Mes { get; set; }

        public int Ano { get; set; }

        public Data(int dia, int mes, int ano)
        {
            Dia = dia;
            Mes = mes;
            Ano = ano;
        }
    }
}