using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ATIVIDADE.api
{
    public class ContaBancaria
    {
        private string numeroConta = "";
        private double saldo;

        // Getter e Setter do número da conta
        public string getNumeroConta()
        {
            return numeroConta;
        }

        public void setNumeroConta(string numeroConta)
        {
            this.numeroConta = numeroConta;
        }

        // Getter do saldo (sem setter!)
        public double getSaldo()
        {
            return saldo;
        }

        // Método para depositar
        public void depositar(double valor)
        {
            if (valor > 0)
            {
                saldo += valor;
            }
            else
            {
                Console.WriteLine("Erro: valor de depósito inválido.");
            }
        }

        // Método para sacar
        public void sacar(double valor)
        {
            if (valor > 0 && valor <= saldo)
            {
                saldo -= valor;
            }
            else
            {
                Console.WriteLine("Erro: saque inválido ou saldo insuficiente.");
            }
        }
    }
}