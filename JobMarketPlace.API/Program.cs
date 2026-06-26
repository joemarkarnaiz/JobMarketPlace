using FluentValidation;
using FluentValidation.AspNetCore;
using JobMarketPlace.API.Mapping;
using JobMarketPlace.API.Middleware;
using JobMarketPlace.API.Services;
using JobMarketPlace.API.Services.Interfaces;
using JobMarketPlace.API.Validators;
using JobMarketPlace.Persistence.Data;
using JobMarketPlace.Persistence.Interfaces;
using JobMarketPlace.Persistence.Repositories;
using JobMarketPlace.Persistence.Seed;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<MarketplaceDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Services and Repositories
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

builder.Services.AddScoped<IContractorRepository, ContractorRepository>();

builder.Services.AddScoped<IJobRepository, JobRepository>();

builder.Services.AddScoped<IJobOfferRepository, JobOfferRepository>();

builder.Services.AddScoped<ICustomerService, CustomerService>();

builder.Services.AddScoped<IContractorService, ContractorService>();

builder.Services.AddScoped<IJobService, JobService>();

builder.Services.AddScoped<IJobOfferService, JobOfferService>();

builder.Services.AddControllers();

builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddValidatorsFromAssemblyContaining<CreateJobValidator>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddMemoryCache(options =>
{
    options.SizeLimit = 1000;
});

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MarketplaceDbContext>();

    db.Database.Migrate();

    SeedData.Initialize(db);
}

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
