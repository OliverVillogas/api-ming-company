using MingCompanyAPI.Contexts.Operations.Application.CommandServices;
using MingCompanyAPI.Contexts.Operations.Application.QueryServices;
using MingCompanyAPI.Contexts.Operations.Domain.Repositories;
using MingCompanyAPI.Contexts.Operations.Domain.Services;
using MingCompanyAPI.Contexts.Operations.Infrastructure.Repositories;
using MingCompanyAPI.Contexts.Shared.Domain.Repositories;
using MingCompanyAPI.Contexts.Shared.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
// Dependency Injection 
builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));

builder.Services.AddSingleton<IOperationRepository, OperationRepository>();
builder.Services.AddScoped<IOperationCommandService, OperationCommandService>();
builder.Services.AddScoped<IOperationQueryService, OperationQueryService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) app.MapOpenApi();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();