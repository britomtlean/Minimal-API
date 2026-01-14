
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using minimal.Context;
using minimal.Interfaces;
using minimal.Services;
using minimal.ModelVIew;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IUsuarioServices, UsuarioService>();


//SWAGGER Configuração
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySql(builder.Configuration.GetConnectionString("mysql"), ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("mysql")));
});

var app = builder.Build();

app.MapGet("/", () => Results.Json( new Home()));

app.MapPost("/login", ([FromBody] LoginDTO loginDTO, IUsuarioServices usuarioServices) =>
{
    if (usuarioServices.Login(loginDTO) != null)
    {
        return Results.Ok("Conexão Bem Sucedida");
    }
    else
    {
        return Results.Unauthorized();
    }
});

/********************************* UTILIZAR SWAGGER ************************************************************/

app.UseSwagger();
app.UseSwaggerUI();

//

app.Run();

public class LoginDTO
{

    public string Email { get; set; } = default!;

    public string Senha { get; set; } = default!;
}
