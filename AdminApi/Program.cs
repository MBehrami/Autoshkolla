using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;
using AdminApi;
using AdminApi.Database;
using AdminApi.Models;
using AdminApi.Services;
using AdminApi.Services.Jobs;
using AdminApi.Services.Notifications;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Schema changes are applied by a separate command, never at startup: `dotnet AdminApi.dll db migrate`
if (DatabaseMigrator.IsDbCommand(args))
    return DatabaseMigrator.Run(args, builder.Configuration);

var AllowSpecificOrigins = "_allowSpecificOrigins";

//Sql Server Connection String
builder.Services.AddDbContextPool<AppDbContext>(opt=>opt.UseSqlServer(builder.Configuration["ConnectionStrings:ApiConnStringMssql"]));

builder.Services.AddScoped(typeof(ISqlRepository<>), typeof(SqlRepository<>));

builder.Services.AddScoped<IFileService, FileService>();

string[] allowedOrigins = [
    "http://localhost:3000",
    "http://localhost:5173",
    "http://127.0.0.1:5173",
    "http://46.225.108.159",
    "https://46.225.108.159",
    "http://www.dmsautoshkollalinda.com",
    "https://www.dmsautoshkollalinda.com",
    "http://dmsautoshkollalinda.com",
    "https://dmsautoshkollalinda.com",
    "http://etestimi.autoshkollalinda.online",
    "https://etestimi.autoshkollalinda.online"
];

builder.Services.AddCors(options=>
{
    options.AddPolicy(name:AllowSpecificOrigins,builder=>
        {
            builder.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
        });
});

builder.Services.AddControllers();
builder.Services.AddProblemDetails(); // unhandled exceptions -> logged + RFC 7807 500 response


// ── Notifications: outbox table (dbo.Notifications) processed by Hangfire ──
// Keys that encrypt the SMTP password live next to the publish folder so they survive redeploys,
// and are themselves encrypted with machine DPAPI. Losing them only means re-entering the SMTP password.
builder.Services.AddDataProtection()
    .SetApplicationName("Autoshkolla.AdminApi")
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, "..", "AdminApi-keys")))
    .ProtectKeysWithDpapi(protectToLocalMachine: true);

// Hangfire 1.8 storage defaults are already the recommended ones; only schema creation is moved to `db migrate`.
builder.Services.AddHangfire(cfg => cfg
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(builder.Configuration["ConnectionStrings:ApiConnStringMssql"],
        new SqlServerStorageOptions { SchemaName = DatabaseMigrator.HangfireSchema, PrepareSchemaIfNecessary = false }));
builder.Services.AddHangfireServer(o => o.WorkerCount = 2);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<NotificationDispatchJob>();
builder.Services.AddScoped<CandidateAccountExpiryJob>();
builder.Services.AddSingleton<SmtpEmailSender>();

// Fail at startup, not at the first login, when the signing key is missing or too short for HMAC-SHA256.
var jwtSecretKey = builder.Configuration["Jwt:SecretKey"];
if (string.IsNullOrWhiteSpace(jwtSecretKey) || Encoding.UTF8.GetByteCount(jwtSecretKey) < 32)
    throw new InvalidOperationException("Jwt:SecretKey must be configured and at least 32 bytes long.");

// Per-IP throttling for anonymous endpoints (login brute force, log spam). Apply with [EnableRateLimiting(...)].
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = (context, cancellationToken) =>
        new ValueTask(context.HttpContext.Response.WriteAsJsonAsync(
            new { status = "error", responseMsg = "Shumë kërkesa. Provoni përsëri pas pak." }, cancellationToken));
    AddPerIpPolicy(options, RateLimitPolicies.Login, permitPerMinute: 10);
    AddPerIpPolicy(options, RateLimitPolicies.ErrorLog, permitPerMinute: 30);
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options=>{
    options.RequireHttpsMetadata=false;
    options.SaveToken=true;
    // Disable default claim-type mapping so "sub" and "role" stay as-is in ClaimsPrincipal
    options.MapInboundClaims=false;
    options.TokenValidationParameters=new TokenValidationParameters
        {
            ValidateIssuer=true,
            ValidateAudience=true,
            ValidateLifetime=true,
            ValidateIssuerSigningKey=true,
            ValidIssuer=builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey)),
            ClockSkew = TimeSpan.Zero,
            // Tell ASP.NET to look for "role" claim for [Authorize(Roles=...)]
            RoleClaimType = "role",
            NameClaimType = "sub"
        };
});

