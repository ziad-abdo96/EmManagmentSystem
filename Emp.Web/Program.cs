using Emp.Application.Interfaces;
using Emp.Application.Services;
using Emp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Emp.Web
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// Add services to the container.
			builder.Services.AddControllersWithViews();

			builder.Services.AddDbContext<AppDbContext>(options =>
				options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

			builder.Services.AddScoped<IEmployeeService, EmployeeService>();

			builder.Services.AddControllersWithViews();

			builder.Services.AddControllersWithViews();
			builder.Services.AddEndpointsApiExplorer(); 
			builder.Services.AddSwaggerGen();         

			var app = builder.Build();

			// Configure the HTTP request pipeline.
			if (app.Environment.IsDevelopment())
			{
				app.UseSwagger();
				app.UseSwaggerUI();
			}
			else
			{
				app.UseExceptionHandler("/Home/Error");
				app.UseHsts();
			}

			app.UseHttpsRedirection();
			app.UseStaticFiles();
			app.UseRouting();
			app.UseAuthorization();
			app.UseHttpsRedirection();
			app.UseStaticFiles();



			app.MapControllerRoute(
				name: "default",
				pattern: "{controller=Employee}/{action=Index}/{id?}");

			app.Run();
		}
	}
}
