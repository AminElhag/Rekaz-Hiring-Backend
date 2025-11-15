using BlobStorage.Api.Middleware;
using BlobStorage.Core.Interfaces;
using BlobStorage.Core.Services;
using BlobStorage.Infrastructure.Data;
using BlobStorage.Infrastructure.Repositories;
using BlobStorage.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Blob Storage API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new()
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new()
    {
        {
            new()
            {
                Reference = new()
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Configure database
builder.Services.AddDbContext<BlobStorageDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseSqlite(connectionString);
});

// Register repositories
builder.Services.AddScoped<IBlobMetadataRepository, BlobMetadataRepository>();

// Register storage backend based on configuration
var storageBackend = builder.Configuration.GetValue<string>("Storage:Backend") ?? "LocalFileSystem";

switch (storageBackend.ToLowerInvariant())
{
    case "localfilesystem":
        var localPath = builder.Configuration.GetValue<string>("Storage:LocalFileSystem:Path") ?? "./storage";
        builder.Services.AddScoped<IStorageBackend>(sp => new LocalFileSystemStorage(localPath));
        builder.Logging.AddConsole().SetMinimumLevel(LogLevel.Information);
        Console.WriteLine($"Using LocalFileSystem storage backend with path: {localPath}");
        break;

    case "database":
        builder.Services.AddScoped<IStorageBackend, DatabaseStorage>();
        builder.Logging.AddConsole().SetMinimumLevel(LogLevel.Information);
        Console.WriteLine("Using Database storage backend");
        break;

    case "s3":
        var s3Endpoint = builder.Configuration.GetValue<string>("Storage:S3:Endpoint") ?? throw new InvalidOperationException("S3 Endpoint is required");
        var s3Bucket = builder.Configuration.GetValue<string>("Storage:S3:BucketName") ?? throw new InvalidOperationException("S3 BucketName is required");
        var s3Region = builder.Configuration.GetValue<string>("Storage:S3:Region") ?? "us-east-1";
        var s3AccessKey = builder.Configuration.GetValue<string>("Storage:S3:AccessKey") ?? throw new InvalidOperationException("S3 AccessKey is required");
        var s3SecretKey = builder.Configuration.GetValue<string>("Storage:S3:SecretKey") ?? throw new InvalidOperationException("S3 SecretKey is required");

        builder.Services.AddHttpClient();
        builder.Services.AddScoped<IStorageBackend>(sp =>
        {
            var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
            var httpClient = httpClientFactory.CreateClient();
            return new S3CompatibleStorage(httpClient, s3Endpoint, s3Bucket, s3Region, s3AccessKey, s3SecretKey);
        });
        builder.Logging.AddConsole().SetMinimumLevel(LogLevel.Information);
        Console.WriteLine($"Using S3-compatible storage backend with endpoint: {s3Endpoint}");
        break;

    case "ftp":
        var ftpHost = builder.Configuration.GetValue<string>("Storage:Ftp:Host") ?? throw new InvalidOperationException("FTP Host is required");
        var ftpPort = builder.Configuration.GetValue<int>("Storage:Ftp:Port");
        var ftpUsername = builder.Configuration.GetValue<string>("Storage:Ftp:Username") ?? throw new InvalidOperationException("FTP Username is required");
        var ftpPassword = builder.Configuration.GetValue<string>("Storage:Ftp:Password") ?? throw new InvalidOperationException("FTP Password is required");
        var ftpBasePath = builder.Configuration.GetValue<string>("Storage:Ftp:BasePath") ?? "/blobs";

        builder.Services.AddScoped<IStorageBackend>(sp => new FtpStorage(ftpHost, ftpPort, ftpUsername, ftpPassword, ftpBasePath));
        builder.Logging.AddConsole().SetMinimumLevel(LogLevel.Information);
        Console.WriteLine($"Using FTP storage backend with host: {ftpHost}");
        break;

    default:
        throw new InvalidOperationException($"Unknown storage backend: {storageBackend}");
}

// Register blob service
builder.Services.AddScoped<IBlobService, BlobService>();

var app = builder.Build();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<BlobStorageDbContext>();
    dbContext.Database.EnsureCreated();
    Console.WriteLine("Database initialized");
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Blob Storage API v1");
    });
}

// Add authentication middleware
app.UseBearerTokenAuthentication();

app.MapControllers();

Console.WriteLine($"Blob Storage API starting on {builder.Configuration.GetValue<string>("Urls") ?? "http://localhost:5000"}");
Console.WriteLine($"Storage backend: {storageBackend}");

app.Run();

// Make the Program class accessible for testing
public partial class Program { }
