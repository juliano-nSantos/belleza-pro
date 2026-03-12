using BellezaPro.Domain.Entities.Base;

namespace BellezaPro.Domain.Entities
{
    public class Usuario : BaseEntity
    {
        public Usuario() { }

        public Usuario(string nome, string email, int salaoId, int? unidadeId, string senha, int perfilId)
        {
            SalaoId = salaoId;
            UnidadeId = unidadeId;
            Nome = nome;
            NomeCurto = nome.Split(' ')[0];
            Email = email;    
            Senha = senha;
            PerfilId = perfilId;
        }

        public int SalaoId { get; private set; }
        public int? UnidadeId { get; private set; }
        public string NomeCurto { get; private set; }
        public string Nome { get; private set; }
        public string Email { get; private set; }
        public string Senha { get; private set; }
        public int PerfilId { get; private set; }

        public Salao Salao { get; private set; }
        public Unidade Unidade { get; private set; }
        public Perfil Perfil { get; private set; }

        public void SetSalaoId(int salaoId)
            => SalaoId = salaoId;
        
        public void SetUnidadeId(int? unidadeId)
            => UnidadeId = unidadeId; 

        public void SetNome(string nome)
        {
            Nome = nome;
            NomeCurto = nome.Split(' ')[0];
        }

        public void SetEmail(string email)
            => Email = email;

        public void SetSenha(string senha)
            => Senha = senha;

        public void SetPerfilId(int perfilId)
            => PerfilId = perfilId;
    }
}
