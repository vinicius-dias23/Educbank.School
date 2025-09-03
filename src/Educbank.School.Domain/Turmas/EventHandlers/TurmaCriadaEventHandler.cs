using System.Threading.Tasks;
using Educbank.School.Turmas.Events;
using Microsoft.Extensions.Logging;
using Volo.Abp.EventBus;

namespace Educbank.School.Turmas;

public class TurmaCriadaEventHandler : ILocalEventHandler<TurmaCriadaEvent>
{
    private readonly ILogger<TurmaCriadaEventHandler> _logger;

    public TurmaCriadaEventHandler(ILogger<TurmaCriadaEventHandler> logger)
    {
        _logger = logger;
    }

    public Task HandleEventAsync(TurmaCriadaEvent eventData)
    {
        _logger.LogInformation("Turma criada: {TurmaId} - {Nome}", eventData.TurmaId, eventData.Nome);
        return Task.CompletedTask;
    }
}