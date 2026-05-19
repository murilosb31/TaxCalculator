using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FixacaoMetodosAbstratos.Entities.Enums;

namespace FixacaoMetodosAbstratos.Entities {
    class Individual : Pessoa {
        public double HealthExpenditures { get; set; }

        public Individual(string name, double anualIncome, TipoPessoa type, double healthExpenditures) : base(name, anualIncome, type) {
            HealthExpenditures = healthExpenditures;
        }

        public override double Tax() {
            if (AnualIncome < 20000.00) {
                return AnualIncome * 0.15 - HealthExpenditures * 0.5;
            }
            else {
                return AnualIncome * 0.25 - HealthExpenditures * 0.5;
            }
        }


    }
}
