using BellezaPro.Domain.Entities.Base;

namespace BellezaPro.Domain.Entities
{
    public class Agendamento : BaseEntity
    {
        public Agendamento(int salaoId, int unidadeId, int clienteId, int profissionalId, int servicoId, TimeSpan horaInicio, 
            TimeSpan horaFim, decimal valor, string? observacao)
        {
            SalaoId = salaoId;
            UnidadeId = unidadeId;
            ClienteId = clienteId;
            ProfissionalId = profissionalId;
            ServicoId = servicoId;
            HoraInicio = horaInicio;
            HoraFim = horaFim;
            Valor = valor;
            Observacao = observacao;
        }

        public int SalaoId { get; private set; }
        public int UnidadeId { get; private set; }
        public int ClienteId { get; private set; }
        public int ProfissionalId { get; private set; }
        public int ServicoId { get; private set; }
        public TimeSpan HoraInicio { get; private set; }
        public TimeSpan HoraFim { get; private set; }
        public decimal Valor { get; private set; }
        public StatusAgenda StatusAgenda { get; private set; }
        public Origem Origem { get; private set; }
        public string? Observacao { get; private set; }

        public void SetSalaoId(int salaoId)
            => SalaoId = salaoId;

        public void SetUnidadeId(int unidadeId)
            => UnidadeId = unidadeId;

        public void SetClienteId(int clienteId)
            => ClienteId = clienteId;

        public void SetProfissionalId(int profissionalId)
            => ProfissionalId = profissionalId;

        public void SetServiceId(int serviceId)
            => ServicoId = serviceId;

        public void SetHoraInicio(TimeSpan horaInicio)
            => HoraInicio = horaInicio;

        public void SetHoraFim(TimeSpan horaFim)
            => HoraFim = horaFim;

        public void SetValor(decimal valor)
            => Valor = valor;

        public void SetStatusAgenda(StatusAgenda statusAgenda)
            => StatusAgenda = statusAgenda;

        public void SetOrigem(Origem origem)
            => Origem = origem;

        public void SetObservacao(string? observacao)
            => Observacao = observacao;
    }
}
