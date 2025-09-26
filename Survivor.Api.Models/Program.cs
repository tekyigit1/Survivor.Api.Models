using Microsoft.EntityFrameworkCore;
using Survivor.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SurvivorDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default"))
);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
