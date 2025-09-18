using Microsoft.EntityFrameworkCore;
using million_property_applications.UseCases;
using million_property_domain.IRepositories;
using million_property_webapi.Endpoints;
using million_property_infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Application Use Cases
builder.Services.AddScoped<PropertyUseCases>();

// Infrastructure repositories for DI consumers
builder.Services.AddScoped<IPropertyRepository, PropertyRepository>();
builder.Services.AddScoped<IOwnerRepository, OwnerRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Map endpoints
app.MapPropertiesEndpoints();
app.MapDummyEndpoints();

app.Run();
