using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDataContext>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AcessoTotal", policy =>
    {
        policy
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowAnyOrigin();
    });
});


var app = builder.Build();

app.MapGet("/", () => "COLOQUE O SEU NOME");





//ENDPOINTS DE CHAMADO
//GET: http://localhost:5000/api/chamado/listar
app.MapGet("/api/chamado/listar", ([FromServices] AppDataContext ctx) =>
{
    return Results.Ok(ctx.Chamados.ToList());
});









//POST: http://localhost:5000/api/chamado/cadastrar
app.MapPost("/api/chamado/cadastrar", ([FromServices] AppDataContext ctx, [FromBody] Chamado chamado) =>
{
    ctx.Chamados.Add(chamado);
    ctx.SaveChanges();
    return Results.Created("", chamado);
});




//PATCH: http://localhost:5000/api/chamado/alterar/{id}
app.MapPut("/api/chamado/alterar/{id}", ([FromServices] AppDataContext ctx, [FromRoute] int id) =>
{
    //Implementar a alteração do status do chamado
    Chamado? chamadoParaAlterar = ctx.Chamados.Find(id);
    if(chamadoParaAlterar is null)
    {
        return Results.NotFound("Livro não encontrado");
    }
    if(chamadoParaAlterar.Status == "Aberto")
    {
        chamadoParaAlterar.Status = "Em atendimento";
    }
    else
    {
        chamadoParaAlterar.Status = "Resolvido";
    }
    ctx.Chamados.Update(chamadoParaAlterar);
    ctx.SaveChanges();
    return Results.Ok(chamadoParaAlterar);
});

//GET: http://localhost:5000/api/chamado/naoresolvidos
app.MapGet("/api/chamado/naoresolvidos", ([FromServices] AppDataContext ctx) =>
{
    return Results.Ok(ctx.Chamados.ToList());
});

//GET: http://localhost:5000/api/chamado/resolvidos
app.MapGet("/api/chamado/resolvidos", ([FromServices] AppDataContext ctx) =>
{
    //Implementar a listagem dos chamados resolvidos
});

app.UseCors("AcessoTotal");
app.Run();
