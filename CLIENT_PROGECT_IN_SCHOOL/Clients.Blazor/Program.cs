using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Clients.Blazor.Components;
using Clients.Blazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddHttpClient();
builder.Services.AddSingleton<ClientService>();//
builder.Services.AddSingleton<CategoryService>();//
builder.Services.AddSingleton<FileService>();//
builder.Services.AddSingleton<StoreService>();//
builder.Services.AddSingleton<OrderService>();//
builder.Services.AddSingleton<MallService>();//
builder.Services.AddSingleton<ManagerService>();//
builder.Services.AddSingleton<ReportService>();//
//AddSingleton : ensuring a single instance of the service is created and shared throughout the application's entire lifespan.
//This instance is reused across all requests and components. 

// Add your client state service as scoped so that each user gets its own instance.
// new instance of the service is created once per request (or per scope).
// This instance is shared within the same request but differs across different requests.
builder.Services.AddScoped<UserStateService>();
builder.Services.AddScoped<SessionStorageService>();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
