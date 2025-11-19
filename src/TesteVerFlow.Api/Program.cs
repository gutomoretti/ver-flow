using Microsoft.AspNetCore.Mvc;
using TesteVerFlow.Application.Contracts.Requests;
using TesteVerFlow.Application.DependencyInjection;
using TesteVerFlow.Application.Services.Interfaces;
using TesteVerFlow.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure()
    .AddEndpointsApiExplorer()
    .AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/api/lancamentos", async ([FromBody] CreateEntryRequest request, ICashFlowEntryAppService service, CancellationToken ct) =>
{
    try
    {
        var result = await service.RegisterAsync(request, ct);
        return Results.Created($"/api/lancamentos/{result.Id}", result);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { erro = ex.Message });
    }
})
.WithName("RegistrarLancamento")
.WithOpenApi()
.Produces(StatusCodes.Status201Created)
.Produces(StatusCodes.Status400BadRequest);

app.MapGet("/api/lancamentos", async ([FromQuery] DateOnly? date, ICashFlowEntryAppService service, CancellationToken ct) =>
{
    if (date.HasValue)
    {
        var filtered = await service.GetByDateAsync(date.Value, ct);
        return Results.Ok(filtered);
    }

    var all = await service.GetAllAsync(ct);
    return Results.Ok(all);
})
.WithName("ListarLancamentos")
.WithOpenApi()
.Produces(StatusCodes.Status200OK);

app.MapGet("/api/consolidados", async (IDailyConsolidatedAppService service, CancellationToken ct) =>
{
    var result = await service.GetAllAsync(ct);
    return Results.Ok(result);
})
.WithName("ConsultarConsolidado")
.WithOpenApi()
.Produces(StatusCodes.Status200OK);

app.MapGet("/api/consolidados/{date}", async (DateOnly date, IDailyConsolidatedAppService service, CancellationToken ct) =>
{
    var result = await service.GetByDateAsync(date, ct);
    return result is null ? Results.NotFound() : Results.Ok(result);
})
.WithName("ConsultarConsolidadoPorData")
.WithOpenApi()
.Produces(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound);

app.Run();
