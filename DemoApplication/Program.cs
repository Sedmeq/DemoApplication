// fayl: DemoApplication/Program.cs
using DemoApplication.ApplicationService;
using DemoApplication.DomainService;
using DemoApplication.Repo;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Connection string-i konfiqurasiyadan oxu
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Add services to the container.

// EF Core DBContext-i qeydiyyatdan keçir
builder.Services.AddDbContext<DBContext>(options =>
    options.UseSqlServer(connectionString));

// Bütün laylardakı servisləri qeydiyyatdan keçir
builder.Services.AddScoped<IPersonApplicationService, PersonApplicationService>();
builder.Services.AddScoped<IPersonDomainService, PersonDomainService>();
builder.Services.AddScoped<IPersonRepo, PersonRepo>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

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