using System.Text.Json.Serialization;

namespace GerenciadorDeTarefas.Models.Enum;

[JsonConverter(typeof(JsonStringEnumConverter<StatusTarefa>))]
public enum StatusTarefa
{
    Pendente,
    EmAndamento,
    Concluida
}
