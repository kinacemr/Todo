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

// ----------------- Logging -----------------
builder.Services.AddLogging();

// ----------------- Controllers -----------------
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

// ----------------- Swagger -----------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ----------------- FluentValidation -----------------
builder.Services.AddScoped<IValidator<DTOUpdateRequest>, TodoUpdateValidator>();
builder.Services.AddScoped<IValidator<DTOCreateRequest>, TodoCreateValidator>();

// ----------------- Database -----------------
builder.Services.AddDbContext<TodoDbContext>(options =>
{
    //string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=TodoDb;Integrated Security=True";
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// ----------------- Identity -----------------
builder.Services.AddIdentityApiEndpoints<AppUser>()
    .AddEntityFrameworkStores<TodoDbContext>()
    .AddDefaultTokenProviders()
    .AddSignInManager();

// ----------------- Authentication & Authorization -----------------
builder.Services.AddAuthentication(); // cookie-based by default
builder.Services.AddAuthorization(options =>
{
    // Require authentication for all endpoints by default
    //options.FallbackPolicy = options.DefaultPolicy;
});

// ----------------- Services & Repositories -----------------
builder.Services.AddScoped<ITodoRepository, TodoRepository>();
builder.Services.AddScoped<ITodoUserRepository, TodoUserRepository>();
builder.Services.AddScoped<ITodoService, TodoService>();
builder.Services.AddScoped<ITodoAppUserService, TodoAppUserService>();

// ----------------- Exception Handling -----------------
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// ----------------- Middleware -----------------
app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseMiddleware<IpMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

// ----------------- Swagger only in Development -----------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ----------------- Identity Endpoints -----------------
app.MapIdentityApi<AppUser>();

// ----------------- Controllers -----------------
app.MapControllers();

app.Run();
