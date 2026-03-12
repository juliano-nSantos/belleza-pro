namespace BellezaPro.Domain.Entities.Base
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public bool Ativo { get; set; } = true;
        public DateTime CriadoEm { get; set; } = DateTime.Now;
        public DateTime? AtualizadoEm { get; set; }
        public bool? Deletado { get; set; }
        public DateTime? DeletadoEm { get; set; }

        public void SetAtivo(bool ativo)
        {
            Ativo = ativo;
        }

        public void SetAtualizadoEm(DateTime atualizadoEm)
        {
            AtualizadoEm = atualizadoEm;
        }

        public void SetDeletado(bool deletado)
        {
            Deletado = deletado;
        }

        public void SetDeletadoEm(DateTime deletadoEm)
        {
            DeletadoEm = deletadoEm;
        }
    }
}
