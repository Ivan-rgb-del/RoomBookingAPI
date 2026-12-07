using Microsoft.AspNetCore.Identity;
using RoomBooking.Application.Common;

namespace RoomBooking.Infrastructure.Identity
{
    public class RoleSeeder(RoleManager<IdentityRole> roleManager)
    {
        public async Task SeedAsync()
        {
            foreach (var role in new[] { Roles.Admin, Roles.User })
            {
                if (await roleManager.RoleExistsAsync(role))
                {
                    continue;
                }

                var result = await roleManager.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to create role '{role}': {errors}");
                }
            }
        }
    }
}
