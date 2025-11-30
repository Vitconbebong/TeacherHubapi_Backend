#region Usings

using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MongoDB.Driver;
using TeacherHub.Api.Hubs;

#endregion

var builder = WebApplication.CreateBuilder(args);

// --- Configuration Variables ---
var Configuration = builder.Configuration;

#region Configure Services (Dependency Injection)

// 1. Configure MongoDB Settings and Client
// We read the "Mongo" section from appsettings.json/user secrets
builder.Services.Configure<MongoDbSettings>(
    Configuration.GetSection("Mongo"));

// Register IMongoDatabase as a Singleton for the application
builder.Services.AddSingleton<IMongoDatabase>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<MongoDbSettings>>().Value;
    if (string.IsNullOrEmpty(settings.ConnectionString))
    {
        throw new ArgumentNullException(nameof(settings.ConnectionString), "MongoDB ConnectionString is not configured.");
    }

    var client = new MongoClient(settings.ConnectionString);
    return client.GetDatabase(settings.Database);
});

// 2. Configure CORS
var corsOrigins = Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins",
        policy =>
        {
            policy.WithOrigins(corsOrigins)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

// 3. Configure JWT Authentication
var jwtKey = Configuration["Jwt:Key"];
if (string.IsNullOrEmpty(jwtKey))
{
    // This check prevents the app from starting with an insecure or missing key
    throw new ArgumentNullException("Jwt:Key", "JWT Key is not configured in appsettings or user secrets.");
}

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    // 1. Cấu hình Token Validation (Giữ nguyên)
    options.TokenValidationParameters = new TokenValidationParameters
    {
        // --- Basic Validation ---
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        // --- Value Configuration ---
        ValidIssuer = Configuration["Jwt:Issuer"],
        ValidAudience = Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),

        // --- Clock Skew ---
        ClockSkew = TimeSpan.Zero
    };

    // 2. Cấu hình Events (Dùng cho SignalR)
    //    (Khối code của bạn được di chuyển vào đây)
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            // Client sẽ gửi token qua query string "access_token"
            var accessToken = context.Request.Query["access_token"];

            // If the request is for our hub...
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) &&
                (path.StartsWithSegments("/chathub"))) // <-- Tên Hub của chúng ta
            {
                // Read the token from the query string
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
});

// 4. Configure Authorization
builder.Services.AddAuthorization();

// 5. Add standard ASP.NET Core Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpClient();
#region Swagger/OpenAPI Configuration

// Import the required namespace at the top of Program.cs
// using Microsoft.OpenApi.Models;

builder.Services.AddSwaggerGen(options =>
{
    // --- 1. Define the Security Scheme (JWT Bearer) ---
    // This tells Swagger how to interpret the Authorization header.
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        // Description for the auth UI
        Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n" +
                      "Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\n" +
                      "Example: \"Bearer 12345abcdef\"",

        // The name of the header
        Name = "Authorization",

        // Where the API key is located
        In = ParameterLocation.Header,

        // The type of scheme
        Type = SecuritySchemeType.ApiKey,

        // The scheme name
        Scheme = "Bearer"
    });

    // --- 2. Add the Security Requirement ---
    // This tells Swagger to apply the "Bearer" scheme defined above
    // to all operations that are protected.
    options.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer" // Must match the name in AddSecurityDefinition
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
            new List<string>() // No specific scopes required
        }
    });
});
#endregion
builder.Services.AddSignalR();

// 6. Add Custom Application Services
builder.Services.AddScoped<TeacherHub.Api.Services.IAuthService, TeacherHub.Api.Services.AuthService>();
builder.Services.AddScoped<TeacherHub.Api.Services.ISchoolService, TeacherHub.Api.Services.SchoolService>();
builder.Services.AddScoped<TeacherHub.Api.Services.IUserService, TeacherHub.Api.Services.UserService>();
builder.Services.AddScoped<TeacherHub.Api.Services.ICommunicationService, TeacherHub.Api.Services.CommunicationService>();
builder.Services.AddScoped<TeacherHub.Api.Services.ITimetableService, TeacherHub.Api.Services.TimetableService>();
builder.Services.AddScoped<TeacherHub.Api.Services.IMyClassService, TeacherHub.Api.Services.MyClassService>();
builder.Services.AddScoped<TeacherHub.Api.Services.IScoreService, TeacherHub.Api.Services.ScoreService>();
builder.Services.AddScoped<TeacherHub.Api.Services.ITeachingMaterialService, TeacherHub.Api.Services.TeachingMaterialService>();
builder.Services.AddScoped<TeacherHub.Api.Services.IMyProfileService, TeacherHub.Api.Services.MyProfileService>();
builder.Services.AddScoped<TeacherHub.Api.Services.IAiService, TeacherHub.Api.Services.AiService>();
builder.Services.AddScoped<TeacherHub.Api.Services.IStatisticsService, TeacherHub.Api.Services.StatisticsService>();

#endregion

// ==================================================================
// =================== BUILD THE APPLICATION ========================
// ==================================================================

var app = builder.Build();

#region Configure HTTP Request Pipeline (Middleware)

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redirects HTTP requests to HTTPS
app.UseHttpsRedirection();

// Enables serving static files (e.g., images, PDFs) from the wwwroot folder
app.UseStaticFiles();

// Apply the CORS policy
app.UseCors("AllowSpecificOrigins");

// --- IMPORTANT: Authentication must come BEFORE Authorization ---

// 1. UseAuthentication: Identifies who the user is (reads the token)
app.UseAuthentication();

// 2. UseAuthorization: Checks if the identified user has permission to access a resource
app.UseAuthorization();

// Maps the controllers (finds and routes requests to [ApiController] classes)
app.MapControllers();

app.MapHub<ChatHub>("/chathub");

#endregion

// Start the application
app.Run();


// ==================================================================
// =================== HELPER CLASSES ===============================
// ==================================================================

#region Configuration Models

/// <summary>
/// A helper class to strongly type the "Mongo" configuration section
/// from appsettings.json.
/// </summary>
public class MongoDbSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string Database { get; set; } = string.Empty;
}

#endregion