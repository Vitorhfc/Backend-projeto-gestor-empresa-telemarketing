using Backend.Api.Middlewares;
using Backend.Composition;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().Services.ConfigurarRespostasDeErro();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Backend API",
        Version = "v1",
        Description = "API em camadas com persistência no Supabase (Data API/PostgREST)."
    });
});

builder.Services.AddBackendInternals(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<TratamentoDeErrosMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
