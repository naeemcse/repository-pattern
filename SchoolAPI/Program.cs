using Microsoft.EntityFrameworkCore;
using SchoolAPI;
using SchoolAPI.Repository;

var builder = WebApplication.CreateBuilder(args);

// Register ApplicationDbContext using an in-memory database for simplicity
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("SchoolDb"));   

builder.Services.AddScoped(typeof(IRepository<>) , typeof(Repository<>)) ;
builder.Services.AddScoped(typeof(ITeacherRepository),typeof(TeacherRepository));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
