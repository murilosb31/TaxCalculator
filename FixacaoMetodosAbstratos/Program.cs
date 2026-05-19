using FixacaoMetodosAbstratos.Entities;
using FixacaoMetodosAbstratos.Entities.Enums;
using System;
using System.Collections.Generic;

namespace FixacaoMetodosAbstratos {
    class Program {
        static void Main(string[] args) {

            List<Pessoa> list = new List<Pessoa>();
            double TotalTaxes = 0.0;

            Console.WriteLine("------------------------------");
            Console.WriteLine("Enter the number of tax payers:");
            Console.WriteLine("------------------------------");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine();


            for (int i = 1; i <= n; i++) {
                  Console.WriteLine("------------------------------");
                  Console.WriteLine($"Tax payer number #{i} data: ");
                  Console.WriteLine("------------------------------");
                  Console.WriteLine("Individual or company (i/c)?");
                  char ch = char.Parse(Console.ReadLine());
                  TipoPessoa tipo = (TipoPessoa)char.Parse(Console.ReadLine().ToLower());

                if (tipo == TipoPessoa.Individual) {

                    Console.WriteLine();
                    Console.WriteLine("Name: ");
                    string name = Console.ReadLine();
                    Console.WriteLine("Anual income: ");
                    double anualIncome = double.Parse(Console.ReadLine());
                    Console.WriteLine("Health expenditures: ");
                    double healthExpenditures = double.Parse(Console.ReadLine());

                    Pessoa pessoa = new Individual(name, anualIncome, TipoPessoa.Individual, healthExpenditures);
                    list.Add(pessoa);
                    TotalTaxes += pessoa.Tax();
                }
               else if (tipo == TipoPessoa.Company) {
                    Console.WriteLine();
                    Console.WriteLine("Name: ");
                    string name = Console.ReadLine();
                    Console.WriteLine("Anual income: ");
                    double anualIncome = double.Parse(Console.ReadLine());
                    Console.WriteLine("Number of employees: ");
                    double numberOfEmployees = double.Parse(Console.ReadLine());


                    Pessoa pessoa = new Company(name, anualIncome, TipoPessoa.Company, numberOfEmployees);
                    list.Add(pessoa);
                    TotalTaxes += pessoa.Tax();
                }
                else {
                    Console.WriteLine("Invalid type!");
                    return;
                }
            }
            Console.WriteLine();
            Console.WriteLine("------------------------------");
            Console.WriteLine("TAXES PAID: ");
            Console.WriteLine("------------------------------");

            foreach (Pessoa pessoa in list) {
                Console.WriteLine($"{pessoa.Name}: $ {pessoa.Tax().ToString("F2")}");
            }
            Console.WriteLine();
            Console.WriteLine($"TOTAL TAXES: {TotalTaxes.ToString("F2")}");
        }
    }
}