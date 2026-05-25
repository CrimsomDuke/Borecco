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
using Domain.Repositories.Users;
using Infraestructure.Repositories.Users;
using Microsoft.OpenApi.Models;
using Domain.UnitOfWork;
using Infraestructure.ApplicationUnitOfWork;
using Domain.Repositories.Books;
using Infraestructure.Repositories.Books;
using Domain.Repositories.Authors;
using Infraestructure.Repositories.Authors;
using Domain.Repositories.Categories;
using Infraestructure.Repositories.Categories;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using Borecco.Executions;
using Infraestructure.Services.ML.ModelTrainers;
using Domain.Services.ML;
using Infraestructure.Services.ML.Utils;
using Infraestructure.Services.ML;
using Cortex.Mediator.DependencyInjection;
using System.Reflection;
using Application.Mediator.Books.Handlers;
using Domain.Repositories.Recommendations;
using Infraestructure.Repositories.Recommendations;
using Domain.Repositories.Reviews;
using Infraestructure.Repositories.Reviews;
using Domain.Services.Achievments;
using Infraestructure.Services.Achievements;
using Application.Services.Ranking;

var builder = WebApplication.CreateBuilder(args);

var logger = new LoggerConfiguration().ReadFrom
    .Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Logging.ClearProviders();
builder.Logging.AddSerilog();

var connString = builder.Configuration.GetConnectionString("BoreccoDatabase");

//DB CONTEXT
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connString));


//CONFIGURATIONS
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
builder.Services.Configure<ModelsSettings>(builder.Configuration.GetSection("Models"));

//SERVICES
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

builder.Services.AddControllers().AddNewtonsoftJson(opt =>
{
    opt.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "Borecco API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "JWT Authorization header",
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "bearer"
    });

    //this lines here are crucial to make Swagger to work with JWT
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            new string[]{}
        }
    });
});

builder.Services.AddCortexMediator(
    builder.Configuration,
    //hanlders are in the Application project
    new[] { typeof(GetBookRecommendationBasedOnBookHandler) },
    options => options.AddDefaultBehaviors()
);


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// Own Services
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IModelPathService, ModelPathService>();
builder.Services.AddScoped<IBookRecommenderService, BookRecommenderService>();

//Own Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IRecommendationRequestRepository, RecommendationRequestRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();

builder.Services.AddScoped<IAchievementEngine, AchievementEngine>();

builder.Services.AddScoped<IRankingEngine, RankingEngine>();

var app = builder.Build();

app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Borecco API V1");
    });
}


//Middlewares

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Use(async (context, next) =>
{
    var token = context.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
    await next();
});

//EXECUTIONS
string modelPath = Path.Combine(builder.Configuration.GetSection("Models").Get<ModelsSettings>().Path, "BoreccoModel.zip");
ModelTrainingExecution execution = new ModelTrainingExecution();
using (var scope = builder.Services.BuildServiceProvider().CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var loggerTrainer = scope.ServiceProvider.GetRequiredService<ILogger<BoreccoModelTrainer>>();
    if (!dbContext.Books.Any() || !File.Exists(modelPath))
    {
        await execution.Execute(modelPath, dbContext, loggerTrainer);
    }
}

app.Run();
