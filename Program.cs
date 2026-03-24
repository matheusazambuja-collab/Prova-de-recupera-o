// using prova;

// Contacorrente contacorrente = new Contacorrente();
// contacorrente.Titular = "Marco";
// contacorrente.Numero = 20;
// contacorrente.Saldo = 2000;

// Console.WriteLine($"Nome do cidadão: {contacorrente.Titular}");
// Console.WriteLine($"Numero: {contacorrente.Numero} ");
// Console.WriteLine($"Seu saldo é de : {contacorrente.Saldo}");

// contacorrente.Depositar();
// contacorrente.Sacar();
// contacorrente.ExibirSaldo();

// Contapoupanca contapoupanca = new Contapoupanca();
// contapoupanca.Titular = "Arthur";
// contapoupanca.Numero = 67;
// contapoupanca.Saldo = 5000;

// Console.WriteLine($"Nome do cidadão: {contapoupanca.Titular}");
// Console.WriteLine($"Numero: {contapoupanca.Numero} ");
// Console.WriteLine($"Seu saldo é de : {contapoupanca.Saldo}");

// contapoupanca.Depositar();
// contapoupanca.Sacar();
// contapoupanca.ExibirSaldo();


using prova;

Desenvolvedor desenvolvedor = new Desenvolvedor();
desenvolvedor.Nome = "Marco";
desenvolvedor.Salariobase = 2000;
 

Console.WriteLine($"Nome do Desenvolvedro: {desenvolvedor.Nome}");
 Console.WriteLine($"Seu salario de R${desenvolvedor.Salariobase} ");

desenvolvedor.Salario();
desenvolvedor.ExibirDados();

Gerente gerente = new Gerente();
gerente.Nome = "Matheus";
gerente.Salariobase = 1000;
 

Console.WriteLine($"Nome do gerente: {gerente.Nome}");
 Console.WriteLine($"Seu salario de R${gerente.Salariobase} ");

gerente.Salario();
gerente.ExibirDados();
