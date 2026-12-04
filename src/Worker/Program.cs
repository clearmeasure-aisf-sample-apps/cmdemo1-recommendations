using Worker;
using Recommendations.ServiceDefaults;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddHostedService<WorkOrderEndpoint>();
var host = builder.Build();
host.UseSerilogShutdown();
host.Run();
