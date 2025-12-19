using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TiendaWeb.Api.Data;
using TiendaWeb.Api.Security;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// PostgreSQL
builder.Services.AddDbContext<PostgresContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")));

// Auth (JWT Bearer)
var keyBytes = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? string.Empty);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes)
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ?? EL ORDEN ES CRÍTICO
// Aplica API KEY solo a endpoints protegidos (evita "Missing X-API-KEY header" en swagger/login y GET públicos).
app.UseWhen(
    context =>
    {
        var path = context.Request.Path.Value ?? string.Empty;

        if (path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase)) return false;
        if (path.StartsWith("/api/auth/login", StringComparison.OrdinalIgnoreCase)) return false;

        // GET públicos de productos
        if (HttpMethods.IsGet(context.Request.Method) && path.StartsWith("/api/productos", StringComparison.OrdinalIgnoreCase))
            return false;

        return true;
    },
    branch =>
    {
        branch.UseMiddleware<ApiKeyAuthMiddleware>();
    });

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
