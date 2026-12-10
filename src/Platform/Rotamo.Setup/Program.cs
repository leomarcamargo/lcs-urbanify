using Microsoft.Extensions.Hosting;
using Rotamo.ServiceDefaults;
using Rotamo.Setup.Extensions;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.AddSetup();

await builder.Build().RunAsync().ConfigureAwait(false);
