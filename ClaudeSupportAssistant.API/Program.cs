using ClaudeSupportAssistant.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApi();
builder.Services.AddApplicationServices();

var app = builder.Build();

// Prva v cevovodu, da ujameta napake iz vsega, kar sledi.
app.UseExceptionHandler();
app.UseStatusCodePages(); // ProblemDetails tudi za prazne odgovore, npr. 404 za neobstoječo pot

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
