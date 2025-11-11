
using TEGChallenge.Application.Interfaces;
using TEGChallenge.Application.Services;
using TEGChallenge.Infrastructure.External;
using TEGChallenge.Infrastructure.Repositories;
using TEGChallenge.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using TEGChallenge.Application.Mapping;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("TegEventBrowserDB"));





// Ports/Adapters
builder.Services.AddScoped<IVenueRepository, VenueRepository>();
builder.Services.AddScoped<IEventRepository, EventRepository>();
builder.Services.AddScoped<ISyncCursorRepository, SyncCursorRepository>();
builder.Services.AddScoped<IEventReadService, EventReadService>();
builder.Services.AddScoped<ISyncService, SyncService>();

builder.Services.AddHttpClient<IExternalEventIngestor, ExternalEventIngestor>();

// AutoMapper

builder.Services.AddAutoMapper(cfg => { /*...*/ }, typeof(AppMappingProfile).Assembly);

builder.Services.AddMemoryCache();


// 1) CORS (dev-only: allow local frontends)
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("DevCors", p =>
        p.WithOrigins(
             "http://localhost:3000",
             "http://127.0.0.1:3000",
             "https://localhost:3000",
             "http://localhost",        // if you open index.html via a static server
             "http://127.0.0.1"         // "
        )
        .AllowAnyHeader()
        .AllowAnyMethod()
    // .AllowCredentials() // use ONLY if you send cookies/auth. If you enable this, you must NOT use AllowAnyOrigin.
    );
});

//builder.Services.AddScoped<ISyncService, SyncService>();

// External JSON fetcher
builder.Services.AddHttpClient<IExternalEventIngestor, ExternalEventIngestor>();

builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    o.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 2) Order matters: CORS before auth/endpoints
app.UseCors("DevCors");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
