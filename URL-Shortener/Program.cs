using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using URL_Shortener;
using URL_Shortener.Services;
using URL_Shortener.Settings;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using Microsoft.OpenApi;
using System.Text;
using URL_Shortener.Models;
using URL_Shortener.Enums;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "JWT Authorization header using the Bearer scheme."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("bearer", document)] = []
    });
});

builder.Services.AddSingleton<HashidsNet.Hashids>();

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<JwtService>();

var authSettings = builder.Configuration.GetSection(nameof(AuthSettings));
builder.Services
    .Configure<AuthSettings>(authSettings)
    .Configure<CloudflareTurnstileSettings>(builder.Configuration.GetSection(CloudflareTurnstileSettings.SECTION_NAME));

builder.Services.AddHttpClient<TurnstileService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new()
        {
            ValidateIssuerSigningKey = true,
            ValidateAudience = false,
            ValidateIssuer = false,
            ValidateLifetime = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                authSettings.Get<AuthSettings>()!.SecretKey))
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                if (context.Request.Cookies.ContainsKey("access_token"))
                    context.Token = context.Request.Cookies["access_token"];
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddDbContext<AppDbContext>(options =>
{
    var connString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseNpgsql(connString, o => o.EnableRetryOnFailure());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.Map("/", async context => context.Response.Redirect("/swagger"));
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseStaticFiles();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    var retry = db.Database.CreateExecutionStrategy();
    retry.Execute(db.Database.Migrate);

    var admin = db.Users.FirstOrDefault(u => u.Role == UserRoles.Admin);
    if (admin == null)
    {
        var adminSettings = builder.Configuration.GetSection("Admin");
        admin = new User
        {
            Name = adminSettings.GetValue<string>("Username")!,
            Email = adminSettings.GetValue<string>("Email")!,
            Role = UserRoles.Admin,
            RegisterDate = DateTime.UtcNow,
        };
        admin.HashedPassword = new PasswordHasher<User>().HashPassword(admin, adminSettings.GetValue<string>("Password")!);
        db.Users.Add(admin);
        db.SaveChanges();
    }
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
