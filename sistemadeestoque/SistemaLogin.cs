using System;

namespace SistemaBancario;

public partial class Sistema
{
    

    public void Login()
    {
        Console.Clear();
        Console.WriteLine("======= LOGIN =======");

        Console.Write("Digite seu nome de usuario: ");
        string nome = Console.ReadLine() ?? "";

        Console.Write("Digite sua senha: ");
        string senha = Console.ReadLine() ?? "";

       
        Usuario? usuarioEncontrado = usuarios.Find(u => u.Nome == nome && u.Senha == senha);

        
        if (usuarioEncontrado != null)
        {
            UsuarioLogado = usuarioEncontrado; 
            Console.WriteLine("\nLogin realizado com sucesso! Bem-vindo.");
        }
        else
        {
            Console.WriteLine("\nErro: Nome de usuário ou senha incorretos.");
        }

        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }
}