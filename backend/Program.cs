using backend.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using backend.Services;



var builder = WebApplication.CreateBuilder(args);

var AllowMyFrontEnd = "_AllowMyFrontEnd";

var allowedOrigins = builder.Configuration
                            .GetSection("CorsSettings:AllowedOrigins")
                            .Get<string[]>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: AllowMyFrontEnd,
                      policy =>
                      {
                          policy.WithOrigins(allowedOrigins) 
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ILeadService, LeadService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddSingleton<IEmailService, EmailService>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();



using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();

    // 1. Aplica migrações pendentes (o "dotnet ef database update")
    context.Database.Migrate(); 

    // 2. Popula os dados (seu DbInitializer)
    DbInitializer.Initialize(context); 
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();

app.UseCors(AllowMyFrontEnd);

app.UseAuthorization();

app.MapControllers();

app.Run();

