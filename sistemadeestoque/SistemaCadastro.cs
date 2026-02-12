using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SistemaBancario
{
    public partial class Sistema
    {
        private List <Usuario> usuarios = new List<Usuario> ();
        public Usuario? UsuarioLogado {  get; private set; }


        public void Cadastro()
        {
            Console.Clear();
            Console.WriteLine("======= PAGINA DE CADASTRO =======");

            Console.WriteLine("Digite seu nome de usuario:");
            string nome = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(nome)){

                Console.WriteLine("seu nome não pode ser vazio misera ");
            }
            Console.WriteLine("digite sua senha :");
            string senha = Console.ReadLine() ?? "";

            Usuario novoUsuario = new Usuario
            {
                Nome = nome,
                Senha = senha,
                Saldo = 0
            };
            usuarios.Add(novoUsuario);

            Console.WriteLine("\nConta criada com sucesso Agora já pode fazer o Login.");
            Console.WriteLine("Pressione a tecla ESC do seu teclado  para voltar ao menu...");
            Console.ReadKey();
            {
                
            }
        }
    }
}
