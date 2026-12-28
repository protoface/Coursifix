using Courser;
using Courser.Common;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = new HostApplicationBuilder(args);
builder.Logging.SetMinimumLevel(LogLevel.Warning);

builder.Services.AddCourserServices("preferences.json");
builder.Services.AddHostedService<ConsoleWorker>();

var app = builder.Build();


app.Run();