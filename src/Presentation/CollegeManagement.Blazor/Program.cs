using Blazored.LocalStorage;
using CollegeManagement.Blazor;
using CollegeManagement.Blazor.Auth;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// API base URL (configurable per-environment via wwwroot/appsettings.json).
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5298";

builder.Services.AddBlazoredLocalStorage();
builder.Services.AddAuthorizationCore();

builder.Services.AddScoped<TokenStore>();
builder.Services.AddScoped<JwtAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<JwtAuthenticationStateProvider>());
builder.Services.AddScoped<AuthClient>();
builder.Services.AddTransient<BearerTokenHandler>();

// Typed HttpClient targeting the API, with the bearer-token handler attached.
builder.Services.AddHttpClient("Api", client => client.BaseAddress = new Uri(apiBaseUrl))
    .AddHttpMessageHandler<BearerTokenHandler>();

// Default HttpClient resolves to the named "Api" client so components can inject HttpClient directly.
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("Api"));

// Typed API clients.
builder.Services.AddScoped<CollegeManagement.Blazor.Services.ApiClient>();
builder.Services.AddScoped<CollegeManagement.Blazor.Services.CourseApi>();
builder.Services.AddScoped<CollegeManagement.Blazor.Services.StudentApi>();
builder.Services.AddScoped<CollegeManagement.Blazor.Services.EnrollmentApi>();
builder.Services.AddScoped<CollegeManagement.Blazor.Services.FeeApi>();
builder.Services.AddScoped<CollegeManagement.Blazor.Services.AttendanceApi>();
builder.Services.AddScoped<CollegeManagement.Blazor.Services.EmployeeApi>();
builder.Services.AddScoped<CollegeManagement.Blazor.Services.DocumentApi>();
builder.Services.AddScoped<CollegeManagement.Blazor.Services.NotificationApi>();

await builder.Build().RunAsync();
