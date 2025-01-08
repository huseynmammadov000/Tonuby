using Hangfire;
using TonubyExcellApp;
using TonubyExcellApp.Managers.BackgroundJobManager;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDomainServices(builder.Configuration);
builder.Services.AddHangfireService(builder.Configuration);

builder.Services.AddDbContext(builder.Configuration);
builder.Services.AddCorsHandle();
builder.Services.AddAutoMapper(typeof(MappingProfile));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthentication();

app.UseAuthorization();

app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
	Authorization = new[] { new AllowAllAuthorizationFilter() } // Replace with your custom filter
});
app.MapControllers();

app.UseHangfireDashboard();

using (var scope = app.Services.CreateScope())
{
	var scheduler = scope.ServiceProvider.GetRequiredService<HangfireScheduler>();
	scheduler.ScheduleJobs();
}

app.Run();
app.Run();


public class AllowAllAuthorizationFilter : Hangfire.Dashboard.IDashboardAuthorizationFilter
{
	public bool Authorize(Hangfire.Dashboard.DashboardContext context) => true;
}