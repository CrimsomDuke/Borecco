using Borecco.ETL;
using Borecco.ETL.Configuration;
using Borecco.ETL.Interfaces;
using Borecco.ETL.Services;
using Borecco.ETL.Transformers;
using Domain.Repositories.Authors;
using Domain.Repositories.Books;
using Domain.Repositories.Categories;
using Domain.UnitOfWork;
using Infraestructure.ApplicationUnitOfWork;
using Infraestructure.Context;
using Infraestructure.Repositories.Authors;
using Infraestructure.Repositories.Books;
using Infraestructure.Repositories.Categories;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);

//Db Context
var connString = builder.Configuration.GetConnectionString("BoreccoDatabase");
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connString));

builder.Services.AddHostedService<Worker>();

var logger = new LoggerConfiguration().ReadFrom
    .Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();


builder.Logging.ClearProviders();
builder.Logging.AddSerilog();

builder.Services.Configure<FilePathsConfiguration>(builder.Configuration.GetSection("FilePaths"));

//Csv transformer
builder.Services.AddTransient(typeof(CsvParser<>));

//Book transformer
builder.Services.AddTransient<IBookTransformer, BookTransformer>();

//Own Services
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IETLBookRepository, BookRepository>();
builder.Services.AddScoped<IETLAuthorRepository, AuthorRepository>();
builder.Services.AddScoped<IETLCategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IETLBookAuthorRepository, BookAuthorRepository>();
builder.Services.AddScoped<IETLBookCategoryRepository, BookCategoryRepository>();

var host = builder.Build();
host.Run();
