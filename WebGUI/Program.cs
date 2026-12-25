using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using WebGUI;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// En MenuContext per webbläsarflik, så att sessionen följer med mellan sidor
builder.Services.AddSingleton<MenuContext>();
builder.Services.AddSingleton<MessageBoxService>();

await builder.Build().RunAsync();
