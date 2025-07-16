using Microsoft.AspNetCore.Identity;
using Microsoft.Identity.Client;
using MySecureBackend.WebApi.Repositories;
using MySecureBackend.WebApi.Services;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Register MVC controllers for handling HTTP requests.
builder.Services.AddControllers();

// Register OpenAPI/Swagger for API documentation and testing.
builder.Services.AddOpenApi();
builder.Services.Configure<RouteOptions>(o => o.LowercaseUrls = true);

// Retrieve the SQL connection string from configuration.
var sqlConnectionString = builder.Configuration.GetValue<string>("SqlConnectionString");
var sqlConnectionStringFound = !string.IsNullOrWhiteSpace(sqlConnectionString);

// Register authorization services for securing endpoints.
builder.Services.AddAuthorization();

// Register ASP.NET Core Identity with Dapper stores for user authentication and management.
// Configures password and user requirements.
builder.Services.AddIdentityApiEndpoints<IdentityUser>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 8;
})
.AddRoles<IdentityRole>()
.AddDapperStores(options =>
{
    options.ConnectionString = sqlConnectionString;
});

// Register IHttpContextAccessor for accessing HTTP context in services (e.g., to get current user info).
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<IAuthenticationService, AspNetIdentityAuthenticationService>();

// Register application repositories.
// By default, use an in-memory repository for example objects.
builder.Services.AddTransient<IExampleObjectRepository, MemoryExampleObjectRepository>();

// To use a SQL-backed repository instead, uncomment the following line:
// builder.Services.AddTransient<IExampleObjectRepository, SqlExampleObjectRepository>(o => new SqlExampleObjectRepository(sqlConnectionString!));

var app = builder.Build();

// Register OpenAPI/Swagger endpoints.
app.MapOpenApi();

// Show a simple diagnostic homepage with API status, connection string presence, and build timestamp.
var buildTimeStamp = File.GetCreationTime(Assembly.GetExecutingAssembly().Location);
app.MapGet("/", () => $"The API is up 🚀 \nConnection string found: {(sqlConnectionStringFound ? "✅" : "❌")}\nBuild timestamp: {buildTimeStamp}");

// Enforce HTTPS for all requests.
app.UseHttpsRedirection();

// Enable authorization middleware.
app.UseAuthorization();

// Register Identity endpoints for account management (register, login, etc.) under /account.
app.MapGroup("/account").MapIdentityApi<IdentityUser>();

// Register all controller endpoints for the application.
app.MapControllers();

app.Run();