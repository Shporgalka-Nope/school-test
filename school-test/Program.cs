using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using school_test.Data;
using school_test.Data.Consts;
using school_test.Data.Tokens;
using school_test.Models;
using school_test.Services.AnswerOptions;
using school_test.Services.AttemptService;
using school_test.Services.Authorization;
using school_test.Services.Email;
using school_test.Services.Questions;
using school_test.Services.Templates;
using school_test.Services.Tests;
using school_test.Services.Token;
using school_test.Services.User;
using System.Reflection;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
// Cors
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "_clientPolicy",
        policy =>
        {
            policy.WithOrigins(builder.Configuration.GetValue<string>("Cors:ClientAddress") 
                ?? throw new Exception("Client address is not set in config file"))
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
        });
});

// JWT authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = JWTAuthOptions.ISSUER,
            ValidateAudience = true,
            ValidAudience = JWTAuthOptions.AUDIENCE,
            ValidateLifetime = true,
            IssuerSigningKey = JWTAuthOptions.GetSymmetricSecurityKey(),
            ValidateIssuerSigningKey = true,

            RoleClaimType = ClaimTypes.Role,
        };
    });
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(SecurityPolicyNamesConsts.onlyTeacherAndAdmin, policy =>
    {
        policy.RequireRole(RoleNamesConsts.Teacher, RoleNamesConsts.Admin);
    });

// Identity
builder.Services.Configure<IdentityOptions>(options => 
{ 
    options.User.RequireUniqueEmail = true; 
});
builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 3;
    options.Password.RequiredUniqueChars = 0;
})
    .AddRoles<ApplicationRole>()
    .AddEntityFrameworkStores<ApplicationDBContext>()
    .AddDefaultTokenProviders();


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "OnlyTest API",
        Description = "API для платформы тестирования OnlyTest",
    });

    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});
builder.Services.AddProblemDetails();

// Custom services
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ITemplatesService, TemplatesService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITestService, TestService>();
builder.Services.AddScoped<IQuestionService, QuestionService>();
builder.Services.AddScoped<IAnswerOptionService, AnswerOptionService>();
builder.Services.AddScoped<IAttemptService, AttemptService>();

var app = builder.Build();

// Seeding
using (IServiceScope scope = app.Services.CreateScope())
{
    IServiceProvider services = scope.ServiceProvider;
    try
    {
        ApplicationDBContext context = services.GetRequiredService<ApplicationDBContext>();
        UserManager<ApplicationUser> userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        RoleManager<ApplicationRole> roleManager = services.GetRequiredService<RoleManager<ApplicationRole>>();
        IConfiguration config = services.GetRequiredService<IConfiguration>();
        await context.Database.MigrateAsync();
        await SeedingInitialiser.SeedAsync(context, userManager, config, roleManager);
    }
    catch (Exception ex)
    {
        ILogger logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogCritical(ex, "Startup seeding error");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();


    // Removed due to replacement of Scalar with Swagger
    //app.MapOpenApi();
    //app.MapScalarApiReference();
}

app.Use(async (context, next) =>
{
    Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] {context.Request.Method} {context.Request.Path}{context.Request.QueryString}");
    await next();
});


app.UseHttpsRedirection();
app.UseCors("_clientPolicy" );
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
