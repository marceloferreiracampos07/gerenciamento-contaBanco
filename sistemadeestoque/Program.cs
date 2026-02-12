using SistemaBancario;

Sistema banco = new Sistema();

while (true)
{
    if (banco.UsuarioLogado == null)
    {
        Console.Clear();
        Console.WriteLine("======= BANCO Jr =======");
        Console.WriteLine("1. Fazer Login");
        Console.WriteLine("2. Criar Nova Conta");
        Console.WriteLine("3. Fechar Sistema");
        Console.Write("\nEscolha uma opção: ");

        string opcao = Console.ReadLine() ?? "";

        if (opcao == "1")
        {
            banco.Login();
        }
        else if (opcao == "2")
        {
            banco.Cadastro();
        }
        else if (opcao == "3")
        {
            Console.WriteLine("Sistema encerrado.");
            break;
        }
        else
        {
            Console.WriteLine("Opção inválida! Pressione qualquer tecla...");
            Console.ReadKey();
        }
    }
    else
    {
        
        banco.Menu();
    }
}