// A bare [Authorize] means "any staff member". Candidate (ETestimi) tokens share the signing key,
// so without this they would pass bare [Authorize] checks with a CandidateAccountId as "sub".
builder.Services.AddAuthorization(options =>
    options.DefaultPolicy = new AuthorizationPolicyBuilder()
        .RequireRole("SuperAdmin", "Admin", "User", "Instructor")
        .Build());

IdentityModelEventSource.ShowPII = false;

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v2", new OpenApiInfo
    {
        Title = "Admin API v2",
        Version = "v2",
        Description = "API to communicate with Client Project"
    });               
    options.AddSecurityDefinition("Bearer",new OpenApiSecurityScheme()
    {
            Name = "Authorization",  
            Type = SecuritySchemeType.ApiKey,  
            Scheme = "Bearer",  
            BearerFormat = "JWT",  
            In = ParameterLocation.Header,  
            Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 12345abcdef\"",
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
    // Set the comments path for the Swagger JSON and UI.
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
});

builder.Services.Configure<FormOptions>(o => {
    o.ValueLengthLimit = 10 * 1024 * 1024;
    o.MultipartBodyLengthLimit = 10 * 1024 * 1024;
    o.MemoryBufferThreshold = 2 * 1024 * 1024;
});

// Local dev: listen on port 5002. On IIS, the server manages the binding.
if (builder.Environment.IsDevelopment())
{
    builder.WebHost.UseUrls("http://localhost:5002");
}


var app = builder.Build();

// Warn loudly (without blocking startup) when the binaries are newer than the database schema.
try
{
    var pending = DatabaseMigrator.GetPendingMigrations(builder.Configuration["ConnectionStrings:ApiConnStringMssql"]!);
    if (pending.Count > 0)
        app.Logger.LogCritical("{Count} database migration(s) not applied ({Scripts}). Run: dotnet AdminApi.dll db migrate",
            pending.Count, string.Join(", ", pending));
}
catch (Exception ex)
{
    app.Logger.LogError(ex, "Could not check database migrations.");
}

try
{
    var jobs = app.Services.GetRequiredService<IRecurringJobManager>();
    jobs.AddOrUpdate<NotificationDispatchJob>(
        NotificationDispatchJob.RecurringJobId, j => j.RunAsync(CancellationToken.None), Cron.Minutely());
    // Daily jobs run on local (Kosovo) time, not server UTC.
    var local = new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central European Standard Time") };
    jobs.AddOrUpdate<CandidateAccountExpiryJob>(
        CandidateAccountExpiryJob.RecurringJobId, j => j.RunAsync(CancellationToken.None), Cron.Daily(0, 5), local);
}
catch (Exception ex)
{
    app.Logger.LogCritical(ex, "Could not register Hangfire jobs (schema missing?). Run: dotnet AdminApi.dll db migrate");
}

// ── Middleware pipeline (order matters!) ──

// Outermost, so it catches everything below. CORS headers survive because CORS adds them on response start.
app.UseExceptionHandler();

// 0) Handle CORS preflight (OPTIONS) as early as possible so IIS modules,
//    auth middleware, or routing can never block it.
var corsOriginSet = new HashSet<string>(allowedOrigins, StringComparer.OrdinalIgnoreCase);
app.Use(async (context, next) =>
{
    if (context.Request.Method == HttpMethods.Options)
    {
        var origin = context.Request.Headers.Origin.ToString();
        if (corsOriginSet.Contains(origin))
        {
            context.Response.StatusCode = StatusCodes.Status204NoContent;
            context.Response.Headers.Append("Access-Control-Allow-Origin", origin);
            context.Response.Headers.Append("Access-Control-Allow-Methods", "GET, POST, PUT, PATCH, DELETE, OPTIONS");
            context.Response.Headers.Append("Access-Control-Allow-Headers", "Content-Type, Authorization");
            context.Response.Headers.Append("Access-Control-Max-Age", "86400");
            return;
        }
    }
    await next();
});

