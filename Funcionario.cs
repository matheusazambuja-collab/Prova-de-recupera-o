using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova
{
    public abstract  class Funcionario
    {
        private string nome;
        private double salariobase;

        public string Nome
        {
            get{ return nome;}
            set{ nome = value;}
        }

        public double Salariobase
        {
            get{ return salariobase;}
            set{salariobase = value; }
        }

        public void Salario()
    {
          Console.WriteLine($"O seu salario é de {salariobase}");
      }

       public abstract void  ExibirDados();
    }
}