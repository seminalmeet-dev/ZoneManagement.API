using ZoneManagement.Application.Interfaces;
using ZoneManagement.Application.Services;
using ZoneManagement.Persistence.DependencyInjection;
using ZoneManagement.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

// Application Layer

builder.Services.AddScoped<IZoneService, ZoneService>();

builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<ITitleService, TitleService>();





var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});




// Persistence Layer

builder.Services.AddPersistence();

var app = builder.Build();
app.UseCors("AllowFrontend");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();