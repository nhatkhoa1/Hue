using HueResolve.Api.Data;
using HueResolve.Api.Domain;
using HueResolve.Api.Infrastructure.Auth;
using Microsoft.EntityFrameworkCore;

namespace HueResolve.Api.Infrastructure.Seed;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var dbContext = serviceProvider.GetRequiredService<HueResolveDbContext>();
        var passwordHasher = serviceProvider.GetRequiredService<PasswordHasher>();

        await dbContext.Database.EnsureCreatedAsync();

        if (!await dbContext.Roles.AnyAsync())
        {
            dbContext.Roles.Add(new Role { Id = 1, Name = "Admin" });
        }

        if (!await dbContext.Categories.AnyAsync())
        {
            dbContext.Categories.AddRange(
                new Category { Id = 1, Code = "GiaoThong", Name = "Giao thông" },
                new Category { Id = 2, Code = "MoiTruong", Name = "Môi trường" },
                new Category { Id = 3, Code = "HaTang", Name = "Hạ tầng" },
                new Category { Id = 4, Code = "AnNinh", Name = "An ninh" },
                new Category { Id = 5, Code = "Khac", Name = "Khác" });
        }

        if (!await dbContext.AdministrativeAreas.AnyAsync())
        {
            dbContext.AdministrativeAreas.AddRange(
                new AdministrativeArea { DistrictName = "Thành phố Huế", WardName = "Vĩnh Ninh", CenterLatitude = 16.4636d, CenterLongitude = 107.5909d },
                new AdministrativeArea { DistrictName = "Thành phố Huế", WardName = "Phú Hội", CenterLatitude = 16.4660d, CenterLongitude = 107.5954d },
                new AdministrativeArea { DistrictName = "Thành phố Huế", WardName = "An Cựu", CenterLatitude = 16.4528d, CenterLongitude = 107.5932d },
                new AdministrativeArea { DistrictName = "Thành phố Huế", WardName = "Thuận Hòa", CenterLatitude = 16.4745d, CenterLongitude = 107.5732d },
                new AdministrativeArea { DistrictName = "Thành phố Huế", WardName = "Thuận Lộc", CenterLatitude = 16.4759d, CenterLongitude = 107.5815d });
        }

        if (!await dbContext.Users.AnyAsync())
        {
            dbContext.Users.Add(
                new User
                {
                    FullName = "Quản trị viên mặc định",
                    Username = "admin",
                    PasswordHash = passwordHasher.HashPassword("Admin@123"),
                    RoleId = 1
                });
        }

        await dbContext.SaveChangesAsync();
    }
}
