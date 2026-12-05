// Cria construtor da aplicação
var builder = WebApplication.CreateBuilder(args);

//Monta a aplicação
var app = builder.Build();

//Configura o pipeline de requisições HTTP
app.UseHttpsRedirection();

// Inicia a aplicação
app.Run();


