using CryptoNanoSystem.Backend.Data;
using Microsoft.EntityFrameworkCore;
using CryptoNanoSystem.Backend.Services;


var builder = WebApplication.CreateBuilder(args);

// EF Core
builder.Services.AddDbContext<CryptoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddHttpClient();
builder.Services.AddScoped<IPortfolioService, PortfolioService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

//CORS VA ACÁ
app.UseCors("AllowFrontend");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
