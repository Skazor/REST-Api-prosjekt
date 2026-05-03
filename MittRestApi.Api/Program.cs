using Microsoft.EntityFrameworkCore;
using MittRestApi.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Legg til services i containeren
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Registrer TaskContext med SQLite-database
builder.Services.AddDbContext<TaskContext>(options =>
    options.UseSqlite("Data Source=Tasks.db"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();