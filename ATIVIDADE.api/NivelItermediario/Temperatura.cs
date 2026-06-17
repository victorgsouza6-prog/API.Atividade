using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ATIVIDADE.api
{
    public class Temperatura
    {
                private double valorEmCelsius;

        public double Celsius
        {
            get { return valorEmCelsius; }
            set { valorEmCelsius = value; }
        }

        public Temperatura(double celsius)
        {
            Celsius = celsius;
        }

        public double GetFahrenheit()
        {
            return (Celsius * 9 / 5) + 32;
        }
    }
}