namespace SistemaControleClientes.Models
{
    /// <summary>
    /// Pessoa Juridica: HERDA de Cliente (HERANCA) e SOBRESCREVE
    /// Pagar_Imposto com uma regra propria de aliquota progressiva
    /// (POLIMORFISMO em acao).
    /// </summary>
    public class PessoaJuridica : Cliente
    {
        // ENCAPSULAMENTO: campos privados com acesso via propriedades
        private string cnpj;
        private string ie;

        public string Cnpj
        {
            get => cnpj;
            set => cnpj = value;
        }

        public string Ie
        {
            get => ie;
            set => ie = value;
        }

        public PessoaJuridica(string nome, string endereco, string cnpj, string ie)
            : base(nome, endereco)
        {
            Cnpj = cnpj;
            Ie = ie;
        }

        public override string ObterDocumento() => $"CNPJ: {Cnpj} (IE: {Ie})";

        /// <summary>
        /// POLIMORFISMO: mesma assinatura da classe base, comportamento diferente.
        /// Usa uma tabela de aliquotas progressivas conforme o valor faturado.
        /// </summary>
        public override void Pagar_Imposto(float v)
        {
            valor = v;
            float aliquota;

            // Estrutura condicional (if / else if / else) + operadores relacionais e logicos
            if (valor <= 10000f)
            {
                aliquota = 0.10f;
            }
            else if (valor > 10000f && valor <= 50000f)
            {
                aliquota = 0.15f;
            }
            else
            {
                aliquota = 0.20f;
            }

            valorImposto = valor * aliquota;
            total = valor - valorImposto;
        }
    }
}
