using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ATIVIDADE.api
{
    public class Livro
    {
        // Atributos privados
        private string titulo = "";
        private string autor = "";
        private int numeroPaginas;

        // Getter e Setter para titulo
        public string getTitulo()
        {
            return titulo;
        }

        public void setTitulo(string titulo)
        {
            this.titulo = titulo;
        }

        // Getter e Setter para autor
        public string getAutor()
        {
            return autor;
        }

        public void setAutor(string autor)
        {
            this.autor = autor;
        }

        // Getter e Setter para numeroPaginas
        public int getNumeroPaginas()
        {
            return numeroPaginas;
        }

        public void setNumeroPaginas(int numeroPaginas)
        {
            this.numeroPaginas = numeroPaginas;
        }
    }
}