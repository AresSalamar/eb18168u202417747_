using Campus.Api.Shared.Domain.Repositories;
using Campus.Api.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Campus.Api.Catalog.Application;
using Campus.Api.Catalog.Infrastructure;
using Campus.Api.Catalog.Interfaces;
using Campus.Api.Enrollments.Application;
using Campus.Api.Enrollments.Infrastructure;
using Campus.Api.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var mysql = builder.Configuration.GetConnectionString("MySql");
    if (string.IsNullOrWhiteSpace(mysql))
        options.UseSqlite("Data Source=campus.db");
    else
        options.UseMySQL(mysql);
});
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<ICourseQueryService, CourseQueryService>();
builder.Services.AddScoped<ICatalogFacade, CatalogFacade>();
builder.Services.AddScoped<ICourseLookup, CatalogAdapter>();
builder.Services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
builder.Services.AddScoped<IEnrollmentCommandService, EnrollmentCommandService>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
}
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
app.MapControllers();
app.Run();

