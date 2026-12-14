using System.Text.Json.Serialization;

using PaymentGateway.Api;
using PaymentGateway.Api.Validation;
using PaymentGateway.Core;
using PaymentGateway.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .SetupValidation()
    .AddJsonOptions(options 
        => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCoreServices();
builder.AddInfrastructure();

var app = builder.Build();

app.AddExceptionHandling();
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
