using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ATIVIDADE.api
{
    public class Produto
    {
        // Atributos privados
        private string nome = "";
        private double preco;
        private int quantidade;

        // Getter e Setter para nome
        public string getNome()
        {
            return nome;
        }

        public void setNome(string nome)
        {
            this.nome = nome;
        }

        // Getter e Setter para preco
        public double getPreco()
        {
            return preco;
        }

        public void setPreco(double preco)
        {
            this.preco = preco;
        }

        // Getter e Setter para quantidade
        public int getQuantidade()
        {
            return quantidade;
        }

        public void setQuantidade(int quantidade)
        {
            this.quantidade = quantidade;
        }
    }
}