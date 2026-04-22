using System.Data;
using GerenciadorUsuarioApi.servicos.interfaces;
using GerenciadorUsuarioApi.servicos;
using Npgsql;
using GerenciadorUsuarioApi.Rotas;
var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IDbConnection>(new NpgsqlConnection(builder.Configuration
.GetConnectionString("ConexaoPostgres")));
builder.Services.AddScoped<IDadosUsuarios, DadosUsuarios>();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();



app.MapRotasDadosUsuario();
app.MapGet("/ping", () => "pong");

 
app.Run();


