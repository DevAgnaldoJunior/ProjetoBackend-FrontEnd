
using BancoDigital.Data;
using BancoDigital.Services;
using BancoDigital.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Banco de dados
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        connectionString,
        new MySqlServerVersion(new Version(8, 0, 0))
    )
);

// Repositories
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IContaRepository, ContaRepository>();
builder.Services.AddScoped<ITransacaoRepository, TransacaoRepository>();

// Services
builder.Services.AddScoped<IContaService, ContaService>();
builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<ContaCadastroService>();
builder.Services.AddScoped<TransacaoService>();
builder.Services.AddScoped<BancoOperacoesService>();

// JWT
var chaveJwt = builder.Configuration["Jwt:Key"];

if (string.IsNullOrWhiteSpace(chaveJwt))
{
    throw new InvalidOperationException(
        "Configure Jwt:Key com dotnet user-secrets."
    );
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = "BancoDigital",

                ValidateAudience = true,
                ValidAudience = "BancoDigitalFrontend",

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,

                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(chaveJwt)
                ),

                ClockSkew = TimeSpan.Zero
            };
    });

builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Banco Digital API v1"
        );

        options.RoutePrefix = "swagger";
        options.DocumentTitle = "Banco Digital - Swagger";
    });
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