// 1) Routing
app.UseRouting();

// 2) CORS — adds Access-Control-Allow-Origin to non-preflight responses
app.UseCors(AllowSpecificOrigins);

// Must come after UseRouting so [EnableRateLimiting] endpoint metadata is visible.
app.UseRateLimiter();

// 3) Static files
app.UseStaticFiles();

var resourcesPath = Path.Combine(app.Environment.ContentRootPath, "Resources");
if (!Directory.Exists(resourcesPath))
    Directory.CreateDirectory(resourcesPath);
app.UseStaticFiles(new StaticFileOptions()
{
    FileProvider = new PhysicalFileProvider(resourcesPath),
    RequestPath = new PathString("/Resources"),
    OnPrepareResponse = ctx =>
    {
        // Uploaded images get a new GUID name each time, so browsers can keep them.
        if (ctx.Context.Request.Path.StartsWithSegments("/Resources/Images"))
            ctx.Context.Response.Headers.CacheControl = "private, max-age=31536000, immutable";
    }
});

var filesPath = Path.Combine(app.Environment.ContentRootPath, "files");
if (!Directory.Exists(filesPath))
    Directory.CreateDirectory(filesPath);
app.UseStaticFiles(new StaticFileOptions()
{
    FileProvider = new PhysicalFileProvider(filesPath),
    RequestPath = new PathString("/files")
});

// 4) Auth
app.UseAuthentication();
app.UseAuthorization();

// 5) Controllers
app.MapControllers();

// Hangfire dashboard: local requests only (Hangfire's default filter). Open it on the server itself.
app.MapHangfireDashboard("/hangfire");

// 6) Swagger: open in Development; outside it only when Swagger:Username/Password are configured,
//    and then behind Basic Auth. There is deliberately no default password.
var swaggerUser = app.Configuration["Swagger:Username"];
var swaggerPass = app.Configuration["Swagger:Password"];
var swaggerHasCredentials = !string.IsNullOrWhiteSpace(swaggerUser) && !string.IsNullOrWhiteSpace(swaggerPass);

if (app.Environment.IsDevelopment() || swaggerHasCredentials)
{
    if (!app.Environment.IsDevelopment())
    {
        var expected = Encoding.UTF8.GetBytes($"{swaggerUser}:{swaggerPass}");
        app.Use(async (context, next) =>
        {
            // RoutePrefix is empty, so the UI is served at "/" and "/index.html".
            var path = context.Request.Path;
            var isSwagger = path.StartsWithSegments("/swagger") || path == "/" || path.StartsWithSegments("/index.html");
            if (isSwagger && !IsValidBasicAuth(context.Request.Headers.Authorization.ToString(), expected))
            {
                context.Response.Headers.WWWAuthenticate = "Basic realm=\"Swagger\"";
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }
            await next();
        });
    }

    app.UseSwagger();
    app.UseSwaggerUI(options => {
        options.SwaggerEndpoint("/swagger/v2/swagger.json", "API v2");
        options.RoutePrefix=string.Empty;
    });
}

app.Run();
return 0;

// Partitioned by client IP. Under IIS in-process hosting RemoteIpAddress is the real client address;
// behind another proxy/CDN, add UseForwardedHeaders or every client shares one bucket.
static void AddPerIpPolicy(RateLimiterOptions options, string name, int permitPerMinute) =>
    options.AddPolicy(name, httpContext => RateLimitPartition.GetFixedWindowLimiter(
        partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        factory: _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = permitPerMinute,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));

static bool IsValidBasicAuth(string header, byte[] expected)
{
    if (!header.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
        return false;
    try
    {
        var provided = Convert.FromBase64String(header["Basic ".Length..].Trim());
        return CryptographicOperations.FixedTimeEquals(provided, expected);
    }
    catch (FormatException)
    {
        return false;
    }
}
