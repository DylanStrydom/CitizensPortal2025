using CitizenPortal.Data;
using CitizenPortal.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

               // Add services to the container
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddTokenProvider<DataProtectorTokenProvider<ApplicationUser>>(TokenOptions.DefaultProvider);

builder.Services.AddControllersWithViews();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.AccessDeniedPath = new PathString("/Home/Dashboard");
    options.LoginPath = new PathString("/Identity/Account/Login");
});

builder.Services.AddTransient<IEmailSender, EmailSender>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddHttpClient();
builder.Services.AddMemoryCache();
builder.Services.AddResponseCaching();
builder.Services.AddResponseCompression();
builder.Services.AddSession();
builder.Services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();

builder.Services.AddMvc().AddRazorPagesOptions(options =>
{
    options.Conventions.AddAreaPageRoute("Identity", "/Account/Login", "");
});

builder.Services.AddRazorPages();

// Configure Serilog
builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .WriteTo.File("Logs-FrontEnd/CitizenPortal-{Date}.txt", rollingInterval: RollingInterval.Day));

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseDatabaseErrorPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// app.UseHttpsRedirection(); // Commented out for development
app.UseStaticFiles();
app.UseResponseCaching();
app.UseResponseCompression();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

// Initialize database and create roles/users (only in development)
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    
    // Ensure database exists (don't delete it!)
    context.Database.EnsureCreated();
    
    // Create roles if they don't exist
    string[] roles = { "Admin", "User", "MunicipalAdmin", "SuperAdmin" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
            Console.WriteLine($"Role '{role}' created successfully!");
        }
    }
    
    // Create admin user if it doesn't exist
    var adminUser = await userManager.FindByEmailAsync("admin@sebata.co.za");
    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = "admin@sebata.co.za",
            Email = "admin@sebata.co.za",
            EmailConfirmed = true,
            MunicipalityName = "Sebata Municipality",
            PhoneNumber = "0123456789",
            PhoneNumberConfirmed = true,
            Title = "Mr",
            Name = "Admin",
            Surname = "User",
            Initials = "A.U",
            IdentificationType = "ID",
            ID_PassportNumber = "1234567890123",
            HomeNumber = "0123456789",
            WorkNumber = "0123456789",
            MobileNumber = "0123456789",
            NonStandAddLine1 = "123 Admin Street",
            NonStandAddLine2 = "Admin Suburb",
            NonStandAddLine3 = "Admin City",
            DeliverySuburb = "Admin Suburb",
            DeliveryTown = "Admin City",
            DeliveryPostalCode = "0001",
            PO_ADDNonStandAddLine1 = "123 Admin Street",
            PO_ADDNonStandAddLine2 = "Admin Suburb",
            PO_ADDNonStandAddLine3 = "Admin City",
            PO_ADDDeliverySuburb = "Admin Suburb",
            PO_ADDDeliveryTown = "Admin City",
            PO_ADDDeliveryPostalCode = "0001"
        };
        
        var result = await userManager.CreateAsync(adminUser, "Admin@2024!");
        if (result.Succeeded)
        {
            // Assign admin role
            await userManager.AddToRoleAsync(adminUser, "Admin");
            await userManager.AddToRoleAsync(adminUser, "SuperAdmin");
            Console.WriteLine("Admin user created successfully!");
        }
    }
    
    // Create municipal admin user
    var municipalAdmin = await userManager.FindByEmailAsync("municipal@sebata.co.za");
    if (municipalAdmin == null)
    {
        municipalAdmin = new ApplicationUser
        {
            UserName = "municipal@sebata.co.za",
            Email = "municipal@sebata.co.za",
            EmailConfirmed = true,
            MunicipalityName = "Sebata Municipality",
            PhoneNumber = "0123456790",
            PhoneNumberConfirmed = true,
            Title = "Mr",
            Name = "Municipal",
            Surname = "Admin",
            Initials = "M.A",
            IdentificationType = "ID",
            ID_PassportNumber = "1234567890124",
            HomeNumber = "0123456790",
            WorkNumber = "0123456790",
            MobileNumber = "0123456790",
            NonStandAddLine1 = "123 Municipal Street",
            NonStandAddLine2 = "Municipal Suburb",
            NonStandAddLine3 = "Municipal City",
            DeliverySuburb = "Municipal Suburb",
            DeliveryTown = "Municipal City",
            DeliveryPostalCode = "0002",
            PO_ADDNonStandAddLine1 = "123 Municipal Street",
            PO_ADDNonStandAddLine2 = "Municipal Suburb",
            PO_ADDNonStandAddLine3 = "Municipal City",
            PO_ADDDeliverySuburb = "Municipal Suburb",
            PO_ADDDeliveryTown = "Municipal City",
            PO_ADDDeliveryPostalCode = "0002"
        };
        
        var result = await userManager.CreateAsync(municipalAdmin, "Municipal@2024!");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(municipalAdmin, "MunicipalAdmin");
            Console.WriteLine("Municipal admin user created successfully!");
        }
    }
    
    // Create regular user
    var regularUser = await userManager.FindByEmailAsync("user@sebata.co.za");
    if (regularUser == null)
    {
        regularUser = new ApplicationUser
        {
            UserName = "user@sebata.co.za",
            Email = "user@sebata.co.za",
            EmailConfirmed = true,
            MunicipalityName = "Sebata Municipality",
            PhoneNumber = "0123456791",
            PhoneNumberConfirmed = true,
            Title = "Mr",
            Name = "Regular",
            Surname = "User",
            Initials = "R.U",
            IdentificationType = "ID",
            ID_PassportNumber = "1234567890125",
            HomeNumber = "0123456791",
            WorkNumber = "0123456791",
            MobileNumber = "0123456791",
            NonStandAddLine1 = "123 User Street",
            NonStandAddLine2 = "User Suburb",
            NonStandAddLine3 = "User City",
            DeliverySuburb = "User Suburb",
            DeliveryTown = "User City",
            DeliveryPostalCode = "0003",
            PO_ADDNonStandAddLine1 = "123 User Street",
            PO_ADDNonStandAddLine2 = "User Suburb",
            PO_ADDNonStandAddLine3 = "User City",
            PO_ADDDeliverySuburb = "User Suburb",
            PO_ADDDeliveryTown = "User City",
            PO_ADDDeliveryPostalCode = "0003"
        };
        
        var result = await userManager.CreateAsync(regularUser, "User@2024!");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(regularUser, "User");
            Console.WriteLine("Regular user created successfully!");
        }
    }
    }
}

app.Run();
