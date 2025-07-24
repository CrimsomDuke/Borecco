using Borecco.ETL;
using Borecco.ETL.Configuration;
using Borecco.ETL.Interfaces;
using Borecco.ETL.Services;
using Borecco.ETL.Transformers;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);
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

var host = builder.Build();
host.Run();
