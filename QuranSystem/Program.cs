using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuranSystem.Data;
using Microsoft.AspNetCore.Identity;
using QuranSystem.DataSeeder; // ⬅️ إضافة التضمين (Using) لمجلد DataSeeder

var builder = WebApplication.CreateBuilder(args);

// ربط DbContext
builder.Services.AddDbContext<QuranSystemContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("QuranSystemContext") ?? throw new InvalidOperationException("Connection string 'QuranSystemContext' not found.")));

// ربط Identity بـ DbContext
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>() // ⬅️ هام: تمكين الأدوار
    .AddEntityFrameworkStores<QuranSystemContext>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// **************** يجب أن يكون UseAuthentication قبل UseAuthorization ****************
app.UseAuthentication();
app.UseAuthorization();

// ⬅️ ******** إضافة سطر التوجيه الضروري هنا ********
app.MapRazorPages();
// *************************************************

// ⬅️ ********* كود تهيئة الأدوار (Seeder) *********
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        // تهيئة الأدوار والمستخدم الأولي
        await RoleInitializer.InitializeAsync(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database with roles.");
    }
}
// *************************************************

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();