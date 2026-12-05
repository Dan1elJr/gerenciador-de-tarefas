using GerenciadorDeTarefas.Data;
using GerenciadorDeTarefas.Repositories;
using GerenciadorDeTarefas.Repositories.Interfaces;
using GerenciadorDeTarefas.Services;
using Microsoft.EntityFrameworkCore;

// Cria construtor da aplicação
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

// Configura o banco de dados e os serviços
var connectionString = builder.Configuration.GetConnectionString("SQLite")
    ?? throw new InvalidOperationException("Conexão SQLite não configurada.");

builder.Services.AddDbContext<TarefasContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<IRepositorioDeTarefas, RepositorioDeTarefas>();
builder.Services.AddScoped<ServicosDeTarefas>();

//Monta a aplicação
var app = builder.Build();

await using (var escopo = app.Services.CreateAsyncScope())
{
    var contexto = escopo.ServiceProvider.GetRequiredService<TarefasContext>();
    await contexto.Database.EnsureCreatedAsync();
}

//Configura o pipeline de requisições HTTP
//app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

// Inicia a aplicação
app.Run();


