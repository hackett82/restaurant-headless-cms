using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PFChangs.Core.Repositories;
using PFChangs.Core.Services;
using PFChangs.Infrastructure.Data;
using PFChangs.Infrastructure.Repositories;
using PFChangs.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Paste your JWT token here. Obtain it from POST /api/auth/login."
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173", "http://localhost:5174", "http://localhost:5175")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped<IPageRepository, PageRepository>();
builder.Services.AddScoped<IPromotionRepository, PromotionRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<ISearchConfigRepository, SearchConfigRepository>();
builder.Services.AddScoped<ICarouselSlideRepository, CarouselSlideRepository>();
builder.Services.AddScoped<ILtoRepository, LtoRepository>();
builder.Services.AddScoped<IFoodCategoryRepository, FoodCategoryRepository>();

// Services
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthConfigService, AuthConfigService>();

builder.Services.AddScoped<IEmailService, NullEmailService>();
builder.Services.AddScoped<IPunchhService, MockPunchhService>();

builder.Services.AddHttpClient();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IOloService, OloService>();
builder.Services.AddScoped<ISearchService, SearchService>();
builder.Services.AddScoped<ISeedValidationService, SeedValidationService>();

builder.Services.AddHostedService<MigrationHostedService>();

// ── Dual-auth registration (per backend/CLAUDE.md) ────────────────────────────
// Local auth: opt-in for development/testing. Default off — never on in prod.
// Entra ID:   activated by presence of Auth:Entra:TenantId config value.
// Both can be active simultaneously in staging/UAT environments.

var localAuthEnabled = builder.Configuration.GetValue<bool>("Auth:LocalAuthEnabled");
var entraTenantId = builder.Configuration["Auth:Entra:TenantId"];
var entraEnabled = !string.IsNullOrEmpty(entraTenantId);
var jwtSecret = builder.Configuration["Jwt:Secret"];

if (localAuthEnabled && !string.IsNullOrEmpty(jwtSecret))
{
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                ValidIssuer = "pfchangs-local",
                ValidateIssuer = true,
                ValidateAudience = false,
                ClockSkew = TimeSpan.FromMinutes(1)
            };
        });
}
else if (entraEnabled)
{
    // Entra-only: Microsoft.Identity.Web registration goes here when credentials
    // are available. Stub — full implementation requires Auth:Entra:* secrets.
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer();
}
else
{
    builder.Services.AddAuthentication();
}

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
