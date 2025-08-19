using mynewapi.Models;
using mynewapi.Services;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Bind + validate options (fail fast if missing)
builder.Services
    .AddOptions<Mongodriver>()
    .Bind(builder.Configuration.GetSection("MongoDB"))
    .ValidateDataAnnotations()
    .Validate(s => !string.IsNullOrWhiteSpace(s.ConnectionString), "ConnectionString is required")
    .Validate(s => !string.IsNullOrWhiteSpace(s.DatabaseName), "DatabaseName is required")
    .Validate(s => !string.IsNullOrWhiteSpace(s.CollectionName), "CollectionName is required")
    .ValidateOnStart();

builder.Services.AddSingleton<MongoDBService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();