# SA2 Atividade 1: Desenvolvimento de sistema de controle de clientes

Sistema de console em C# para controle de clientes (Pessoa Física e Pessoa Jurídica), desenvolvido a partir do diagrama de classes UML abaixo.

## Diagrama de classes

```
                 Clientes (abstrata)
       + nome : string
       + endereco : string
       # valor : float
       # valor_imposto : float
       # total : float
       + Pagar_Imposto(v : float) : void
                    /_\
           ___________|___________
          |                       |
    Pessoa_Fisica           Pessoa_Juridica
    + cpf : string          + cnpj : string
    + rg : string           + ie : string
                            + Pagar_Imposto(v : float) : void
```

## Estrutura do projeto

```
SistemaControleClientes/
├── Program.cs                 # Menu e regras de negócio (E/S, laços, condicionais)
├── Models/
│   ├── Cliente.cs             # Classe abstrata (base)
│   ├── PessoaFisica.cs        # Herda de Cliente
│   └── PessoaJuridica.cs      # Herda de Cliente e sobrescreve Pagar_Imposto
└── SistemaControleClientes.csproj
```

## Conceitos de linguagem C# aplicados

- Entrada e saída de dados: `Console.ReadLine`, `Console.Write`, `Console.WriteLine`.
- Declaração de variáveis: `int`, `float`, `string`, `bool`.
- Operadores aritméticos: soma, subtração e multiplicação no cálculo do imposto.
- Estruturas condicionais: `if` / `else if` / `else` e `switch`.
- Estruturas de repetição: `do-while` (menu principal e validação de entrada), `for` e `foreach`.
- Operadores relacionais e lógicos: `==`, `!=`, `<`, `<=`, `>`, `>=`, `&&`, `||`.

## Conceitos de POO aplicados

- **Abstração**: `Cliente` é uma classe abstrata que modela o conceito geral de cliente e define um método abstrato (`ObterDocumento`).
- **Classes, propriedades e métodos**: `Cliente`, `PessoaFisica`, `PessoaJuridica`, com propriedades encapsuladas e métodos de negócio.
- **Herança**: `PessoaFisica` e `PessoaJuridica` herdam de `Cliente`.
- **Polimorfismo**: `Pagar_Imposto` tem comportamento próprio em `PessoaJuridica` (alíquota progressiva) enquanto `PessoaFisica` usa a implementação herdada (alíquota fixa de 15%).
- **Encapsulamento**: campos privados/protegidos acessados via propriedades públicas.

## Como executar

Requer o [.NET SDK 8.0](https://dotnet.microsoft.com/download) instalado.

```bash
cd SistemaControleClientes
dotnet run
```

## Funcionalidades do menu

1. Cadastrar Pessoa Física
2. Cadastrar Pessoa Jurídica
3. Listar clientes cadastrados
4. Calcular/pagar imposto de um cliente
5. Buscar cliente por nome
6. Remover cliente
0. Sair
