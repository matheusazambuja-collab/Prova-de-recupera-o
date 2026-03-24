using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova
{
    public class Contapoupanca : Conta
    {
         public override void ExibirSaldo()
        {
            Console.WriteLine($"está rendendo");
        }
    }
}