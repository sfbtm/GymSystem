using GymSystem.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.AddGymContext();
builder.Services.AddValidation();

var app = builder.Build();



app.Run();
