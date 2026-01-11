using ClientManagementBusiness.Interfaces;
using ClientManagementBusiness.Mappings;
using ClientManagementBusiness.Services;
using ClientManagementRepositories;
using ClientManagementRepositories.Interfaces;
using ClientManagementRepositories.Repositories;
using DataAccessLayer;
using Microsoft.EntityFrameworkCore;
using Serilog;

// ==============================
// Create Builder
// ==============================

var builder = WebApplication.CreateBuilder(args);

// ==============================
// Serilog Configuration
// ==============================

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration) // appsettings.json
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        path: "Logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7
    )
    .CreateLogger();

// استبدال Logging الافتراضي بـ Serilog
builder.Host.UseSerilog();

// ==============================
// Services
// ==============================

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ==============================
// DbContext
// ==============================

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// ==============================
// Repositories
// ==============================

// Generic
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Client
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IClientCategoryARepository, ClientCategoryARepository>();
builder.Services.AddScoped<IClientCategoryBRepository, ClientCategoryBRepository>();
builder.Services.AddScoped<IClientDestinationRepository, ClientDestinationRepository>();

// Lookup
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IGenderRepository, GenderRepository>();
builder.Services.AddScoped<IDestinationRepository, DestinationRepository>();
builder.Services.AddScoped<IGovernmentRepository, GovernmentRepository>();
builder.Services.AddScoped<IAreaRepository, AreaRepository>();

// ==============================
// Business Services
// ==============================

builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<ILookupService, LookupService>();

// ==============================
// Unit Of Work
// ==============================

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ==============================
// AutoMapper
// ==============================

builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

// ==============================
// CORS
// ==============================

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ==============================
// Build App
// ==============================

var app = builder.Build();

// ==============================
// Middleware Pipeline
// ==============================

// ❗ Serilog Request Logging (اختياري بس Professional)
app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// CORS
app.UseCors("AllowAngular");

// HTTPS
app.UseHttpsRedirection();

// 🔜 هنا مكان ExceptionHandlingMiddleware (هتتحط بعد شوية)
// app.UseMiddleware<ExceptionHandlingMiddleware>();

app.MapControllers();

// ==============================
// Run
// ==============================

app.Run();
