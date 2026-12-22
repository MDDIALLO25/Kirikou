using Kirikou;
using Kirikou.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

// Point d'entrée de l'application Blazor WebAssembly.
var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Composant racine affiché dans <div id="app"> de index.html.
builder.RootComponents.Add<App>("#app");
// Permet aux pages de modifier le <head> (titre, etc.).
builder.RootComponents.Add<HeadOutlet>("head::after");

// Services partagés par toutes les pages (une seule instance par onglet du navigateur).
builder.Services.AddScoped<GameService>();
builder.Services.AddScoped<ScoreService>();

await builder.Build().RunAsync();
