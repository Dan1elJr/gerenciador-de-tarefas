using System.ComponentModel.DataAnnotations;
using GerenciadorDeTarefas.Models;
using GerenciadorDeTarefas.Models.Enum;
using GerenciadorDeTarefas.Services;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorDeTarefas.Controllers;

[ApiController]
[Route("api/tarefas")]
public class ControladorDeTarefas : ControllerBase
{
    private readonly ServicosDeTarefas _servicosDeTarefas;

    public ControladorDeTarefas(ServicosDeTarefas servicosDeTarefas){
        _servicosDeTarefas = servicosDeTarefas;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Tarefa>>> ListarTarefas(CancellationToken cancellationToken){
        var tarefas = await _servicosDeTarefas.ListarTarefas(cancellationToken);
        return Ok(tarefas);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Tarefa>> BuscarTarefaPorId(
        [Range(1, int.MaxValue)] int id, CancellationToken cancellationToken){
        var tarefa = await _servicosDeTarefas.BuscarTarefaPorId(id, cancellationToken);
        return tarefa is null ? NotFound() : Ok(tarefa);
    }

    [HttpPost]
    public async Task<ActionResult<Tarefa>> AdicionarTarefa(
        [FromBody] Tarefa tarefa, CancellationToken cancellationToken){
        var tarefaCriada = await _servicosDeTarefas.AdicionarTarefa(tarefa, cancellationToken);
        return CreatedAtAction(nameof(BuscarTarefaPorId), new { id = tarefaCriada.Id }, tarefaCriada);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> AtualizarTarefa(
        [Range(1, int.MaxValue)] int id, [FromBody] Tarefa tarefa, CancellationToken cancellationToken){
        if (tarefa.Id != 0 && tarefa.Id != id){
            ModelState.AddModelError(nameof(Tarefa.Id), "O ID do corpo deve corresponder ao ID da rota.");
            return ValidationProblem(ModelState);
        }

        tarefa.Id = id;
        try{ // Tenta atualizar a tarefa usando o serviço
            var atualizada = await _servicosDeTarefas.AtualizarTarefa(tarefa, cancellationToken);
            return atualizada ? NoContent() : NotFound();
        }
        catch (ValidationException excecao){ // Captura exceções de validação e adiciona ao ModelState
            ModelState.AddModelError(string.Empty, excecao.Message);
            return ValidationProblem(ModelState);
        }
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> AtualizarStatusTarefa(
        [Range(1, int.MaxValue)] int id,
        [FromBody] AtualizacaoStatusTarefa atualizacao,
        CancellationToken cancellationToken){
        var tarefa = new Tarefa { Id = id, Status = atualizacao.Status };

        try{ // Tenta atualizar o status da tarefa usando o serviço
            var atualizada = await _servicosDeTarefas.AtualizarStatusTarefa(tarefa, cancellationToken);
            return atualizada ? NoContent() : NotFound();
        }
        catch (ValidationException excecao)
        {
            ModelState.AddModelError(nameof(AtualizacaoStatusTarefa.Status), excecao.Message);
            return ValidationProblem(ModelState);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> ExcluirTarefa(
        [Range(1, int.MaxValue)] int id, CancellationToken cancellationToken){
        var excluida = await _servicosDeTarefas.ExcluirTarefa(id, cancellationToken);
        return excluida ? NoContent() : NotFound();
    }

    public sealed class AtualizacaoStatusTarefa
    {
        public required StatusTarefa Status { get; init; }
    }
}
