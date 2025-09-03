using System;
using Volo.Abp.EventBus;

namespace Educbank.School.Turmas.Events;

[EventName("Educbank.School.TurmaCriada")]
public class TurmaCriadaEvent
{
    public Guid TurmaId { get; set; }
    public string Nome { get; set; }

    public TurmaCriadaEvent(Guid turmaId, string nome)
    {
        TurmaId = turmaId;
        Nome = nome;
    }
}