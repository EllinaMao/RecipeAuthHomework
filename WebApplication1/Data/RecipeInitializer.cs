using WebApplication1.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Data
{
    public class RecipeInitializer
    {
        public static async Task InitializeAsync(ApplicationContext context)
        {
            if (!await context.Recipes.AnyAsync())
            {
                string userId = context.Users.Select(e => e.Id).FirstOrDefault()!;
                int publicVisibilityId = context.RecipeVisibilities
                    .Where(rv => rv.Name == "Public")
                    .Select(rv => rv.Id)
                    .FirstOrDefault();


                if (userId != null && publicVisibilityId > 0)
                {
                    context.Recipes.AddRange(new Recipe[]
                    {
                new Recipe
                    {
                        UserId = userId,
                        Name = "Chicken soup",
                        Description = "This deliciously comforting chicken soup recipe is easy to make with a whole chicken.",
                        RecipeVisibilityId = publicVisibilityId
                    },
                new Recipe
                    {
                        UserId = userId,
                        Name = "French fries",
                        Description = "Learn the secret to making the best homemade French fries from russet potatoes.",
                        RecipeVisibilityId = publicVisibilityId
                    }
                    });
                    await context.SaveChangesAsync();
                }

            }
        }
    }
}
