using MongoDB.Driver;
using Microsoft.AspNetCore.OpenApi;
using UserManagement.Domain.Interfaces;
using UserManagement.Domain;
using UserManagement.Domain.Validators;
using UserManagement.Infrastructure.Repositories;
using UserManagement.Infrastructure.Services;
using UserManagement.Contracts.DTOs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// MongoDB Configuration
var mongoConnectionString = builder.Configuration.GetValue<string>("MongoDB:ConnectionString") ?? "mongodb://localhost:27017";
var mongoDatabaseName = builder.Configuration.GetValue<string>("MongoDB:DatabaseName") ?? "UserManagementDb";

builder.Services.AddSingleton<IMongoClient>(new MongoClient(mongoConnectionString));
builder.Services.AddScoped<IMongoDatabase>(sp =>
{
    var client = sp.GetRequiredService<IMongoClient>();
    return client.GetDatabase(mongoDatabaseName);
});

// Validators
builder.Services.AddScoped<IValidator<IUserValidationContext>, NameValidator>();
builder.Services.AddScoped<IValidator<IUserValidationContext>, EmailValidator>();
builder.Services.AddScoped<IValidator<IUserValidationContext>, PhoneValidator>();
builder.Services.AddScoped<IValidator<IUserValidationContext>, AgeValidator>();
builder.Services.AddScoped<IValidator<IUserValidationContext>, PasswordValidator>();

// Layer Dependencies
builder.Services.AddScoped<IUserRepository, MongoUserRepository>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IUserService, UserService>();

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
