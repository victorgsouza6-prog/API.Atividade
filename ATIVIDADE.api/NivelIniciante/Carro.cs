using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ATIVIDADE.api
{
    public class Carro
    {
     private String marca;
    private String modelo;
    private int ano;

    public Carro(String marca, String modelo, int ano) {
        this.marca = marca;
        this.modelo = modelo;
        setAno(ano); // utiliza a validação
    }

    public String getMarca() {
        return marca;
    }

    public void setMarca(String marca) {
        this.marca = marca;
    }

    public String getModelo() {
        return modelo;
    }

    public void setModelo(String modelo) {
        this.modelo = modelo;
    }

    public int getAno() {
        return ano;
    }

    public void setAno(int ano) {
        if (ano < 1886) {
            throw new IllegalArgumentException(
                "O ano de fabricação não pode ser anterior a 1886."
            );
        }
        this.ano = ano;
    }
    }

    [Serializable]
    internal class IllegalArgumentException : Exception
    {
        public IllegalArgumentException()
        {
        }

        public IllegalArgumentException(string? message) : base(message)
        {
        }

        public IllegalArgumentException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}