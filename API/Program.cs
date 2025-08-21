using API.Middlewares;
using BusinessLayer.DTOs.Create;
using BusinessLayer.DTOs.Update;
using BusinessLayer.Services;
using BusinessLayer.Validators;
using DataLayer.Contexts;
using DataLayer.Repositories;
using Domain;
using Domain.Entity;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text.Encodings.Web;
using System.Text.Unicode;


var builder = WebApplication.CreateBuilder(args);

// Logging
builder.Services.AddLogging();

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Encoder =
            JavaScriptEncoder.Create(new UnicodeRange[]
            {
                UnicodeRanges.Latin1Supplement,
                UnicodeRanges.LatinExtendedA
            });
    });

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// FluentValidation registration
builder.Services.AddScoped<IValidator<DTOUpdateRequest>, TodoUpdateValidator>();
builder.Services.AddScoped<IValidator<DTOCreateRequest>, TodoCreateValidator>();

// Database
builder.Services.AddDbContext<TodoDbContext>(options =>
{
    string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=TodoDb;Integrated Security=True";
    options.UseSqlServer(connectionString);
});

//builder.Services.AddIdentityApiEndpoints<AppUser>(options =>
//{
//    //options.User.RequireUniqueEmail = false;
//});


builder.Services.AddIdentityApiEndpoints<AppUser>()
                .AddEntityFrameworkStores<TodoDbContext>()
                .AddDefaultTokenProviders()
                .AddSignInManager();
                

// Services & Repositories
builder.Services.AddScoped<ITodoRepository, TodoRepository>();
builder.Services.AddScoped<ITodoUserRepository, TodoUserRepository>();
builder.Services.AddScoped<ITodoService, TodoService>();
builder.Services.AddScoped<ITodoAppUserService, TodoAppUserService>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
var app = builder.Build();

// Middleware
//app.UseExceptionHandler(options =>
//{
//    options.Run(async context =>
//    {
//        var feature = context.Features.Get<IExceptionHandlerFeature>();
//        if (feature?.Error != null)
//        {
//            var handler = context.RequestServices.GetRequiredService<GlobalExceptionHandler>();
//            await handler.TryHandleAsync(context, feature.Error, CancellationToken.None);
//        }
//    });
//});

app.MapIdentityApi<AppUser>();


app.UseExceptionHandler();

app.UseHttpsRedirection();
app.UseMiddleware<IpMiddleware>();
app.UseAuthorization();

// Swagger only in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
