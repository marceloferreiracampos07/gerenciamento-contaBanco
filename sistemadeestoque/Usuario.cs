using System;

namespace SistemaBancario; 

public partial class Usuario 
{
    public string Nome { get; set; } = string.Empty; 
    public string Senha { get; set; } = string.Empty;
    public decimal Saldo { get; set; }
    public decimal LimiteEmprestimo { get; set; } = 5000.00m;
}