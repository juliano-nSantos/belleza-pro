using BellezaPro.Domain.Entities.Base;

namespace BellezaPro.Domain.Entities
{
    public class AgendaHorario : BaseEntity
    {
        public AgendaHorario(int profissionalId, int diaSemanaId, TimeSpan horarioInicio, TimeSpan horarioFim)
        {
            ProfissionalId = profissionalId;
            DiaSemanaId = diaSemanaId;
            HorarioInicio = horarioInicio;
            HorarioFim = horarioFim;
        }

        public int ProfissionalId { get; private set; }
        public int DiaSemanaId { get; private set; }
        public TimeSpan HorarioInicio { get; private set; }
        public TimeSpan HorarioFim { get; private set; }

        public Profissional Profissional { get; private set; }
        public DiaSemana DiaSemana { get; private set; }

        public void SetProfissionalId(int profissionalId)
            => ProfissionalId = profissionalId;

        public void SetDiaSemanaId(int diaSemanaId)
            => DiaSemanaId = diaSemanaId;

        public void SetHorarioInicio(TimeSpan horarioInicio)
            => HorarioInicio = horarioInicio;

        public void SetHorarioFim(TimeSpan horarioFim)
            => HorarioFim = horarioFim;
    }
}
