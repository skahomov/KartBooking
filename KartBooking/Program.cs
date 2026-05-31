/*
 * =============================================================================
 * KARTING BOOKING API — МИНИМАЛЬНЫЙ API ДЛЯ БРОНИРОВАНИЯ КАРТИНГА
 * =============================================================================
 *
 * Архитектура:
 * - Models      : сущности (Customer, Track, Kart, Booking)
 * - DTO         : запросы и ответы API
 * - Database    : KartingDbContext (EF Core + PostgreSQL)
 * - Services    : бизнес-логика (CustomerService, TrackService, KartService, BookingService)
 * - Mapping     : маппер домен → DTO
 * - Endpoints   : группы эндпоинтов (Customers, Tracks, Karts, Bookings)
 *
 * Реализованы операции:
 * - CRUD для клиентов, треков, картов и бронирований
 * - Частичное обновление (PATCH)
 * - Отмена бронирования
 * - Поиск бронирований по различным критериям
 * - Валидация временных слотов (минуты 00,15,30,45) на уровне сервиса
 * - Проверка уникальности бронирования в коде (без UNIQUE CONSTRAINT в БД)
 */

using KartBooking.api;
using KartBooking.database;
using KartBooking.dto;
using KartBooking.interfaces;
using KartBooking.services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------------------
// SWAGGER / OPENAPI
// -----------------------------------------------------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Karting Booking API",
        Version = "v1",
        Description = "API для бронирования картинга: клиенты, треки, карты, бронирования."
    });
});

// -----------------------------------------------------------------------------
// DATABASE (EF Core + PostgreSQL)
// -----------------------------------------------------------------------------
var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("Строка подключения 'Postgres' не найдена.");

builder.Services.AddDbContext<KartingDbContext>(options =>
    options.UseNpgsql(connectionString));

// -----------------------------------------------------------------------------
// СЕРВИСЫ И МАППЕР
// -----------------------------------------------------------------------------
builder.Services.AddScoped<IMapper, Mapper>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ITrackService, TrackService>();
builder.Services.AddScoped<IKartService, KartService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IStatisticsService, StatisticsService>();

var app = builder.Build();

// -----------------------------------------------------------------------------
// ПОДГОТОВКА БД В РЕЖИМЕ РАЗРАБОТКИ
// -----------------------------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<KartingDbContext>();
        await db.Database.EnsureCreatedAsync(); // создаст БД и таблицы, если их нет
    }

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Karting Booking API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

// -----------------------------------------------------------------------------
// ГРУППИРОВКА ЭНДПОИНТОВ
// -----------------------------------------------------------------------------
var api = app.MapGroup("/api");
api.MapCustomersEndpoints();
api.MapTracksEndpoints();
api.MapKartsEndpoints();
api.MapBookingsEndpoints();
api.MapStatisticsEndpoints();

// Корневой эндпоинт
app.MapGet("/", () => Results.Ok(new
{
    message = "Karting Booking API работает. Откройте /swagger для документации."
}));

await app.RunAsync();