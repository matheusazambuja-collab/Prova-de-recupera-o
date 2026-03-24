using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova
{
    public class Contacorrente : Conta
    {
        public override void ExibirSaldo()
        {
            Console.WriteLine($"limite");
        }
    }
}