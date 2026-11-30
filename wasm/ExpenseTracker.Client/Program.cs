using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Syncfusion.Blazor.Popups;
using Syncfusion.Blazor;
using Syncfusion.Telemetry;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
Telemetry.Disable();
builder.Services.AddScoped<SfDialogService>();
builder.Services.AddSyncfusionBlazor();
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
await builder.Build().RunAsync();
