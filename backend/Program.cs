using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using System.Text;
using System.Security.Claims;
using Microsoft.Extensions.FileProviders;
using backend.Models;

var builder = WebApplication.CreateBuilder(args);

// Configuration CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// La configuration des endpoints est gérée via launchSettings.json

// Configuration MongoDB
var conventionPack = new ConventionPack 
{ 
    new IgnoreExtraElementsConvention(true),
    new CamelCaseElementNameConvention()
};
ConventionRegistry.Register("CustomConventions", conventionPack, t => true);

// Configuration du mapping pour User
BsonClassMap.RegisterClassMap<User>(cm => {
    cm.AutoMap();
    cm.SetIgnoreExtraElements(true);
    cm.MapMember(c => c.Phone).SetElementName("phone");
});

// Add services to the container.
builder.Services.Configure<backend.Settings.MongoDBSettings>(
    builder.Configuration.GetSection("MongoDBSettings"));
builder.Services.AddSingleton<backend.Services.JobOfferService>();
builder.Services.AddSingleton<backend.Services.IMongoDBService, backend.Services.MongoDBService>();
builder.Services.AddSingleton<backend.Services.UserService>();
builder.Services.AddSingleton<backend.Services.ApplicationService>();
builder.Services.AddSingleton<backend.Services.CommentService>();
builder.Services.AddSingleton<backend.Services.AuthService>();
builder.Services.AddSingleton<backend.Services.TwoFactorService>(sp =>
{
    var emailService = sp.GetRequiredService<backend.Services.IEmailService>();
    return new backend.Services.TwoFactorService(emailService);
});
builder.Services.AddSingleton<backend.Services.NotificationService>();
builder.Services.AddSingleton<backend.Services.SavedJobService>();
builder.Services.AddScoped<backend.Services.MessageService>();
builder.Services.AddSingleton<backend.Services.IEmailService, backend.Services.EmailService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuration JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"] ?? throw new InvalidOperationException("JWT Secret not found"))),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(5),
            NameClaimType = "email",
            RoleClaimType = ClaimTypes.Role,
            RequireExpirationTime = true
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                // Si pas d'Authorization header, lire le cookie
                if (string.IsNullOrEmpty(context.Token))
                {
                    var cookie = context.Request.Cookies["auth_token"];
                    if (!string.IsNullOrEmpty(cookie))
                    {
                        context.Token = cookie;
                    }
                }
                return Task.CompletedTask;
            },
            OnTokenValidated = context =>
            {
                if (context.Principal?.Claims != null)
                {
                    var claims = context.Principal.Claims;
                    if (context.Principal.Identity is ClaimsIdentity identity)
                    {
                        var idClaim = claims.FirstOrDefault(c => c.Type == "id");
                        if (idClaim?.Value != null && !identity.HasClaim(c => c.Type == "id"))
                        {
                            identity.AddClaim(new Claim("id", idClaim.Value));
                        }
                    }
                }
                return Task.CompletedTask;
            },
            OnAuthenticationFailed = context =>
            {
                if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                {
                    context.Response.Headers["Token-Expired"] = "true";
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

// Autoriser le CORS pour le frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.SetIsOriginAllowed(origin => true) // Autoriser toutes les origines en développement
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Activer CORS pour le frontend
app.UseCors("AllowFrontend");

// Configurer les fichiers statiques
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")),
    RequestPath = ""
});

app.UseCors("AllowFrontend");

app.UseAuthentication(); // Ajout de l'authentification
app.UseAuthorization();  // Ajout de l'autorisation

app.MapControllers();

app.Run();


