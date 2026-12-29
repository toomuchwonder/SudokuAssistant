using Microsoft.EntityFrameworkCore;
using SudokuAssistant.Data.Models;
using SudokuAssistant.Logic.Interfaces;
using SudokuAssistant.Logic.Services;
using SudokuAssistant.Server.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<ISudokuService, SudokuService>();
builder.Services.AddScoped<ISudokuSolver, SudokuSolver>();
builder.Services.AddScoped<ISudokuVerifier, SudokuVerifier>();
builder.Services.AddScoped<ISudokuPersistence, SudokuPersistence>();

builder.Services.AddDbContext<SudokuDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

app.UseDefaultFiles();
app.MapStaticAssets();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
