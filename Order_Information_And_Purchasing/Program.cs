using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Order_Information_And_Purchasing.Application.DTO.FluentValidation;
using Order_Information_And_Purchasing.Application.Mapping;
using Order_Information_And_Purchasing.Application.Services;
using Order_Information_And_Purchasing.Infrastructure.GenericRepository;
using Order_Information_And_Purchasing.Infrastructure.Persistence.Context;
using Order_Information_And_Purchasing.Infrastructure.UnitOfWork;
using Order_Information_And_Purchasing.Presentation;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. VERÝTABANI & ALTYAPI SERVÝSLERÝ
// ==========================================
builder.Services.AddDbContext<OrderDataSystem>(options
    => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ==========================================
// 2. BAÐIMLILIKLARIN ENJEKSÝYONU (IoC)
// ==========================================

// Validasyon entegrasyonu
builder.Services.AddValidatorsFromAssemblyContaining<CreateCustomerValidation>();
builder.Services.AddFluentValidationAutoValidation();

// Mimari katman Servisleri
builder.Services.AddScoped<IService, Service>();
builder.Services.AddScoped<IUnitOfWork,     UnitOfWork>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(EFGenericRepository<>));

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Controllers & JSON Döngü Engelleme (Ýliþkisel tablolar için harika hamle)
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);

builder.Services.AddEndpointsApiExplorer();


// ==========================================
// 3. JWT GÜVENLÝK YAPILANDIRMASI
// ==========================================
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,

            ValidIssuer = builder.Configuration["Token:Issuer"],
            ValidAudience = builder.Configuration["Token:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Token:SecurityKey"]!)),
            ClockSkew = TimeSpan.Zero
        };
    });
builder.Services.AddAuthorization();

// ==========================================
// 4. SWAGGER YAPILANDIRMASI (Temizlendi)
// ==========================================

builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Subscribe_System API",
        Version = "v1"
    });
    // status enumlarýný hafýzaya status olarak attý bundan dolayý dtolarda çakýþma oldu burada onlarý hafýzana fullname örneðin product.status,order.status olarak kaydet dedik
    opt.CustomSchemaIds(type => type.FullName);

    opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Lütfen token alanýna sadece size verilen JWT deðerini yapýþtýrýn. Örnek: 'eyJhbGciOi...'",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });

    opt.AddSecurityRequirement(new OpenApiSecurityRequirement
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
            new string[]{}
        }
    });
});
var app = builder.Build();

// ==========================================
// 5. MIDDLEWARE / ARA KATMAN AKIÞI
// ==========================================

// Global Hata Yönetimi her þeyin üstünde olmalý ki alt katmanlardaki tüm hatalarý yakalasýn
app.UseMiddleware<ExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

// Sýralama Hayatidir: Önce kimlik doðrulanýr (Authentication), sonra yetki (Authorization) kontrol edilir.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
