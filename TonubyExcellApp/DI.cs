using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TonubyExcellApp.Configurations;
using TonubyExcellApp.Data;
using TonubyExcellApp.Managers.BackgroundJobManager;
using TonubyExcellApp.Providers;
using TonubyExcellApp.Services.AuthServices;
using TonubyExcellApp.Services.CategoryCompanyServices;
using TonubyExcellApp.Services.CategoryServices;
using TonubyExcellApp.Services.CompanyServices;
using TonubyExcellApp.Services.CustomerServices;
using TonubyExcellApp.Services.HomeServices;
using TonubyExcellApp.Services.JWT;
using TonubyExcellApp.Services.MeetingServices;
using TonubyExcellApp.Services.Password;
using TonubyExcellApp.Services.PersonalCompanyCategoryServices;
using TonubyExcellApp.Services.ProductServices;
using TonubyExcellApp.Services.PushNotificationServices;
using TonubyExcellApp.Services.UserServices;

namespace TonubyExcellApp;

public static class DI
{
	public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
	{
		var key = Encoding.UTF8.GetBytes(configuration["JWT:Key"]!);

		services.AddAuthentication(options =>
		{
			options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
			options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
		})
		.AddJwtBearer(options =>
		{
			options.TokenValidationParameters = new TokenValidationParameters
			{
				ValidateIssuer = true,
				ValidateAudience = true,
				ValidateLifetime = true,
				ValidateIssuerSigningKey = true,
				ValidIssuer = configuration["JWT:Issuer"],
				ValidAudience = configuration["JWT:Audience"],
				IssuerSigningKey = new SymmetricSecurityKey(key)
			};
		});

		services.AddAuthorization(options =>
		{
			options.AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin"));
		});

		return services;
	}


	public static IServiceCollection AddDomainServices(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddScoped<IUserProvider, UserProvider>();
		services.AddScoped<ITokenService, TokenService>();
		services.AddScoped<IPasswordService, PasswordService>();
		services.AddScoped<IAuthService, AuthService>();
		services.AddScoped<ICategoryService, CategoryService>();
		services.AddScoped<ICustomerService, CustomerService>();
		services.AddScoped<ICheckoutService, CheckoutService>();
		services.AddScoped<IProductService,ProductService>();
		services.AddScoped<ICategoryCompanyService,CategoryCompanyService>();
		services.AddScoped<ICompanyService,CompanyService>();
		services.AddScoped<IUserService,UserService>();
		services.AddScoped<IMeetingService,MeetingService>();
		services.AddScoped<IPushNotificationService,PushNotificationService>();
		services.AddScoped<IHomeService,HomeService>();
		services.AddScoped<IPersonalCompanyCategoryService,PersonalCompanyCategoryService>();


		services.AddScoped<PushNotificationJob>();
		services.AddScoped<HangfireScheduler>();

		var config = new AppConfig
		{
			Email = configuration.GetSection("Email").Value!,
			PublicKey = configuration.GetSection("PublicKey").Value!,
			PrivateKey = configuration.GetSection("PrivateKey").Value!
		};
		services.AddSingleton(config);

		return services;

	}

	public static IServiceCollection AddHangfireService(this IServiceCollection services, IConfiguration configuration)
	{
		var connectionString = configuration.GetConnectionString("Default");

		services.AddHangfire(configuration => configuration
					.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
					.UseSimpleAssemblyNameTypeSerializer()
					.UseRecommendedSerializerSettings()
					.UseSqlServerStorage(connectionString));

		services.AddHangfireServer();

		return services;
	}
	public static IServiceCollection AddDbContext(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddDbContext<AppDbContext>(op => op.UseSqlServer(configuration.GetConnectionString("Default"))
		.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking).EnableSensitiveDataLogging()); 

		return services;
	}


	#region Cors
	public static IServiceCollection AddCorsHandle(this IServiceCollection services)
	{
		services.AddCors(options =>
		{
			options.AddDefaultPolicy(builder =>
			{
				builder.SetIsOriginAllowedToAllowWildcardSubdomains()
					   .WithOrigins("http://localhost:5173", "https://*.digicardsapp.com")
					   .AllowAnyHeader()
					   .AllowAnyMethod()
					   .AllowCredentials();
			});
		});

		return services;
	}
	#endregion

}
