using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniProject_MVC_Movie.Data;

var builder = WebApplication.CreateBuilder(args);

// ----------------------
// Lägg till tjänster
// ----------------------
builder.Services.AddControllersWithViews();

// Registrera DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Lägg till Identity med roller
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AppDbContext>();

// Konfigurera Access Denied
builder.Services.ConfigureApplicationCookie(options =>
{
    options.AccessDeniedPath = "/Home/AccessDenied";
});

var app = builder.Build();

// ----------------------
// Middleware pipeline
// ----------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Movies}/{action=Index}/{id?}");

// ----------------------
// Skapa roller och testanvändare
// ----------------------
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    string[] roles = new[] { "Admin", "User" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    // Admin-användare
    var adminEmail = "liridona.demaj@outlook.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };
        var result = await userManager.CreateAsync(adminUser, "Lexicon123!");
        if (result.Succeeded)
            await userManager.AddToRoleAsync(adminUser, "Admin");
    }

    // User-användare
    var normalEmail = "Mats.lind@outlook.com";
    var normalUser = await userManager.FindByEmailAsync(normalEmail);
    if (normalUser == null)
    {
        normalUser = new IdentityUser
        {
            UserName = normalEmail,
            Email = normalEmail,
            EmailConfirmed = true
        };
        var result = await userManager.CreateAsync(normalUser, "Lexicon123!");
        if (result.Succeeded)
            await userManager.AddToRoleAsync(normalUser, "User");
    }
}

app.Run();
