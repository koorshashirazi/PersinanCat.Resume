using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PersianCat.Resume;
using PersianCat.Resume.Localization;
using PersianCat.Resume.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// BaseAddress همان <base href> است؛ پس روی /MyResume/ هم مسیرهای نسبی درست کار می‌کنند.
builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddScoped<BrowserInterop>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
builder.Services.AddScoped<TimeOnPageTracker>();
builder.Services.AddScoped<LanguageService>();
builder.Services.AddScoped<ThemeService>();
builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<ResumeDataService>();
builder.Services.AddJsonLocalization();

var host = builder.Build();

// زبان و تم باید قبل از اولین رندر آماده باشند (بدون Flash متن یا جهت اشتباه)
await Task.WhenAll(
    host.Services.GetRequiredService<LanguageService>().InitializeAsync(),
    host.Services.GetRequiredService<ThemeService>().InitializeAsync(),
    host.Services.GetRequiredService<ResumeDataService>().GetAsync());

await host.RunAsync();
