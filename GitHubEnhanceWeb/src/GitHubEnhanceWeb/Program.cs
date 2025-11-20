using GitHubEnhanceWeb.Components;
using GitHubEnhanceWeb.Services;

var builder = WebApplication.CreateBuilder(args);


// ロギングの設定（デフォルトのコンソールログ + 必要に応じて他のプロバイダ追加）
builder.Logging.ClearProviders();
builder.Logging.AddConsole(); // Consoleログを有効化
builder.Logging.AddDebug();   // デバッグ出力を有効化（開発向け）
builder.Logging.AddApplicationInsights(); // Application Insightsログを追加

builder.Services.AddApplicationInsightsTelemetry();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddHttpClient();

// Configure GitHub API options from appsettings.json
builder.Services.Configure<GitHubApiOptions>(
    builder.Configuration.GetSection(GitHubApiOptions.SectionName));

builder.Services.AddSingleton<IGitHubOrganizationService, GitHubOrganizationService>();
builder.Services.AddTransient<IMockDataService, MockDataService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
