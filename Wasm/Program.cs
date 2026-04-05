using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Wasm.Components;

using Infrastructure;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
var client = new HttpClient() { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };
var db = new HttpChinookDatabase(client);
await db.Populate();
db.ConnectRelations();
// builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
// builder.Services.AddScoped<HttpChinookDatabase>();
builder.Services.AddScoped(sp => client);
builder.Services.AddScoped(sp => db);
await builder.Build().RunAsync();