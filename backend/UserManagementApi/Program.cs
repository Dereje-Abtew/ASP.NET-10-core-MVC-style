using Microsoft.EntityFrameworkCore;
using UserManagementApi.Data;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using UserManagementApi.Interfaces;
using UserManagementApi.Services;

var builder = WebApplication.CreateBuilder(args);

// --- 1. የ Services ምዝገባ እዚህ ይጀምራል ---

builder.Services.AddControllers();

// JWT Configuration
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.ASCII.GetBytes(jwtSettings["Key"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        ClockSkew = TimeSpan.Zero
    };
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// *** ወሳኝ ማስተካከያ፡ እነዚህ ከ builder.Build() በፊት መሆን አለባቸው ***
// AutoMapper መመዝገብ
builder.Services.AddAutoMapper(cfg => {
    cfg.AddMaps(AppDomain.CurrentDomain.GetAssemblies());
});

// AuthService መመዝገብ
builder.Services.AddScoped<IAuthService, AuthService>();


// --- 2. አፕሊኬሽኑን መገንባት (Build) ---
var app = builder.Build();


// --- 3. የ Middleware ቅደም ተከተል (ከ Build በኋላ) ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// UseAuthentication ሁልጊዜ ከ UseAuthorization በፊት መሆን አለበት
app.UseAuthentication(); 
app.UseAuthorization();

app.MapControllers();

app.Run();