// Cria construtor da aplicação
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();


//Monta a aplicação
var app = builder.Build();

//Configura o pipeline de requisições HTTP
//app.UseHttpsRedirection();

app.MapControllers();

// Inicia a aplicação
app.Run();


