using Microsoft.EntityFrameworkCore;
using XS.Models;

var builder = WebApplication.CreateBuilder(args);

// Thêm kết nối SQL Server
builder.Services.AddDbContext<QlxsContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=ControllerXS}/{action=Index}/{id?}");

app.Run();
