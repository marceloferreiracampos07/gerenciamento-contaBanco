# 🏦 Sistema Bancário Modular - C# 10

Este é um projeto de simulação de sistema bancário desenvolvido em **C# 10 (.NET 6/8)**. O diferencial deste projeto é a organização estrutural utilizando **Partial Classes**, o que permite separar a lógica de negócio da interface de usuário de forma elegante e escalável.

## 🚀 Funcionalidades

- **Cadastro de Usuários:** Sistema de persistência em memória para novos clientes.
- **Autenticação:** Validação de login e senha para acesso à conta.
- **Operações Bancárias:**
  - Depósitos e Saques com atualização de saldo em tempo real.
  - Validação de saldo insuficiente com mensagens de erro customizadas.
- **Sistema de Empréstimo:** Limite pré-aprovado de R$ 5.000,00 que desconta do limite disponível conforme o uso.

## 🛠️ Tecnologias e Diferenciais Técnicos

- **C# 10:** Uso de *File-scoped Namespaces* e *Top-level Statements* para um código mais limpo e menos verboso.
- **Partial Classes:** A classe `Usuario` e a classe `Sistema` foram divididas em múltiplos arquivos, separando propriedades de métodos e lógica de login de lógica de operações.
- **Formatação de Moeda:** Uso de interpolação de strings com cultura local (`:C`) para exibição de valores monetários.

## 📂 Estrutura do Repositório

O projeto está dividido nos seguintes arquivos:

- `Program.cs`: Ponto de entrada (Main) que gerencia os menus.
- `Usuario.cs`: Definição dos dados do cliente.
- `UsuarioMetodos.cs`: Lógica de cálculo financeiro (Saque, Depósito, Empréstimo).
- `SistemaLogin.cs`: Lógica de autenticação de usuários.
- `SistemaCadastro.cs`: Gerenciamento da lista de usuários e criação de contas.
- `SistemaOperacoes.cs`: Interface do menu interno do cliente.

## 🔧 Como executar

1. Clone o repositório:
   ```bash
   git clone [https://github.com/seu-usuario/seu-repositorio.git](https://github.com/seu-usuario/seu-repositorio.git)
