using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ATIVIDADE.api
{
    public class Imovel
    {
                private string endereco;
        private double valor;

        public string Endereco
        {
            get { return endereco; }
            set { endereco = value; }
        }

        public double Valor
        {
            get { return valor; }
            set { valor = value; }
        }

        public Imovel(string endereco, double valor)
        {
            Endereco = endereco;
            Valor = valor;
        }

        public void AplicarDesconto(double porcentagem)
        {
            Valor = Valor - (Valor * porcentagem / 100);
        }
    }
}