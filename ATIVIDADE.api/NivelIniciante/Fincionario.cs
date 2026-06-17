using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ATIVIDADE.api
{
    public class Fincionario
    {
                public string Nome { get; set; }

        private double salario;

        public double Salario
        {
            get { return salario; }
            set
            {
                if (value < salario)
                {
                    Console.WriteLine("O salário não pode ser reajustado para um valor menor.");
                }
                else
                {
                    salario = value;
                }
            }
        }

        public Fincionario(string nome, double salario)
        {
            Nome = nome;
            Salario = salario;
        }
    }
}