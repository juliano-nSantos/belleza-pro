using BellezaPro.Domain.Entities.Base;

namespace BellezaPro.Domain.Entities
{
    public class Salao : BaseEntity
    {
        public Salao(){}

        public Salao(string nome, string nomeFantasia, string cnpj, string email, string telefone)
        {
            Nome = nome;
            NomeFantasia = nomeFantasia;
            Cnpj = cnpj;
            Email = email;
            Telefone = telefone;
        }

        public string Nome { get;  set; }
        public string NomeFantasia { get; set; }
        public string Cnpj { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }

        public void SetNome(string nome)
            => Nome = nome;

        public void SetNomeFantasia(string nomeFantasia)
            => NomeFantasia = nomeFantasia;        

        public void SetEmail(string email)
            => Email = email;

        public void SetTelefone(string telefone)
            => Telefone = telefone;
    }
}
