using Microsoft.EntityFrameworkCore;
using UmoorSehat.Models;
using UmoorSehat.Services;

namespace UmoorSehat.Data;

public static class AuthSeeder
{
    public const string DefaultAdminUser = "admin";
    public const string DefaultAdminPassword = "Admin@123";

    public static async Task SeedAsync(ApplicationDbContext db)
    {
        // The database may already exist from before login was added; EnsureCreated
        // does not add new tables to an existing database, so create them if missing.
        await db.Database.ExecuteSqlRawAsync(@"
IF OBJECT_ID(N'dbo.Roles', N'U') IS NULL
    CREATE TABLE dbo.Roles (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
        Name nvarchar(100) NOT NULL,
        Description nvarchar(250) NULL,
        IsSystem bit NOT NULL
    );
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Roles_Name')
    CREATE UNIQUE INDEX IX_Roles_Name ON dbo.Roles (Name);

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
    CREATE TABLE dbo.Users (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        UserName nvarchar(100) NOT NULL,
        FullName nvarchar(150) NOT NULL,
        PasswordHash nvarchar(max) NOT NULL,
        IsActive bit NOT NULL,
        CreatedAt datetime2 NOT NULL,
        LastLoginAt datetime2 NULL
    );
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Users_UserName')
    CREATE UNIQUE INDEX IX_Users_UserName ON dbo.Users (UserName);

IF OBJECT_ID(N'dbo.Menus', N'U') IS NULL
    CREATE TABLE dbo.Menus (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Menus PRIMARY KEY,
        [Key] nvarchar(100) NOT NULL,
        Title nvarchar(150) NOT NULL,
        GroupName nvarchar(100) NOT NULL,
        Icon nvarchar(60) NULL,
        SortOrder int NOT NULL,
        IsActive bit NOT NULL
    );
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Menus_Key')
    CREATE UNIQUE INDEX IX_Menus_Key ON dbo.Menus ([Key]);

IF OBJECT_ID(N'dbo.UserRoles', N'U') IS NULL
    CREATE TABLE dbo.UserRoles (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_UserRoles PRIMARY KEY,
        UserId int NOT NULL CONSTRAINT FK_UserRoles_Users_UserId FOREIGN KEY REFERENCES dbo.Users(Id) ON DELETE CASCADE,
        RoleId int NOT NULL CONSTRAINT FK_UserRoles_Roles_RoleId FOREIGN KEY REFERENCES dbo.Roles(Id)
    );
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_UserRoles_UserId_RoleId')
    CREATE UNIQUE INDEX IX_UserRoles_UserId_RoleId ON dbo.UserRoles (UserId, RoleId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_UserRoles_RoleId')
    CREATE INDEX IX_UserRoles_RoleId ON dbo.UserRoles (RoleId);

IF OBJECT_ID(N'dbo.RoleMenus', N'U') IS NULL
    CREATE TABLE dbo.RoleMenus (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_RoleMenus PRIMARY KEY,
        RoleId int NOT NULL CONSTRAINT FK_RoleMenus_Roles_RoleId FOREIGN KEY REFERENCES dbo.Roles(Id) ON DELETE CASCADE,
        MenuId int NOT NULL CONSTRAINT FK_RoleMenus_Menus_MenuId FOREIGN KEY REFERENCES dbo.Menus(Id) ON DELETE CASCADE
    );
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_RoleMenus_RoleId_MenuId')
    CREATE UNIQUE INDEX IX_RoleMenus_RoleId_MenuId ON dbo.RoleMenus (RoleId, MenuId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_RoleMenus_MenuId')
    CREATE INDEX IX_RoleMenus_MenuId ON dbo.RoleMenus (MenuId);
");

        // Menus: add any page from the catalog that is missing.
        var existingKeys = await db.Menus.Select(m => m.Key).ToListAsync();
        var order = 0;
        foreach (var p in PageCatalog.Pages)
        {
            order++;
            if (existingKeys.Contains(p.Key)) continue;
            db.Menus.Add(new Menu { Key = p.Key, Title = p.Title, GroupName = p.Group, Icon = p.Icon, SortOrder = order, IsActive = true });
        }
        await db.SaveChangesAsync();

        var admin = await db.AppRoles.FirstOrDefaultAsync(r => r.IsSystem);
        if (admin == null)
        {
            admin = new AppRole { Name = "Admin", Description = "Full access to all pages", IsSystem = true };
            db.AppRoles.Add(admin);
            await db.SaveChangesAsync();
        }

        if (!await db.AppUsers.AnyAsync())
        {
            var user = new AppUser
            {
                UserName = DefaultAdminUser,
                FullName = "Administrator",
                PasswordHash = PasswordHelper.Hash(DefaultAdminPassword),
                IsActive = true,
                CreatedAt = DateTime.Now
            };
            user.UserRoles.Add(new UserRole { RoleId = admin.Id });
            db.AppUsers.Add(user);
            await db.SaveChangesAsync();
        }
    }
}
