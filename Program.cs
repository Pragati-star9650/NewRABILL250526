using Microsoft.EntityFrameworkCore;
using RABillProject.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Session with 2-hour timeout
builder.Services.AddSession(options =>
{
    options.IdleTimeout        = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly    = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

var app = builder.Build();

// Auto-apply migrations on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    // Ensure UserProjectAccess table exists (added in v12) — SQL Server syntax
    db.Database.ExecuteSqlRaw(@"
        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='UserProjectAccess' AND xtype='U')
        BEGIN
            CREATE TABLE UserProjectAccess (
                Id          INT IDENTITY(1,1) PRIMARY KEY,
                UserId      INT  NOT NULL,
                WorkOrderId INT  NOT NULL,
                CanView     BIT  NOT NULL DEFAULT 1,
                CanEdit     BIT  NOT NULL DEFAULT 0,
                GrantedAt   DATETIME NOT NULL DEFAULT GETDATE(),
                GrantedBy   NVARCHAR(100) NOT NULL DEFAULT '',
                CONSTRAINT UQ_UserProjectAccess UNIQUE (UserId, WorkOrderId)
            );
        END
    ");

    // Add ActivityType column to PropertyTypes if missing (v13)
    db.Database.ExecuteSqlRaw(@"
        IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name='ActivityType' AND Object_ID=Object_ID('PropertyTypes'))
        BEGIN
            ALTER TABLE PropertyTypes ADD ActivityType NVARCHAR(20) NOT NULL DEFAULT 'Kitchen';
        END
    ");
    db.Database.ExecuteSqlRaw(@"
        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='UserProjectPermissions' AND xtype='U')
        BEGIN
            CREATE TABLE UserProjectPermissions (
                Id          INT IDENTITY(1,1) PRIMARY KEY,
                UserId      INT           NOT NULL,
                WorkOrderId INT           NOT NULL,
                Module      NVARCHAR(50)  NOT NULL,
                CanView     BIT           NOT NULL DEFAULT 0,
                CanEdit     BIT           NOT NULL DEFAULT 0,
                CanDelete   BIT           NOT NULL DEFAULT 0,
                GrantedAt   DATETIME      NOT NULL DEFAULT GETDATE(),
                GrantedBy   NVARCHAR(100) NOT NULL DEFAULT '',
                CONSTRAINT UQ_UserProjectPermissions UNIQUE (UserId, WorkOrderId, Module)
            );
        END
    ");
    db.Database.ExecuteSqlRaw(@"
        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='UserPermissions' AND xtype='U')
        BEGIN
            CREATE TABLE UserPermissions (
                Id        INT IDENTITY(1,1) PRIMARY KEY,
                UserId    INT           NOT NULL,
                Module    NVARCHAR(50)  NOT NULL,
                CanView   BIT           NOT NULL DEFAULT 0,
                CanEdit   BIT           NOT NULL DEFAULT 0,
                CanDelete BIT           NOT NULL DEFAULT 0,
                GrantedAt DATETIME      NOT NULL DEFAULT GETDATE(),
                GrantedBy NVARCHAR(100) NOT NULL DEFAULT '',
                CONSTRAINT UQ_UserPermissions UNIQUE (UserId, Module)
            );
        END
    ");

    // Always ensure the default admin account exists with correct credentials
    var adminUser = db.Users.FirstOrDefault(u => u.Username == "admin");
    if (adminUser == null)
    {
        db.Users.Add(new RABillProject.Models.User
        {
            Username = "admin",
            Password = "admin@123",
            Role     = "Admin"
        });
        db.SaveChanges();
    }
    else if (adminUser.Password != "admin@123")
    {
        adminUser.Password = "admin@123";
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

// Auth guard: redirect to login if not authenticated
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value?.ToLower() ?? "";

    // These paths are always accessible (login page + static files)
    bool isPublic = path.StartsWith("/admin/login")
                 || path.StartsWith("/admin/logout")
                 || path.StartsWith("/css")
                 || path.StartsWith("/js")
                 || path.StartsWith("/images")
                 || path.StartsWith("/lib")
                 || path.StartsWith("/favicon")
                 || path.StartsWith("/_framework")
                 || path.StartsWith("/_blazor");

    if (!isPublic && string.IsNullOrEmpty(context.Session.GetString("UserRole")))
    {
        // Return 401 for AJAX/API calls so JS can redirect cleanly instead of
        // silently following the redirect and getting back HTML instead of JSON
        bool isApiCall = context.Request.Headers["X-Requested-With"] == "XMLHttpRequest"
                      || path.Contains("/get")
                      || path.Contains("/save")
                      || path.Contains("/create")
                      || path.Contains("/update")
                      || path.Contains("/set")
                      || path.Contains("/delete")
                      || path.Contains("/clear")
                      || path.Contains("/import");

        if (isApiCall)
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Session expired. Please refresh the page.");
            return;
        }
        context.Response.Redirect("/Admin/Login");
        return;
    }
    await next();
});

// Standard default route — controller/action routing works normally
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
