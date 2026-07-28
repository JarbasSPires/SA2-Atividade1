using System;

namespace SistemaControleClientes.Models
{
    /// <summary>
    /// Classe abstrata que representa o conceito geral de "Cliente".
    /// ABSTRACAO: define os dados e comportamentos comuns a qualquer cliente,
    /// sem se preocupar com os detalhes especificos de Pessoa Fisica ou Juridica.
    /// Nao pode ser instanciada diretamente (abstract).
    /// </summary>
    public abstract class Cliente
    {
        // ENCAPSULAMENTO: campos privados/protegidos, acesso controlado por propriedades
        private string nome;
        private string endereco;

        // Campos protegidos (equivalentes ao "#" do diagrama UML):
        // visiveis apenas para esta classe e para as subclasses
        protected float valor;
        protected float valorImposto;
        protected float total;

        public string Nome
        {
            get => nome;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("O nome nao pode ser vazio.");
                nome = value;
            }
        }

        public string Endereco
        {
            get => endereco;
            set => endereco = value;
        }

        // Propriedades somente leitura para expor os campos protegidos calculados
        public float Valor => valor;
        public float ValorImposto => valorImposto;
        public float Total => total;

        protected Cliente(string nome, string endereco)
        {
            Nome = nome;
            Endereco = endereco;
        }

        /// <summary>
        /// Calcula e "paga" o imposto sobre um valor informado.
        /// Metodo virtual: Pessoa Fisica herda esta implementacao sem alteracoes
        /// (HERANCA) e Pessoa Juridica a sobrescreve com sua propria regra
        /// (POLIMORFISMO).
        /// </summary>
        /// <param name="v">Valor base sobre o qual o imposto sera calculado.</param>
        public virtual void Pagar_Imposto(float v)
        {
            valor = v;

            // Regra padrao (usada por Pessoa Fisica): aliquota fixa de 15%
            const float aliquotaPadrao = 0.15f;

            valorImposto = valor * aliquotaPadrao;
            total = valor - valorImposto;
        }

        /// <summary>
        /// Metodo abstrato: obriga toda subclasse concreta a informar
        /// seu proprio documento de identificacao (CPF ou CNPJ).
        /// Mais um exemplo de ABSTRACAO e de contrato polimorfico.
        /// </summary>
        public abstract string ObterDocumento();

        public override string ToString()
        {
            return $"Nome: {Nome} | Endereco: {Endereco} | {ObterDocumento()} | " +
                   $"Valor: {Valor:F2} | Imposto: {ValorImposto:F2} | Total apos imposto: {Total:F2}";
        }
    }
}
