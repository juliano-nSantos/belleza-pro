using BellezaPro.Domain.Entities.Base;

namespace BellezaPro.Domain.Entities
{
    public class Endereco : BaseEntity
    {
        public Endereco() { }

        public Endereco(string logradouro, string? numero, string? complemento, string bairro, string cidade, string uf, string cep)
        {
            Logradouro = logradouro;
            Numero = numero;
            Complemento = complemento;
            Bairro = bairro;
            Cidade = cidade;
            UF = uf;            
            Cep = cep;
        }

        public string Logradouro { get; private set; }
        public string? Numero { get; private set; }
        public string? Complemento { get; private set; }
        public string Bairro { get; private set; }
        public string Cidade { get; private set; }
        public string UF { get; private set; }        
        public string Cep { get; private set; }        

        public void SetLogradouro(string logradouro)
        {
            Logradouro = logradouro;
        }

        public void SetNumero(string numero)
        {
            Numero = numero;
        }

        public void SetComplemento(string complemento)
        {
            Complemento = complemento;
        }

        public void SetBairro(string bairro)
        {
            Bairro = bairro;
        }

        public void SetCidade(string cidade)
        {
            Cidade = cidade;
        }

        public void SetUf(string uf)
        {
            UF = uf;
        }        

        public void SetCep(string cep)
        {
            Cep = cep;
        }
    }
}
