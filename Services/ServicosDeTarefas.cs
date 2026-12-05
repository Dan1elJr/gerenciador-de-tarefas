using System.ComponentModel.DataAnnotations;
using GerenciadorDeTarefas.Models;
using GerenciadorDeTarefas.Repositories.Interfaces;

namespace GerenciadorDeTarefas.Services;

public class ServicosDeTarefas
{
    private readonly IRepositorioDeTarefas _repositorioDeTarefas;

    public ServicosDeTarefas(IRepositorioDeTarefas repositorioDeTarefas){
        _repositorioDeTarefas = repositorioDeTarefas;
    }

    public Task<IReadOnlyList<Tarefa>> ListarTarefas(CancellationToken cancellationToken = default){
        return _repositorioDeTarefas.ListarTarefas(cancellationToken);
    }

    public Task<Tarefa?> BuscarTarefaPorId(int id, CancellationToken cancellationToken = default){
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        return _repositorioDeTarefas.BuscarTarefaPorId(id, cancellationToken);
    }

    public Task<Tarefa> AdicionarTarefa(Tarefa tarefa, CancellationToken cancellationToken = default){
        ArgumentNullException.ThrowIfNull(tarefa);

        var novaTarefa = new Tarefa
        {
            Titulo = tarefa.Titulo,
            Descricao = tarefa.Descricao
        };

        Validator.ValidateObject(novaTarefa, new ValidationContext(novaTarefa), validateAllProperties: true);
        return _repositorioDeTarefas.AdicionarTarefa(novaTarefa, cancellationToken);
    }

    public Task<bool> AtualizarTarefa(Tarefa tarefa, CancellationToken cancellationToken = default){
        ArgumentNullException.ThrowIfNull(tarefa);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tarefa.Id);

        Validator.ValidateObject(tarefa, new ValidationContext(tarefa), validateAllProperties: true);

        if (!Enum.IsDefined(tarefa.Status))
        {
            throw new ValidationException("O status da tarefa é inválido.");
        }

        return _repositorioDeTarefas.AtualizarTarefa(tarefa, cancellationToken);
    }

    public Task<bool> AtualizarStatusTarefa(
        Tarefa tarefa, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tarefa);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tarefa.Id);

        if (!Enum.IsDefined(tarefa.Status))
        {
            throw new ValidationException("O status da tarefa é inválido.");
        }

        return _repositorioDeTarefas.AtualizarStatusTarefa(tarefa, cancellationToken);
    }

    public Task<bool> ExcluirTarefa(int id, CancellationToken cancellationToken = default){
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        return _repositorioDeTarefas.ExcluirTarefa(id, cancellationToken);
    }
}
