using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ATIVIDADE.api
{
    public class Paciente
    {
                public string Nome { get; set; }

        private double peso;

        public double Peso
        {
            get { return peso; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("O peso deve ser maior que zero.");
                }

                peso = value;
            }
        }

        public Paciente(string nome, double peso)
        {
            Nome = nome;
            Peso = peso;
        }
    }
}