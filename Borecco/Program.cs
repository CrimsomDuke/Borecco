using Application.Mediator.Books.Handlers;
using Application.Services.Clubs;
using Application.Services.Ranking;
using Borecco.Executions;
using Borecco.Handler;
using Cortex.Mediator.DependencyInjection;
using Domain.Repositories.Authors;
using Domain.Repositories.Books;
using Domain.Repositories.Categories;
using Domain.Repositories.Clubs;
using Domain.Repositories.Recommendations;
using Domain.Repositories.Reviews;
using Domain.Repositories.Users;
using Domain.Services.Achievments;
using Domain.Services.Auth;
using Domain.Services.ML;
using Domain.Settings;
using Domain.UnitOfWork;
using Infraestructure.ApplicationUnitOfWork;
using Infraestructure.Context;
using Infraestructure.Repositories.Authors;
using Infraestructure.Repositories.Books;
using Infraestructure.Repositories.Categories;
using Infraestructure.Repositories.Clubs;
using Infraestructure.Repositories.Recommendations;
using Infraestructure.Repositories.Reviews;
using Infraestructure.Repositories.Users;
using Infraestructure.Services.Achievements;
using Infraestructure.Services.Auth;
using Infraestructure.Services.ML;
using Infraestructure.Services.ML.ModelTrainers;
using Infraestructure.Services.ML.Utils;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text;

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

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions.Clear();
    };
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
builder.Services.AddScoped<IClubRepository, ClubRepository>();

builder.Services.AddScoped<IAchievementEngine, AchievementEngine>();
builder.Services.AddScoped<IRankingEngine, RankingEngine>();

//Application layer services
builder.Services.AddScoped<IClubService, ClubService>();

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

//middleware de exceptions
app.UseExceptionHandler();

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
