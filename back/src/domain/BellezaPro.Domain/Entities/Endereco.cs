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

        public string Logradouro { get; set; }
        public string? Numero { get; set; }
        public string? Complemento { get; set; }
        public string Bairro { get; set; }
        public string Cidade { get; set; }
        public string UF { get; set; }        
        public string Cep { get; set; }        

        public void SetLogradouro(string logradouro)
        {
            Logradouro = logradouro;
        }

        public void SetNumero(string? numero)
        {
            Numero = numero;
        }

        public void SetComplemento(string? complemento)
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
