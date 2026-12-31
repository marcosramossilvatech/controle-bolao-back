using Loteria.Api;
using Loteria.Application.Importacao;
using Loteria.Application.Interfaces;
using Loteria.Application.Usuarios;
using Loteria.Infrastructure.Data;
using Loteria.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Botão "Authorize" do Swagger: cole nele o token devolvido por /api/auth/entrar
    var esquema = new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    options.AddSecurityDefinition("Bearer", esquema);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement { [esquema] = [] });
});

// DB Context (MySQL)
// A connection string vem de user-secrets (local) ou da variável de ambiente
// ConnectionStrings__DefaultConnection (produção); nunca do appsettings versionado.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("Connection string 'DefaultConnection' não configurada.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 0))));

// Dependency Injection
builder.Services.AddScoped<IConcursoRepository, ConcursoRepository>();
builder.Services.AddScoped<IApostaRepository, ApostaRepository>();
builder.Services.AddScoped<ImportacaoApostasService>();
builder.AddAutenticacao();

// CORS (Allow Front)
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowAngular",
//        policy => policy.WithOrigins("http://localhost:4200")
//                        .AllowAnyHeader()
//                        .AllowAnyMethod());
//});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy => policy
            .WithOrigins(
                "http://localhost:4200",
                "http://localhost:5227",
                "https://localhost:5227",
                "https://controle-bolao-front.vercel.app",
                "https://bolao-web.7hzpld.easypanel.host",
                "https://controle-bolao.mrstech.com.br"
            )
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    // Aplica as migrations pendentes, para o deploy não depender de rodar SQL à mão
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();

    var usuarios = scope.ServiceProvider.GetRequiredService<UsuariosService>();
    if (!await usuarios.GarantirAdminInicialAsync(app.Configuration["Admin:Login"], app.Configuration["Admin:Senha"]))
        app.Logger.LogWarning("Nenhum admin cadastrado: configure Admin__Login e Admin__Senha e reinicie a API.");
}

app.UseForwardedHeaders();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();

app.UseCors("AllowAngular");

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();

app.Run();
