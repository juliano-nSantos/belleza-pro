using System.ComponentModel.DataAnnotations;
using BellezaPro.Domain.Entities.Base;

namespace BellezaPro.Domain.Entities
{
    public class DiaSemana : BaseEntity
    {
        public DiaSemana(string nome)
        {
            Nome = nome;
        }

        public string Nome { get; private set; }

        public void SetNome(string nome)
            => Nome = nome;
    }
}
