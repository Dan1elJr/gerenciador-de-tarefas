using System;
using GerenciadorDeTarefas.Models;

namespace GerenciadorDeTarefas.Repositories.Interfaces;

public interface IRepositorioDeTarefas
{
 Task<IReadOnlyList<Tarefa>> ListarTarefas(
        CancellationToken cancellationToken = default);

    Task<Tarefa?> BuscarTarefaPorId(
        int id, CancellationToken cancellationToken = default);

    Task<Tarefa> AdicionarTarefa(
        Tarefa tarefa, CancellationToken cancellationToken = default);

    Task<bool> AtualizarTarefa(
        Tarefa tarefa, CancellationToken cancellationToken = default);

    Task<bool> AtualizarStatusTarefa(
        Tarefa tarefa, CancellationToken cancellationToken = default);
    Task<bool> ExcluirTarefa(
        int id, CancellationToken cancellationToken = default);
}

