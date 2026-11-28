using Microsoft.EntityFrameworkCore;
using Planner.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PlannerDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Planner")));

var app = builder.Build();

app.MapGet("/", () => "tu mensaje");

app.Run();