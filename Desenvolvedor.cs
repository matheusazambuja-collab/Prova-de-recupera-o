using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova
{
    public class Desenvolvedor : Funcionario
    {
         public override void ExibirDados()
        {
            Console.WriteLine($" Exibindo dados ...");
        }
    }
}