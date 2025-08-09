using System;
using System.Globalization;

class ContaBancaria
{
public string Nome { get; private set; }
public int NumeroConta { get; private set; }
private double saldo;

public ContaBancaria(string nome, int numeroConta, double valorInicial)
{
Nome = nome;
NumeroConta = numeroConta;
saldo = valorInicial >= 0 ? valorInicial : 0;
}

public bool Depositar(double valor)
{
if (valor < 1)
{
Console.WriteLine("Depósito mínimo é de R$ 1,00.");
return false;
}
saldo += valor;
return true;
}

public bool Sacar(double valor)
{
if (valor <= 0)
{
Console.WriteLine("O valor de saque deve ser positivo.");
return false;
}
if (valor > saldo)
{
Console.WriteLine("Saldo insuficiente.");
return false;
}
saldo -= valor;
return true;
}

public void ExibirDados()
{
Console.WriteLine("----- Dados da Conta -----");
Console.WriteLine($"Titular: {Nome}");
Console.WriteLine($"Número da Conta: {NumeroConta}");
Console.WriteLine($"Saldo: {saldo.ToString("C2", CultureInfo.CurrentCulture)}");
}
}

class Program
{
static void Main()
{
ContaBancaria conta = null;
bool sair = false;

while (!sair)
{
Console.WriteLine("\n--- Banco dos Programadores ---");
Console.WriteLine("1 - Criar nova conta");
Console.WriteLine("2 - Depositar");
Console.WriteLine("3 - Sacar");
Console.WriteLine("4 - Exibir dados da conta");
Console.WriteLine("5 - Sair");
Console.Write("Escolha uma opção: ");

string opcao = Console.ReadLine();
Console.WriteLine();

switch (opcao)
{
case "1":
Console.Write("Nome completo: ");
string nome = Console.ReadLine();

Console.Write("Número da conta: ");
int numeroConta = int.Parse(Console.ReadLine());

Console.Write("Valor inicial (R$): ");
double valorInicial = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

conta = new ContaBancaria(nome, numeroConta, valorInicial);
Console.WriteLine("Conta criada com sucesso!");
break;

case "2":
if (conta == null)
{
Console.WriteLine("Crie uma conta primeiro!");
break;
}
Console.Write("Valor para depósito: R$ ");
double valorDep = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
conta.Depositar(valorDep);
break;

case "3":
if (conta == null)
{
Console.WriteLine("Crie uma conta primeiro!");
break;
}
Console.Write("Valor para saque: R$ ");
double valorSaq = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
conta.Sacar(valorSaq);
break;

case "4":
if (conta == null)
{
Console.WriteLine("Crie uma conta primeiro!");
break;
}
conta.ExibirDados();
break;

case "5":
sair = true;
Console.WriteLine("Encerrando o sistema...");
break;

default:
Console.WriteLine("Opção inválida!");
break;
}
}
}
}






// explicacao////////

// Organização da Classe ContaBancaria*

// - Encapsulamento de propriedades e métodos
// - Validação de dados
// - Métodos claros para depósito, saque e exibição de dados

// *Classe Program*

// - Menu simples e intuitivo
// - Utilização de `switch` para lidar com opções
// - Validação de dados

// *Objetivo:* Sistema de conta bancária simples e fácil de usar