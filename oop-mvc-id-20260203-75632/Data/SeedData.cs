using Microsoft.AspNetCore.Identity;

namespace oop_mvc_id_20260203_75632.Data
{

    public static class MovieRoles
    {
        public const string Admin = "Admin";
        public const string Member = "Member";
    }


    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {

            using (var scope = serviceProvider.CreateScope())
            {
                var services = scope.ServiceProvider;
                var context = services.GetRequiredService<ApplicationDbContext>();
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

                var roles = new List<IdentityRole>
            {
                new IdentityRole { Name = MovieRoles.Admin },
                new IdentityRole { Name = MovieRoles.Member }
            };

                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role.Name))
                    {
                        await roleManager.CreateAsync(new IdentityRole(role.Name));
                    }
                }

                string adminUserEmail = "admin@movies.com";
                string adminPassword = "Letmein01*";
                string adminUserName = "admin@movies.com";

                if (await userManager.FindByEmailAsync(adminUserEmail) == null)
                {
                    var adminUser = new IdentityUser
                    {
                        UserName = adminUserName,
                        Email = adminUserEmail,
                        EmailConfirmed = true
                    };
                    var result = await userManager.CreateAsync(adminUser, adminPassword);
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(adminUser, MovieRoles.Admin);
                    }
                }





            }



        }
        //public static void InitializeMovies(ApplicationDbContext context)
        //{
        //    // Look for any movies.
        //    if (context.Movie.Any())
        //    {
        //        return;   // DB has been seeded
        //    }
        //    context.Movie.AddRange(
        //        new Models.Movie
        //        {
        //            Title = "The Shawshank Redemption",
        //            Genre = "Drama",
        //            ReleaseYear = 1994
        //        },
        //        new Models.Movie
        //        {
        //            Title = "The Godfather",
        //            Genre = "Crime",
        //            ReleaseYear = 1972
        //        },
        //        new Models.Movie
        //        {
        //            Title = "The Dark Knight",
        //            Genre = "Action",
        //            ReleaseYear = 2008
        //        }
        //    );
        //    context.SaveChanges();
        //}
    }
}
