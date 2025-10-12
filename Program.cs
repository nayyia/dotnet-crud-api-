using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using dotnetcrudapi.Data;

var builder = WebApplication.CreateBuilder(args);

// Tambahkan layanan DbContext
builder.Services.AddDbContext<AplikasiDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
   );


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()   // izinkan semua origin (localhost:7136, swagger, dll)
            .AllowAnyMethod()   // izinkan semua metode (GET, POST, PUT, DELETE)
            .AllowAnyHeader();  // izinkan semua header
    });
});

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
