using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TestPointsBet.Services;
using TestPointsBet.Services.Services;

var host = Host.CreateApplicationBuilder(args);

// Register service
host.Services.AddSingleton<IStringFormatter, StringFormatter>();

using var app = host.Build();

// Resolve service from DI
var formatter = app.Services.GetRequiredService<IStringFormatter>();

var result = formatter.ToCommaSeparatedList(new[] { "bmw", "mercedez", "toyota" }, "?");
Console.WriteLine(result);

var resultNoQuote = formatter.ToCommaSeparatedList(new[] { "bmw", "mercedez", "toyota" });
Console.WriteLine(resultNoQuote);