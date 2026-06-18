using Microsoft.AspNetCore.Identity;
using school_test.Data.Claims;
using school_test.Data.Consts;
using school_test.Models;
using System.Runtime.CompilerServices;
using System.Security.Claims;

namespace school_test.Data
{
    public class SeedingInitialiser
    {
        private static List<Discipline> _disciplines = new List<Discipline>() {
            new Discipline { Title = "Русский язык" },
            new Discipline { Title = "Литература" },
            new Discipline { Title = "Алгебра" },
        };
        private static List<ApplicationRole> _roles = new List<ApplicationRole>()
        {
            new ApplicationRole { Name = RoleNamesConsts.Admin },
            new ApplicationRole { Name = RoleNamesConsts.Teacher },
            new ApplicationRole { Name = RoleNamesConsts.Student }
        };
        public async static Task SeedAsync(
            ApplicationDBContext context, 
            UserManager<ApplicationUser> userManager,
            IConfiguration config,
            RoleManager<ApplicationRole> roleManager)
        {
            if(!context.Disciplines.Any())
            {
                await context.Disciplines.AddRangeAsync(_disciplines);
            }

            if(!roleManager.Roles.Any())
            {
                foreach(ApplicationRole role in _roles)
                {
                    await roleManager.CreateAsync(role);
                }
                
            }

            List<ApplicationUser> adminUsers = (await userManager.GetUsersInRoleAsync(RoleNamesConsts.Admin))
                .ToList();

            if (!adminUsers.Any())
            {
                string? adminEmail = config["Seeding:AdminEmail"];
                if (adminEmail == null) throw new Exception("Admin email not set");

                ApplicationUser seedingAdmin = new()
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    Disciplines = context.Disciplines.ToList()
                };

                IdentityResult result = await userManager.CreateAsync(seedingAdmin, "Admin_1");
                if (!result.Succeeded) 
                {
                    throw new Exception(string.Join($"\n", result.Errors.Select(err => err.Description)));
                }

                result = await userManager.AddToRoleAsync(seedingAdmin, "admin");
                if (!result.Succeeded)
                {
                    throw new Exception(string.Join($"\n", result.Errors.Select(err => err.Description)));
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
