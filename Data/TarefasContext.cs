using GerenciadorDeTarefas.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDeTarefas.Data;

//Criando o Contexto de EFCore
public class TarefasContext : DbContext {
    public TarefasContext(DbContextOptions<TarefasContext> options) : base(options){
    }

    public DbSet<Tarefa> Tarefas => Set<Tarefa>();

    protected override void OnModelCreating(ModelBuilder modelBuilder){
        modelBuilder.Entity<Tarefa>()
            .Property(tarefa => tarefa.DataCriacao)
            .HasConversion(
                data => data.Kind == DateTimeKind.Local ? data.ToUniversalTime() : data,
                data => DateTime.SpecifyKind(data, DateTimeKind.Utc));
    }
}
