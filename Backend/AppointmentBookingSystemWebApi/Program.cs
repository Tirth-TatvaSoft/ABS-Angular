using System.Text;
using AppointmentBookingSystemRepository;
using AppointmentBookingSystemService;
using AppointmentBookingSystemWeb.Extensions;
using AppointmentBookingSystemWeb.Extentions;
using AppointmentBookingSystemWeb.Hub;
using AppointmentBookingSystemWeb.Middleware;
using AppointmentBookingSystemWebApi.Hub;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddControllers();

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
        policy.WithOrigins(builder.Configuration.GetValue<string>("RequestURL:Angular")!,
        builder.Configuration.GetValue<string>("RequestURL:AngularSSR")!)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials()
        );
});


builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]!)
        ),
        ValidateLifetime = true,
        ValidateIssuer = false,
        ValidateAudience = false
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;

            if (!string.IsNullOrEmpty(accessToken) &&
                path.StartsWithSegments("/hubs/notifications"))
            {
                context.Token = accessToken;
            }

            return Task.CompletedTask;
        }
    };
})
.AddCookie()
.AddGoogle(options =>
{
    options.ClientId = builder.Configuration["GoogleLoginCredentials:ClientId"]!;
    options.ClientSecret = builder.Configuration["GoogleLoginCredentials:ClientSecret"]!;
    options.CallbackPath = "/Login/SignInWithGoogle";
});



builder.Services.AddSignalR();
builder.Services.AddSingleton<IUserIdProvider, CustomUserIdProvider>();

var conn = builder.Configuration.GetConnectionString("mydbConnection");
builder.Services.AddDbContext<AppointmentBookingSystemDbContext>(q => q.UseNpgsql(conn));

builder.Services.AddHangfireServer();
builder.Services.AddHangfire(x => x.UsePostgreSqlStorage(conn));


builder.Services.AddProjectServices();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

AppointmentBookingSystemWeb.Extensions.HangfireJobConfigurator.ConfigureRecurringJobs(app.Services);

app.UseStaticFiles();
app.UseHangfireDashboard("/hangfire");
app.UseHttpsRedirection();

app.UseCors("AllowAngular");

app.UseAuthentication();

app.UseAuthorization();


var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();


app.UseHangfireDashboard();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    HangfireJobConfigurator.ConfigureRecurringJobs(services);
}

app.MapControllers();

app.MapHub<NotificationHub>("/hubs/notifications", options =>
{
    options.Transports = HttpTransportType.WebSockets |
                         HttpTransportType.ServerSentEvents |
                         HttpTransportType.LongPolling;
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
