using System;
using GerenciadorDeTarefas.Models.Enum;

namespace GerenciadorDeTarefas.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("tarefa")]
public class Tarefa
{
    private int _id;
    private string _titulo;
    private string _descricao;
    private DateTime _dataCriacao;
    private StatusTarefa _status;

    public Tarefa()
    {
        _titulo = string.Empty;
        _descricao = string.Empty;
        _dataCriacao = DateTime.UtcNow;
        _status = StatusTarefa.Pendente;
    }


    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    [Required]
    [MaxLength(150)]
    [Column("titulo")]
    public string Titulo
    {
        get { return _titulo; }
        set { _titulo = value; }
    }

    [Required]
    [MaxLength(500)]
    [Column("descricao")]
    public string Descricao
    {
        get { return _descricao; }
        set { _descricao = value; }
    }

    [Column("data_criacao")]
    public DateTime DataCriacao
    {
        get { return _dataCriacao; }
        set { _dataCriacao = value; }
    }

    [Column("status")]
    public StatusTarefa Status
    {
        get { return _status; }
        set { _status = value; }
    }
}