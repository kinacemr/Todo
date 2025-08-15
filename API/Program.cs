using BusinessLayer.DTOs.Create;
using BusinessLayer.DTOs.Update;
using BusinessLayer.Services;
using BusinessLayer.Validators;
using DataLayer.Contexts;
using DataLayer.Repositories;
using Domain;
using Domain.Entity;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IValidator<DTOUpdateRequest>, TodoCerateValidator>();
builder.Services.AddScoped<IValidator<DTOCreateRequest>, TodoCreateValidator>();


builder.Services.AddDbContext<TodoDbContext>(options =>
{
    //var connectionString = builder.Configuration.GetSection(ConnectionStringOptions.Key).Get<ConnectionStringOptions>();
    string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=TodoDb;Integrated Security=True";

    options.UseSqlServer(connectionString, sqlServerOptionsAction =>
    {
        //sqlServerOptionsAction.MigrationsAssembly(typeof(RepositoryAssembly).Assembly.FullName);
    });
});

builder.Services.AddScoped<ITodoRepository, TodoRepository>();
builder.Services.AddScoped<ITodoService, TodoService>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
