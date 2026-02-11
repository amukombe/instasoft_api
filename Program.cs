using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using PaymentsAPI.Interfaces;
using PaymentsAPI.Shared.BusinessLogic;
using PaymentsAPI.Shared.Classes;
using PaymentsAPI.Shared.Models;

var builder = WebApplication.CreateBuilder(args);

// ---------------- SERVICES (must be BEFORE Build) ----------------
builder.Services.Configure<MTNSettings>(builder.Configuration.GetSection("MTN"));

builder.Services.AddScoped<JwtTokenGenerator>();
builder.Services.AddScoped<ErrorHandler>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IWalletService, WalletService>();
builder.Services.AddScoped<ProcessPayment>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// ✅ AUTH CONFIG MUST BE HERE (BEFORE Build)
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
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
            ),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization();

// ---------------- BUILD APP (after all services) ----------------
var app = builder.Build();

// ---------------- MIDDLEWARE ----------------
app.UseCors("AllowReact");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication(); // ✅ MUST be before UseAuthorization
app.UseAuthorization();

app.MapControllers();

app.Run();