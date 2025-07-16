using Microsoft.AspNetCore.Identity;
using Microsoft.Identity.Client;
using MySecureBackend.WebApi.Repositories;
using MySecureBackend.WebApi.Services;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.Configure<RouteOptions>(o => o.LowercaseUrls = true);

// Fetch the connection string from the configuration
var sqlConnectionString = builder.Configuration.GetValue<string>("SqlConnectionString");
var sqlConnectionStringFound = !string.IsNullOrWhiteSpace(sqlConnectionString);

builder.Services.AddAuthorization();

// Activate the security middleware so we have additional controllers allowing users
// to create accounts and login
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

// Adding the HTTP Context accessor to be injected. This is needed by the AspNetIdentityAuthenticationService
// to resolve the current user. This piece configuration makes it possible to use the currently authenticated user id
// inside of controllers
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<IAuthenticationService, AspNetIdentityAuthenticationService>();

// The repositories are configured here
// We use the SQL connectionstring fetched earlier to setup up the repository
builder.Services.AddTransient<IExampleObjectRepository, SqlExampleObjectRepository>(o => new SqlExampleObjectRepository(sqlConnectionString!));

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapOpenApi();

// When someone browses to the homepage, a small diagnostic homepage is shown
var buildTimeStamp = File.GetCreationTime(Assembly.GetExecutingAssembly().Location);
app.MapGet("/", () => $"The API is up 🚀 \nConnection string found: {(sqlConnectionStringFound ? "✅" : "❌")}\nBuild timestamp: {buildTimeStamp}");

app.UseHttpsRedirection();

app.UseAuthorization();
app.MapGroup("/account").MapIdentityApi<IdentityUser>();

// Activate the controllers and allow all visitors to make use of them.
app.MapControllers();

app.Run();