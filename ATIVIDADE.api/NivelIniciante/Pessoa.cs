using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ATIVIDADE.api
{
    public class Pessoa
    {
         private int idade;

        public int Idade
        {
            get { return idade; }
            set
            {
                idade = value;

                if (idade >= 18)
                    Console.WriteLine("A pessoa é maior de idade.");
                else
                    Console.WriteLine("A pessoa é menor de idade.");
            }
        }

        public Pessoa(int idade)
        {
            Idade = idade;
        } 
    }
}