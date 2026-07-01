using System.Text;
using Book.API.Middleware;
using Book.Common.Mapping;
using Book.DB;
using Book.DB.Tenancy;
using Book.Repository;
using Book.Service.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("HiveConnection")
        ?? builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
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





builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Wiket API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Bearer Authentication with JWT Token"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new List<string>()
        }
    });
});



builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});


builder.Services.AddAutoMapper(typeof(BookAutoMapperProfile));
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentTenantService, CurrentTenantService>();

builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<ClientRepository>();
builder.Services.AddScoped<ServiceRepository>();
builder.Services.AddScoped<BoookRepository>();
builder.Services.AddScoped<VendorProfileRepository>();
builder.Services.AddScoped<RatingRepository>();
builder.Services.AddScoped<serviceAvailabilityRepository>();
builder.Services.AddScoped<BlockedSlotsRepository>();
builder.Services.AddScoped<PasswordResetRepository>();  

builder.Services.AddScoped<AvailabilityRepository>();
builder.Services.AddScoped<BookingManagementRepository>();

builder.Services.AddScoped<BlockedSlotsRepository>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<ClientService>();
builder.Services.AddScoped<ServiceService>();
builder.Services.AddScoped<BookService>();
builder.Services.AddScoped<VendorProfileService>();
builder.Services.AddScoped<RatingService>();
builder.Services.AddScoped<ServiceAvailabilityService>();
builder.Services.AddScoped<BlockedSlotsService>();
builder.Services.AddScoped<BookBaseService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AvailabilityService>();
builder.Services.AddScoped<BookingManagementService>();
builder.Services.AddScoped<EmailService>(); 
builder.Services.AddHttpClient<WhatsAppService>();
builder.Services.AddScoped<WhatsAppService>(); 





var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
});


app.UseCors("AllowAllOrigins");

app.UseHttpsRedirection();
app.UseStaticFiles(); 
app.UseAuthentication();
app.UseMiddleware<TenantResolverMiddleware>();
app.UseAuthorization();

app.MapControllers();


app.Run();


