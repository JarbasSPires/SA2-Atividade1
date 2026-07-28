namespace SistemaControleClientes.Models
{
    /// <summary>
    /// Pessoa Fisica: HERDA de Cliente (HERANCA).
    /// Nao sobrescreve Pagar_Imposto, ou seja, usa a implementacao
    /// herdada da classe base (aliquota fixa de 15%).
    /// </summary>
    public class PessoaFisica : Cliente
    {
        // ENCAPSULAMENTO: campos privados com acesso via propriedades
        private string cpf;
        private string rg;

        public string Cpf
        {
            get => cpf;
            set => cpf = value;
        }

        public string Rg
        {
            get => rg;
            set => rg = value;
        }

        public PessoaFisica(string nome, string endereco, string cpf, string rg)
            : base(nome, endereco)
        {
            Cpf = cpf;
            Rg = rg;
        }

        public override string ObterDocumento() => $"CPF: {Cpf} (RG: {Rg})";
    }
}
