using Domain_Models;
using InfraStructure.DIConfiguration;
using Microsoft.EntityFrameworkCore;
using System.IO;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//dependency injections register
ServiceModules.Regsiter(builder.Services);

//Db context class register
var connectionString = builder.Configuration.GetConnectionString("RoyalYorkDatabase") ?? "Data Source=royalyork.db";
builder.Services.AddDbContext<RealEstateContext>(x => x.UseSqlite(connectionString));

//register session
builder.Services.AddSession(options =>
{
	options.IdleTimeout = TimeSpan.FromMinutes(20); // Session timeout period
													// Add other session options here if needed
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RealEstateContext>();
    db.Database.EnsureCreated();
    EnsureOperationsTables(db);
    SeedDatabase(db);
}

EnsureDemoPropertyImages(app.Environment);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

static void EnsureDemoPropertyImages(IWebHostEnvironment environment)
{
    var sourceDirectory = Path.Combine(environment.WebRootPath, "theme", "img");
    var targetDirectory = Path.Combine(environment.WebRootPath, "images");
    Directory.CreateDirectory(targetDirectory);

    var placeholders = new[]
    {
        "property-1.jpg",
        "property-2.jpg",
        "property-3.jpg",
        "property-4.jpg",
        "property-5.jpg",
        "property-6.jpg"
    };

    foreach (var fileName in placeholders)
    {
        var sourcePath = Path.Combine(sourceDirectory, fileName);
        var targetPath = Path.Combine(targetDirectory, fileName);

        if (File.Exists(sourcePath) && !File.Exists(targetPath))
        {
            File.Copy(sourcePath, targetPath);
        }
    }
}

static void SeedDatabase(RealEstateContext db)
{
    if (!db.Types.Any())
    {
        db.Types.AddRange(
            new Domain_Models.Type { Id = 1, Type1 = "Apartment" },
            new Domain_Models.Type { Id = 2, Type1 = "Villa" },
            new Domain_Models.Type { Id = 3, Type1 = "Home" },
            new Domain_Models.Type { Id = 4, Type1 = "Town House" },
            new Domain_Models.Type { Id = 5, Type1 = "Building" },
            new Domain_Models.Type { Id = 6, Type1 = "Office" }
        );
    }

    if (!db.Choises.Any())
    {
        db.Choises.AddRange(
            new Choise { Id = 1, Choise1 = "Sale" },
            new Choise { Id = 2, Choise1 = "Rent" }
        );
    }

    SeedOwners(db);
    SeedProperties(db);
    SeedMaintenanceTickets(db);
    SeedLeaseAgreements(db);
    SeedPaymentRecords(db);

    db.SaveChanges();
}

static void EnsureOperationsTables(RealEstateContext db)
{
    db.Database.ExecuteSqlRaw(
        @"CREATE TABLE IF NOT EXISTS ShowingRequest (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            propertyId INTEGER NOT NULL,
            visitorName TEXT NOT NULL,
            visitorEmail TEXT NOT NULL,
            visitorPhone TEXT NOT NULL,
            preferredDate TEXT NOT NULL,
            preferredTime TEXT NOT NULL,
            notes TEXT NULL,
            status TEXT NOT NULL,
            requestedOn TEXT NOT NULL,
            FOREIGN KEY(propertyId) REFERENCES Property(id) ON DELETE CASCADE
        );");

    db.Database.ExecuteSqlRaw(
        @"CREATE TABLE IF NOT EXISTS MaintenanceTicket (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            ticketCode TEXT NOT NULL,
            propertyId INTEGER NOT NULL,
            requesterName TEXT NOT NULL,
            requesterEmail TEXT NOT NULL,
            issueType TEXT NOT NULL,
            description TEXT NULL,
            priority TEXT NOT NULL,
            status TEXT NOT NULL,
            assignedTo TEXT NOT NULL,
            createdOn TEXT NOT NULL,
            updatedOn TEXT NULL,
            FOREIGN KEY(propertyId) REFERENCES Property(id) ON DELETE CASCADE
        );");

    db.Database.ExecuteSqlRaw(
        @"CREATE TABLE IF NOT EXISTS LeaseAgreement (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            agreementCode TEXT NOT NULL,
            propertyId INTEGER NOT NULL,
            tenantName TEXT NOT NULL,
            startDate TEXT NOT NULL,
            endDate TEXT NOT NULL,
            monthlyRent REAL NOT NULL,
            status TEXT NOT NULL,
            createdOn TEXT NOT NULL,
            FOREIGN KEY(propertyId) REFERENCES Property(id) ON DELETE CASCADE
        );");

    db.Database.ExecuteSqlRaw(
        @"CREATE TABLE IF NOT EXISTS PaymentRecord (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            propertyId INTEGER NOT NULL,
            tenantName TEXT NOT NULL,
            amount REAL NOT NULL,
            method TEXT NOT NULL,
            status TEXT NOT NULL,
            dueDate TEXT NOT NULL,
            paidOn TEXT NULL,
            FOREIGN KEY(propertyId) REFERENCES Property(id) ON DELETE CASCADE
        );");
}

static void SeedOwners(RealEstateContext db)
{
    var ownersToSeed = new[]
    {
        new Owner { FirstName = "Royal", LastName = "York", Email = "owner@royalyork.test", Contact = "555-0100", Password = "Password123" },
        new Owner { FirstName = "Ariana", LastName = "Stone", Email = "admin@royalyork.test", Contact = "555-0101", Password = "Password123" },
        new Owner { FirstName = "Mason", LastName = "Reed", Email = "manager@royalyork.test", Contact = "555-0102", Password = "Password123" },
        new Owner { FirstName = "Chloe", LastName = "Hart", Email = "tenant@royalyork.test", Contact = "555-0103", Password = "Password123" }
    };

    foreach (var owner in ownersToSeed)
    {
        if (!db.Owners.Any(o => o.Email == owner.Email))
        {
            db.Owners.Add(owner);
        }
    }

    db.SaveChanges();
}

static void SeedProperties(RealEstateContext db)
{
    var primaryOwnerId = db.Owners.Where(o => o.Email == "owner@royalyork.test").Select(o => o.Id).FirstOrDefault();
    if (primaryOwnerId == 0)
    {
        primaryOwnerId = db.Owners.Select(o => o.Id).First();
    }

    var propertiesToSeed = new[]
    {
        new Property { Title = "Royal York Downtown Apartment", Price = 250000, Image = "pic1245028501.jpg", Size = 1200, Baths = 2, Rooms = 3, Address = "Downtown Toronto", ChoiseId = 1, TypeId = 1, OwnerId = primaryOwnerId },
        new Property { Title = "Royal York Family Home", Price = 3400, Image = "pic2245557838.jpg", Size = 1800, Baths = 3, Rooms = 4, Address = "North York", ChoiseId = 2, TypeId = 3, OwnerId = primaryOwnerId },
        new Property { Title = "Royal York Office Suite", Price = 5200, Image = "pic3242928866.jpg", Size = 950, Baths = 1, Rooms = 5, Address = "Mississauga", ChoiseId = 2, TypeId = 6, OwnerId = primaryOwnerId },
        new Property { Title = "Royal York Harbourfront Condo", Price = 410000, Image = "property-1.jpg", Size = 980, Baths = 2, Rooms = 2, Address = "Harbourfront, Toronto", ChoiseId = 1, TypeId = 1, OwnerId = primaryOwnerId },
        new Property { Title = "Royal York Midtown Townhouse", Price = 3900, Image = "property-2.jpg", Size = 1600, Baths = 3, Rooms = 3, Address = "Midtown Toronto", ChoiseId = 2, TypeId = 4, OwnerId = primaryOwnerId },
        new Property { Title = "Royal York Executive Villa", Price = 860000, Image = "property-3.jpg", Size = 3200, Baths = 4, Rooms = 5, Address = "Etobicoke", ChoiseId = 1, TypeId = 2, OwnerId = primaryOwnerId },
        new Property { Title = "Royal York Retail Building", Price = 11000, Image = "property-4.jpg", Size = 2600, Baths = 2, Rooms = 6, Address = "Scarborough", ChoiseId = 2, TypeId = 5, OwnerId = primaryOwnerId },
        new Property { Title = "Royal York Garden Home", Price = 2950, Image = "property-5.jpg", Size = 1450, Baths = 2, Rooms = 3, Address = "Oakville", ChoiseId = 2, TypeId = 3, OwnerId = primaryOwnerId },
        new Property { Title = "Royal York Corporate Workspace", Price = 6400, Image = "property-6.jpg", Size = 1400, Baths = 2, Rooms = 7, Address = "Markham", ChoiseId = 2, TypeId = 6, OwnerId = primaryOwnerId }
    };

    foreach (var property in propertiesToSeed)
    {
        if (!db.Properties.Any(p => p.Title == property.Title))
        {
            db.Properties.Add(property);
        }
    }
}

static void SeedMaintenanceTickets(RealEstateContext db)
{
    if (!db.MaintenanceTickets.Any())
    {
        var properties = db.Properties
            .OrderBy(p => p.Id)
            .Select(p => new { p.Id, p.Title })
            .ToList();

        if (!properties.Any())
        {
            return;
        }

        int ResolvePropertyId(string preferredTitle, int fallbackIndex)
        {
            var exactMatch = properties.FirstOrDefault(p => p.Title == preferredTitle);
            if (exactMatch != null)
            {
                return exactMatch.Id;
            }

            if (fallbackIndex >= 0 && fallbackIndex < properties.Count)
            {
                return properties[fallbackIndex].Id;
            }

            return properties.First().Id;
        }

        var tickets = new List<MaintenanceTicket>
        {
            new()
            {
                TicketCode = "RY-MT-1001",
                PropertyId = ResolvePropertyId("Royal York Downtown Apartment", 0),
                RequesterName = "Chloe Hart",
                RequesterEmail = "tenant@royalyork.test",
                IssueType = "HVAC",
                Description = "Air conditioning is not cooling properly in the living room.",
                Priority = "High",
                Status = "In Progress",
                AssignedTo = "North Star Mechanical",
                CreatedOn = DateTime.UtcNow.AddDays(-3),
                UpdatedOn = DateTime.UtcNow.AddDays(-1)
            },
            new()
            {
                TicketCode = "RY-MT-1002",
                PropertyId = ResolvePropertyId("Royal York Family Home", 1),
                RequesterName = "Royal York",
                RequesterEmail = "owner@royalyork.test",
                IssueType = "Plumbing",
                Description = "Kitchen sink is draining slowly and needs inspection.",
                Priority = "Medium",
                Status = "Open",
                AssignedTo = "Unassigned",
                CreatedOn = DateTime.UtcNow.AddDays(-2)
            },
            new()
            {
                TicketCode = "RY-MT-1003",
                PropertyId = ResolvePropertyId("Royal York Office Suite", 2),
                RequesterName = "Operations Team",
                RequesterEmail = "manager@royalyork.com",
                IssueType = "Lighting",
                Description = "Meeting room lights are flickering intermittently.",
                Priority = "Low",
                Status = "Completed",
                AssignedTo = "Urban Electric",
                CreatedOn = DateTime.UtcNow.AddDays(-6),
                UpdatedOn = DateTime.UtcNow.AddDays(-4)
            }
        };

        db.MaintenanceTickets.AddRange(tickets);
    }
}

static void SeedLeaseAgreements(RealEstateContext db)
{
    if (!db.LeaseAgreements.Any())
    {
        var properties = db.Properties.OrderBy(p => p.Id).Select(p => new { p.Id, p.Title }).ToList();
        if (!properties.Any())
        {
            return;
        }

        int ResolvePropertyId(string preferredTitle, int fallbackIndex)
        {
            var exactMatch = properties.FirstOrDefault(p => p.Title == preferredTitle);
            if (exactMatch != null)
            {
                return exactMatch.Id;
            }

            if (fallbackIndex >= 0 && fallbackIndex < properties.Count)
            {
                return properties[fallbackIndex].Id;
            }

            return properties.First().Id;
        }

        db.LeaseAgreements.AddRange(
            new LeaseAgreement
            {
                AgreementCode = "RY-AGR-201",
                PropertyId = ResolvePropertyId("Royal York Family Home", 1),
                TenantName = "Mia Thompson",
                StartDate = new DateTime(2026, 7, 1),
                EndDate = new DateTime(2027, 6, 30),
                MonthlyRent = 3400m,
                Status = "Draft",
                CreatedOn = DateTime.UtcNow.AddDays(-8)
            },
            new LeaseAgreement
            {
                AgreementCode = "RY-AGR-204",
                PropertyId = ResolvePropertyId("Royal York Office Suite", 2),
                TenantName = "Orbit Labs",
                StartDate = new DateTime(2026, 6, 15),
                EndDate = new DateTime(2028, 6, 14),
                MonthlyRent = 7800m,
                Status = "Sent",
                CreatedOn = DateTime.UtcNow.AddDays(-5)
            },
            new LeaseAgreement
            {
                AgreementCode = "RY-AGR-205",
                PropertyId = ResolvePropertyId("Royal York Harbourfront Condo", 3),
                TenantName = "Ava Chen",
                StartDate = new DateTime(2026, 5, 1),
                EndDate = new DateTime(2027, 4, 30),
                MonthlyRent = 3950m,
                Status = "Signed",
                CreatedOn = DateTime.UtcNow.AddDays(-18)
            }
        );
    }
}

static void SeedPaymentRecords(RealEstateContext db)
{
    if (!db.PaymentRecords.Any())
    {
        var properties = db.Properties.OrderBy(p => p.Id).Select(p => new { p.Id, p.Title }).ToList();
        if (!properties.Any())
        {
            return;
        }

        int ResolvePropertyId(string preferredTitle, int fallbackIndex)
        {
            var exactMatch = properties.FirstOrDefault(p => p.Title == preferredTitle);
            if (exactMatch != null)
            {
                return exactMatch.Id;
            }

            if (fallbackIndex >= 0 && fallbackIndex < properties.Count)
            {
                return properties[fallbackIndex].Id;
            }

            return properties.First().Id;
        }

        db.PaymentRecords.AddRange(
            new PaymentRecord
            {
                PropertyId = ResolvePropertyId("Royal York Downtown Apartment", 0),
                TenantName = "Ava Chen",
                Amount = 3400m,
                Method = "Online Transfer",
                Status = "Paid",
                DueDate = new DateTime(2026, 6, 1),
                PaidOn = new DateTime(2026, 6, 1)
            },
            new PaymentRecord
            {
                PropertyId = ResolvePropertyId("Royal York Family Home", 1),
                TenantName = "Liam Foster",
                Amount = 5200m,
                Method = "Card",
                Status = "Pending",
                DueDate = new DateTime(2026, 6, 10)
            },
            new PaymentRecord
            {
                PropertyId = ResolvePropertyId("Royal York Office Suite", 2),
                TenantName = "Orbit Labs",
                Amount = 7800m,
                Method = "Bank Wire",
                Status = "Processing",
                DueDate = new DateTime(2026, 6, 12)
            }
        );
    }
}
