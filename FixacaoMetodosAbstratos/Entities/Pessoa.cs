using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FixacaoMetodosAbstratos.Entities.Enums;

namespace FixacaoMetodosAbstratos.Entities {
    abstract class Pessoa {

        public string Name { get; set; }
        public double AnualIncome { get; set; }
        public TipoPessoa Type { get; set; }

        public Pessoa(string name, double anualIncome, TipoPessoa type) {
            Name = name;
            AnualIncome = anualIncome;
            Type = type;
        }


        public abstract double Tax();
    }
}
