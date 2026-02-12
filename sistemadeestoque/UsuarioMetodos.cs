using System;

namespace SistemaBancario;

public partial class Usuario
{
    public void Depositar(decimal valor)
    {
        Saldo += valor;
        Console.WriteLine($"Depósito de {valor:C} realizado com sucesso!");
    }

    public void Sacar(decimal valor)
    {
        if (valor > Saldo)
        {
            Console.WriteLine("Não foi possível realizar seu saque: saque maior que o saldo da sua conta.");
        }
        else
        {
         

            Saldo -= valor;
            Console.WriteLine($"Saque de {valor:C} realizado! Saldo atual: {Saldo:C}");
        }
    }

    public void PedirEmprestimo(decimal valor)
    {
        if (valor > LimiteEmprestimo)
        {
            Console.WriteLine($"Não foi possível realizar o empréstimo. O valor máximo que você ainda pode tirar é {LimiteEmprestimo:C}.");
        }
        else
        {
            Saldo += valor;
            LimiteEmprestimo -= valor;
            Console.WriteLine($"Empréstimo de {valor:C} aprovado! Saldo atualizado.");
        }
    }
}