using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using TicketsAPI.Data;
using TicketsAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o =>
        o.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title="FIFA 2026 Tickets API — TP4 Integrador", Version="v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name="Authorization", Type=SecuritySchemeType.Http,
        Scheme="Bearer", BearerFormat="JWT", In=ParameterLocation.Header,
        Description="JWT. Ejemplo: Bearer eyJhbGci...",
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement {{
        new OpenApiSecurityScheme { Reference=new OpenApiReference { Type=ReferenceType.SecurityScheme, Id="Bearer" }},
        Array.Empty<string>()
    }});
});

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<JwtService>();

var jwtKey = builder.Configuration["Jwt:Key"]!;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer=true, ValidateAudience=true,
            ValidateLifetime=true, ValidateIssuerSigningKey=true,
            ValidIssuer=builder.Configuration["Jwt:Issuer"],
            ValidAudience=builder.Configuration["Jwt:Audience"],
            IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew=TimeSpan.Zero,
        };
        o.Events = new JwtBearerEvents
        {
            OnChallenge = ctx => {
                ctx.HandleResponse(); ctx.Response.StatusCode=401;
                ctx.Response.ContentType="application/json";
                return ctx.Response.WriteAsync("{\"message\":\"No autorizado. Iniciá sesión.\"}");
            },
            OnForbidden = ctx => {
                ctx.Response.StatusCode=403; ctx.Response.ContentType="application/json";
                return ctx.Response.WriteAsync("{\"message\":\"Acceso denegado. Se requiere rol Admin.\"}");
            },
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddCors(o => o.AddPolicy("FrontendPolicy",
    p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

// Swagger siempre disponible (necesario para probar en desarrollo con Visual Studio)
app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "FIFA 2026 API v1"));

app.UseCors("FrontendPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Aplicar migraciones y crear la BD al iniciar, con mensaje de error claro
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.Migrate();
        Console.WriteLine("✅ Base de datos lista (migraciones aplicadas).");
    }
    catch (Exception ex)
    {
        Console.WriteLine("❌ Error al conectar con SQL Server:");
        Console.WriteLine($"   {ex.Message}");
        Console.WriteLine("   Verificá que SQL Server esté corriendo y que la cadena de conexión");
        Console.WriteLine("   en appsettings.json sea correcta.");
    }
}

app.Run();
