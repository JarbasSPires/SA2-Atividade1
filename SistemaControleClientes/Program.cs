using System;
using System.Collections.Generic;
using SistemaControleClientes.Models;

namespace SistemaControleClientes
{
    /// <summary>
    /// Sistema de Controle de Clientes.
    /// Demonstra: entrada/saida de dados, declaracao de variaveis,
    /// operadores aritmeticos, estruturas condicionais e de repeticao,
    /// operadores relacionais e logicos, alem dos pilares de POO
    /// (abstracao, heranca, polimorfismo e encapsulamento).
    /// </summary>
    class Program
    {
        // Lista que guarda tanto PessoaFisica quanto PessoaJuridica,
        // gracas ao polimorfismo (todas sao Cliente)
        static List<Cliente> clientes = new List<Cliente>();

        static void Main(string[] args)
        {
            int opcao;

            // Estrutura de repeticao do-while: repete ate o usuario escolher sair (opcao 0)
            do
            {
                MostrarMenu();
                opcao = LerInteiro("Escolha uma opcao: ");

                // Estrutura condicional switch-case
                switch (opcao)
                {
                    case 1:
                        CadastrarPessoaFisica();
                        break;
                    case 2:
                        CadastrarPessoaJuridica();
                        break;
                    case 3:
                        ListarClientes();
                        break;
                    case 4:
                        PagarImposto();
                        break;
                    case 5:
                        BuscarCliente();
                        break;
                    case 6:
                        RemoverCliente();
                        break;
                    case 0:
                        Console.WriteLine("Encerrando o sistema. Ate mais!");
                        break;
                    default:
                        Console.WriteLine("Opcao invalida. Tente novamente.\n");
                        break;
                }

            } while (opcao != 0); // operador relacional (!=)
        }

        static void MostrarMenu()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("   SISTEMA DE CONTROLE DE CLIENTES");
            Console.WriteLine("==========================================");
            Console.WriteLine("1 - Cadastrar Pessoa Fisica");
            Console.WriteLine("2 - Cadastrar Pessoa Juridica");
            Console.WriteLine("3 - Listar Clientes");
            Console.WriteLine("4 - Pagar/Calcular Imposto de um Cliente");
            Console.WriteLine("5 - Buscar Cliente por nome");
            Console.WriteLine("6 - Remover Cliente");
            Console.WriteLine("0 - Sair");
            Console.WriteLine("==========================================");
        }

        // ----- Metodos auxiliares de entrada de dados (com validacao em laco) -----

        static int LerInteiro(string mensagem)
        {
            int numero;
            bool valido;

            do
            {
                Console.Write(mensagem);
                string entrada = Console.ReadLine();
                valido = int.TryParse(entrada, out numero);

                if (!valido)
                    Console.WriteLine("Entrada invalida. Digite um numero inteiro.");

            } while (!valido);

            return numero;
        }

        static float LerFloat(string mensagem)
        {
            float numero;
            bool valido;

            do
            {
                Console.Write(mensagem);
                string entrada = Console.ReadLine();

                // operador logico &&: precisa ser numero E ser maior ou igual a zero
                valido = float.TryParse(entrada, out numero) && numero >= 0;

                if (!valido)
                    Console.WriteLine("Entrada invalida. Digite um valor numerico maior ou igual a zero.");

            } while (!valido);

            return numero;
        }

        static string LerTexto(string mensagem)
        {
            string texto;

            do
            {
                Console.Write(mensagem);
                texto = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(texto))
                    Console.WriteLine("O campo nao pode ficar vazio.");

            } while (string.IsNullOrWhiteSpace(texto));

            return texto;
        }

        // ----- Operacoes do sistema -----

        static void CadastrarPessoaFisica()
        {
            Console.WriteLine("\n--- Cadastro de Pessoa Fisica ---");
            string nome = LerTexto("Nome: ");
            string endereco = LerTexto("Endereco: ");
            string cpf = LerTexto("CPF: ");
            string rg = LerTexto("RG: ");

            PessoaFisica pf = new PessoaFisica(nome, endereco, cpf, rg);
            clientes.Add(pf);

            Console.WriteLine("Pessoa Fisica cadastrada com sucesso!\n");
        }

        static void CadastrarPessoaJuridica()
        {
            Console.WriteLine("\n--- Cadastro de Pessoa Juridica ---");
            string nome = LerTexto("Razao Social: ");
            string endereco = LerTexto("Endereco: ");
            string cnpj = LerTexto("CNPJ: ");
            string ie = LerTexto("Inscricao Estadual: ");

            PessoaJuridica pj = new PessoaJuridica(nome, endereco, cnpj, ie);
            clientes.Add(pj);

            Console.WriteLine("Pessoa Juridica cadastrada com sucesso!\n");
        }

        static void ListarClientes()
        {
            Console.WriteLine("\n--- Lista de Clientes ---");

            if (clientes.Count == 0)
            {
                Console.WriteLine("Nenhum cliente cadastrado.\n");
                return;
            }

            // Estrutura de repeticao for
            for (int i = 0; i < clientes.Count; i++)
            {
                // POLIMORFISMO: ToString() e ObterDocumento() se comportam de forma
                // diferente dependendo do tipo real do objeto (PessoaFisica ou PessoaJuridica)
                Console.WriteLine($"{i + 1}. {clientes[i]}");
            }

            Console.WriteLine();
        }

        static void PagarImposto()
        {
            if (clientes.Count == 0)
            {
                Console.WriteLine("\nNenhum cliente cadastrado.\n");
                return;
            }

            ListarClientes();
            int indice = LerInteiro("Digite o numero do cliente: ") - 1;

            // operador logico || : indice invalido se for menor que 0 OU maior/igual ao total
            if (indice < 0 || indice >= clientes.Count)
            {
                Console.WriteLine("Cliente nao encontrado.\n");
                return;
            }

            float valorBase = LerFloat("Informe o valor sobre o qual o imposto sera calculado: ");

            // POLIMORFISMO em acao: cada tipo de cliente executa sua propria regra de calculo
            clientes[indice].Pagar_Imposto(valorBase);

            Console.WriteLine($"Imposto calculado! {clientes[indice]}\n");
        }

        static void BuscarCliente()
        {
            if (clientes.Count == 0)
            {
                Console.WriteLine("\nNenhum cliente cadastrado.\n");
                return;
            }

            string termo = LerTexto("\nDigite o nome (ou parte dele) para buscar: ").ToLower();
            bool encontrou = false;

            // Estrutura de repeticao foreach
            foreach (Cliente c in clientes)
            {
                if (c.Nome.ToLower().Contains(termo))
                {
                    Console.WriteLine(c);
                    encontrou = true;
                }
            }

            if (!encontrou)
                Console.WriteLine("Nenhum cliente encontrado com esse nome.");

            Console.WriteLine();
        }

        static void RemoverCliente()
        {
            if (clientes.Count == 0)
            {
                Console.WriteLine("\nNenhum cliente cadastrado.\n");
                return;
            }

            ListarClientes();
            int indice = LerInteiro("Digite o numero do cliente que deseja remover: ") - 1;

            if (indice < 0 || indice >= clientes.Count)
            {
                Console.WriteLine("Cliente nao encontrado.\n");
                return;
            }

            Console.WriteLine($"Cliente '{clientes[indice].Nome}' removido.\n");
            clientes.RemoveAt(indice);
        }
    }
}
