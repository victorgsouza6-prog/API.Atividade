using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ATIVIDADE.api
{
    public class Retangulo
    {
                private double baseRetangulo;
        private double altura;

        public double Base
        {
            get { return baseRetangulo; }
            set { baseRetangulo = value; }
        }

        public double Altura
        {
            get { return altura; }
            set { altura = value; }
        }

        public Retangulo(double baseRetangulo, double altura)
        {
            Base = baseRetangulo;
            Altura = altura;
        }

        public double CalcularArea()
        {
            return Base * Altura;
        }
    }
}