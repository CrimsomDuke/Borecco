using Borecco.Controllers.Home;
using Serilog.Sinks.MSSqlServer;
using Serilog;
using Infraestructure.Context;
using Microsoft.EntityFrameworkCore;
using Domain.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Domain.Services.Auth;
using Infraestructure.Services.Auth;
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Domain.Repositories.Users;
using Infraestructure.Repositories.Users;

var builder = WebApplication.CreateBuilder(args);

var logger = new LoggerConfiguration().ReadFrom
    .Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Logging.ClearProviders();
builder.Logging.AddSerilog();

var connString = builder.Configuration.GetConnectionString("BoreccoDatabase");
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connString));


var secretKey = builder.Configuration.GetSection("Jwt").Get<JwtSettings>()?.SecretKey;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        });

builder.Services.AddAuthorization();

builder.Services.AddSerilog(logger);
builder.Services.AddControllers();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "Borecco API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer"
    });
});


builder.Services.AddCors();

// Own Services
builder.Services.AddScoped<ITokenService, TokenService>();

//Own Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


//Middlewares

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
