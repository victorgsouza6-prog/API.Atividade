using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ATIVIDADE.api
{
    public class Triangulo
    {
                private double ladoA;
        private double ladoB;
        private double ladoC;

        public double LadoA
        {
            get { return ladoA; }
            set
            {
                if (!ValidarTriangulo(value, LadoB, LadoC))
                {
                    throw new ArgumentException("Os lados não formam um triângulo válido.");
                }

                ladoA = value;
            }
        }

        public double LadoB
        {
            get { return ladoB; }
            set
            {
                if (!ValidarTriangulo(LadoA, value, LadoC))
                {
                    throw new ArgumentException("Os lados não formam um triângulo válido.");
                }

                ladoB = value;
            }
        }

        public double LadoC
        {
            get { return ladoC; }
            set
            {
                if (!ValidarTriangulo(LadoA, LadoB, value))
                {
                    throw new ArgumentException("Os lados não formam um triângulo válido.");
                }

                ladoC = value;
            }
        }

        public Triangulo(double ladoA, double ladoB, double ladoC)
        {
            if (!ValidarTriangulo(ladoA, ladoB, ladoC))
            {
                throw new ArgumentException("Os lados não formam um triângulo válido.");
            }

            this.ladoA = ladoA;
            this.ladoB = ladoB;
            this.ladoC = ladoC;
        }

        private bool ValidarTriangulo(double a, double b, double c)
        {
            return a > 0 && b > 0 && c > 0 &&
                   a + b > c &&
                   a + c > b &&
                   b + c > a;
        }
    }
}