using ConsumoAPI.Services;
using DotNetEnv;

var builder = WebApplication.CreateBuilder(args);

// Load environment variables from .env in the content root (project root)
try
{
    Env.Load(Path.Combine(builder.Environment.ContentRootPath, ".env"));
}
catch
{
    // ignore if .env not found; environment variables may come from OS or hosting
}

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure multiple named HttpClients using env variables
// Supported variables:
// - API_BASE_URL (default)
// - API_BASE_URL_ITEMS (preferred for Items API)
// - Any others matching API_BASE_URL_<NAME>
var defaultApi = Environment.GetEnvironmentVariable("API_BASE_URL");
var itemsApi = Environment.GetEnvironmentVariable("API_BASE_URL_ITEMS");

// Collect additional named APIs
var envVars = Environment.GetEnvironmentVariables();
var namedApis = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
foreach (var keyObj in envVars.Keys)
{
    if (keyObj is not string key) continue;
    const string prefix = "API_BASE_URL_";
    if (key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) &&
        !key.Equals("API_BASE_URL", StringComparison.OrdinalIgnoreCase))
    {
        var name = key.Substring(prefix.Length);
        var value = Environment.GetEnvironmentVariable(key);
        if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(value))
        {
            namedApis[name] = value!;
        }
    }
}

// Ensure we have at least a default API
if (string.IsNullOrWhiteSpace(itemsApi) && string.IsNullOrWhiteSpace(defaultApi))
{
    throw new InvalidOperationException("Missing environment variable API_BASE_URL or API_BASE_URL_ITEMS. Define it in a .env file or the hosting environment.");
}

// Register named clients
if (!string.IsNullOrWhiteSpace(itemsApi))
{
    builder.Services.AddHttpClient("Items", client => client.BaseAddress = new Uri(itemsApi));
}
else if (!string.IsNullOrWhiteSpace(defaultApi))
{
    // Fallback: use default for Items
    builder.Services.AddHttpClient("Items", client => client.BaseAddress = new Uri(defaultApi));
}

// Register any other named APIs discovered
foreach (var pair in namedApis)
{
    // Skip the explicit Items one; it's already added above
    if (pair.Key.Equals("ITEMS", StringComparison.OrdinalIgnoreCase)) continue;
    builder.Services.AddHttpClient(pair.Key, client => client.BaseAddress = new Uri(pair.Value));
}

// Provider to access other named clients on demand
builder.Services.AddSingleton<IApiClientProvider, ApiClientProvider>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();