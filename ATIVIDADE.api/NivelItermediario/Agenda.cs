using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ATIVIDADE.api
{
    public class Agenda
    {
                private Contato contato;

        public Contato Contato
        {
            get { return contato; }
            set { contato = value; }
        }

        public Agenda(Contato contato)
        {
            Contato = contato;
        }
    }
}