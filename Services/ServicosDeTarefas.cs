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
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id); // Valida se o ID é negativo ou zero
        return _repositorioDeTarefas.BuscarTarefaPorId(id, cancellationToken); // Chama o método do repositório para buscar a tarefa pelo ID
    }

    public Task<Tarefa> AdicionarTarefa(Tarefa tarefa, CancellationToken cancellationToken = default){
        ArgumentNullException.ThrowIfNull(tarefa);

        var novaTarefa = new Tarefa { // Cria uma nova instância de Tarefa com os dados fornecidos
            Titulo = tarefa.Titulo,
            Descricao = tarefa.Descricao
        };

        Validator.ValidateObject(novaTarefa, new ValidationContext(novaTarefa), validateAllProperties: true); // Valida a nova tarefa usando Data Annotations
        return _repositorioDeTarefas.AdicionarTarefa(novaTarefa, cancellationToken);
    }

    public Task<bool> AtualizarTarefa(Tarefa tarefa, CancellationToken cancellationToken = default){
        ArgumentNullException.ThrowIfNull(tarefa); // Valida se a tarefa é nula
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tarefa.Id); // Valida se o ID da tarefa é negativo ou zero

        Validator.ValidateObject(tarefa, new ValidationContext(tarefa), validateAllProperties: true); // Valida a tarefa usando Data Annotations

        if (!Enum.IsDefined(tarefa.Status)){
            throw new ValidationException("O status da tarefa é inválido.");
        }

        return _repositorioDeTarefas.AtualizarTarefa(tarefa, cancellationToken);
    }

    public Task<bool> AtualizarStatusTarefa(
        Tarefa tarefa, CancellationToken cancellationToken = default){
        ArgumentNullException.ThrowIfNull(tarefa); // Valida se a tarefa é nula
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tarefa.Id); // Valida se o ID da tarefa é negativo ou zero

        if (!Enum.IsDefined(tarefa.Status)){
            throw new ValidationException("O status da tarefa é inválido.");
        }

        return _repositorioDeTarefas.AtualizarStatusTarefa(tarefa, cancellationToken);
    }

    public Task<bool> ExcluirTarefa(int id, CancellationToken cancellationToken = default){
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id); // Valida se o ID da tarefa é negativo ou zero
        return _repositorioDeTarefas.ExcluirTarefa(id, cancellationToken); 
    }
}
