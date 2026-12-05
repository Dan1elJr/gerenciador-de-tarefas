using GerenciadorDeTarefas.Data;
using GerenciadorDeTarefas.Models;
using GerenciadorDeTarefas.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDeTarefas.Repositories;

public class RepositorioDeTarefas : IRepositorioDeTarefas
{
    private readonly TarefasContext _bancoDeDados;

    public RepositorioDeTarefas(TarefasContext bancoDeDados)
    {
        _bancoDeDados = bancoDeDados;
    }

        public async Task<IReadOnlyList<Tarefa>> ListarTarefas(CancellationToken cancellationToken = default)
    {
        return await _bancoDeDados.Tarefas
            .AsNoTracking()
            .OrderBy(tarefa => tarefa.Id)
            .ToListAsync(cancellationToken);
    }
    public Task<Tarefa?> BuscarTarefaPorId(int id, CancellationToken cancellationToken = default)
    {
        
        return _bancoDeDados.Tarefas
            .AsNoTracking()
            .SingleOrDefaultAsync(tarefa => tarefa.Id == id, cancellationToken);
    }

    public async Task<Tarefa> AdicionarTarefa(Tarefa tarefa, CancellationToken cancellationToken = default)
    {
        var entrada = _bancoDeDados.Tarefas.Add(tarefa);

        try
        {
            await _bancoDeDados.SaveChangesAsync(cancellationToken);
            return tarefa;
        }
        finally
        {
            entrada.State = EntityState.Detached;
        }
    }

    public async Task<bool> AtualizarTarefa(Tarefa tarefa, CancellationToken cancellationToken = default)
    {
        var linhasAfetadas = await _bancoDeDados.Tarefas
            .Where(item => item.Id == tarefa.Id)
            .ExecuteUpdateAsync(campos => campos
                .SetProperty(item => item.Titulo, tarefa.Titulo)
                .SetProperty(item => item.Descricao, tarefa.Descricao)
                .SetProperty(item => item.Status, tarefa.Status), cancellationToken);

        return linhasAfetadas > 0;
    }


    public async Task<bool> ExcluirTarefa(int id, CancellationToken cancellationToken = default)
    {
        var linhasAfetadas = await _bancoDeDados.Tarefas
            .Where(tarefa => tarefa.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        return linhasAfetadas > 0;
    }

    public async Task<bool> AtualizarStatusTarefa(
    Tarefa tarefa, CancellationToken cancellationToken = default){
        
    ArgumentNullException.ThrowIfNull(tarefa);
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tarefa.Id);

    if (!Enum.IsDefined(tarefa.Status))
    {
        throw new ArgumentOutOfRangeException(
            nameof(tarefa), tarefa.Status, "O status da tarefa é inválido.");
    }

    var linhasAfetadas = await _bancoDeDados.Tarefas
        .Where(item => item.Id == tarefa.Id)
        .ExecuteUpdateAsync(
            campos => campos.SetProperty(item => item.Status, tarefa.Status),
            cancellationToken);

    return linhasAfetadas > 0;
}
    
}
