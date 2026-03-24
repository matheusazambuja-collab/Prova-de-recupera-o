using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova
{
    public abstract  class Conta
    {
        private int numero;

        private string titular;

        private double saldo;

        public int Numero
        {
            get{ return numero;}
            set{ numero = value;}
        }

        public string Titular
        {
            get{ return titular;}
            set{titular = value; }
        }

        public double Saldo
        {
            get{return saldo;}
            set{saldo = value;}
        }

        public void Depositar()
        {
            Console.WriteLine($"Foi {numero} depositado no nome {titular}");
        }
        
    public void Sacar()
        {
            Console.WriteLine($"Foi {Numero} sacado ");
        }

        public abstract void  ExibirSaldo();
}
    }
