using GiftShopApi.Data;
using GiftShopApi.MappingProfiles;
using GiftShopApi.Services;
using GiftShopApi.Services.Interfaces;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Controllers + auto 400 za invalid model
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(opt =>
    {
        opt.InvalidModelStateResponseFactory = ctx =>
        {
            var problemDetails = new ValidationProblemDetails(ctx.ModelState)
            {
                Status = StatusCodes.Status400BadRequest,
                Type = "https://httpstatuses.com/400",
                Title = "Validation error",
                Detail = "Jedno ili više polja nije prošlo validaciju."
            };
            return new BadRequestObjectResult(problemDetails);
        };
    });

// EF
builder.Services.AddDbContext<StoreContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// AutoMapper
builder.Services.AddAutoMapper(typeof(ProductMappingProfile).Assembly);

// DI
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IOrderService, OrderService>();

// JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

// CORS (dozvoli Vite localhost portove)
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", p =>
        p.SetIsOriginAllowed(origin =>
        {
            if (string.IsNullOrWhiteSpace(origin)) return false;
            if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri)) return false;

            bool isLocalhost = uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                               || uri.Host.Equals("127.0.0.1");
            bool isVitePort = uri.Port >= 5173 && uri.Port <= 5177;

            return uri.Scheme == "http" && isLocalhost && isVitePort;
        })
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddAuthorization();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "GiftShopApi", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Unesi: Bearer {tvoj_jwt_token}"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// Stripe key (ako koristiš)
Stripe.StripeConfiguration.ApiKey = builder.Configuration["Stripe:ApiSecret"];

var app = builder.Build();

// Global error handler
app.UseExceptionHandler(a => a.Run(async ctx =>
{
    ctx.Response.ContentType = "application/problem+json";
    var feat = ctx.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
    var status = feat?.Error is UnauthorizedAccessException ? 401 :
                 feat?.Error is ArgumentException ? 400 : 500;

    ctx.Response.StatusCode = status;
    await ctx.Response.WriteAsJsonAsync(new ProblemDetails
    {
        Status = status,
        Title = status == 500 ? "Server error" : feat?.Error.GetType().Name,
        Detail = feat?.Error.Message
    });
}));

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Nemoj forsirati HTTPS dok si na http://localhost:5136
// app.UseHttpsRedirection();

app.UseCors("Frontend");

app.UseAuthentication();
app.UseAuthorization();

// === Static files (wwwroot) + /uploads ======================================
var webRoot = app.Environment.WebRootPath
              ?? Path.Combine(app.Environment.ContentRootPath, "wwwroot");
Directory.CreateDirectory(webRoot);
Directory.CreateDirectory(Path.Combine(webRoot, "uploads"));

app.UseStaticFiles(); // wwwroot

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(webRoot, "uploads")),
    RequestPath = "/uploads"
});
// ============================================================================

app.MapControllers();

// Auto-migracije + seed admin naloga
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var ctx = services.GetRequiredService<StoreContext>();
    await ctx.Database.MigrateAsync();

    if (!await ctx.Users.AnyAsync(u => u.Uloga == "Admin"))
    {
        var hash = BCrypt.Net.BCrypt.HashPassword("Admin123!");
        ctx.Users.Add(new GiftShopApi.Entities.User
        {
            Ime = "Admin",
            Prezime = "Admin",
            Email = "admin@giftshop.local",
            LozinkaHash = hash,
            Uloga = "Admin"
        });
        await ctx.SaveChangesAsync();
    }
}

app.Run();
