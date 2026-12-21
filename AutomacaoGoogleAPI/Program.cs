using AutomacaoGoogleAPI.Data;
using AutomacaoGoogleAPI.Reposotory;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

var conectionsSystems = builder.Configuration.GetConnectionString("ConnectionSystem");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(conectionsSystems));


builder.Services.AddOpenApi();
builder.Services.AddTransient<IEmailService, GMailService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => {
        options.SwaggerEndpoint("/openapi/v1.json", "AutomacaoGoogleAPI API");
        options.RoutePrefix = "swagger";

    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
