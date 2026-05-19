using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FixacaoMetodosAbstratos.Entities.Enums;

namespace FixacaoMetodosAbstratos.Entities {
    class Company : Pessoa {

        public double NumberOfEmployees { get; set; }

        public Company(string name, double anualIncome, TipoPessoa type, double numberOfEmployees) : base(name, anualIncome, type) {
            NumberOfEmployees = numberOfEmployees;
        }

        public override double Tax() {
                       if (NumberOfEmployees > 10) {
                return AnualIncome * 0.14;
            }
            else {
                return AnualIncome * 0.16;
            }
        }
    }
}
