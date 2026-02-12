using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaBancario
{
    public partial class Sistema
    {
        public void Menu()
        {
            bool logado = true;

            while (logado)
            {
                Console.Clear();
                Console.WriteLine("--- ÁREA DO CLIENTE ---");
                Console.WriteLine($"Usuário: {UsuarioLogado.Nome}");
                Console.WriteLine($"Saldo Atual: {UsuarioLogado.Saldo:C}");
                Console.WriteLine($"Limite de Empréstimo: {UsuarioLogado.LimiteEmprestimo:C}");
                Console.WriteLine("-----------------------");
                Console.WriteLine("1. Sacar");
                Console.WriteLine("2. Depositar");
                Console.WriteLine("3. Pedir Empréstimo");
                Console.WriteLine("4. Sair (Logout)");
                Console.Write("\nEscolha uma opção: ");

                string opcao = Console.ReadLine() ?? "";

                switch (opcao)
                {
                    case "1":
                        Console.Write("Valor do saque: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal vSaque))
                        {
                            UsuarioLogado.Sacar(vSaque);
                        }
                        break;

                    case "2":
                        Console.Write("Valor do depósito: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal vDep))
                        {
                            UsuarioLogado.Depositar(vDep);
                        }
                        break;

                    case "3":
                        Console.Write("Quanto deseja de empréstimo? ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal vEmp))
                        {
                            UsuarioLogado.PedirEmprestimo(vEmp);
                        }
                        break;

                    case "4":
                        UsuarioLogado = null;
                        logado = false;
                        Console.WriteLine("Sessão finalizada.");
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

                if (logado)
                {
                    Console.WriteLine("\nPressione qualquer tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }
    }
}
