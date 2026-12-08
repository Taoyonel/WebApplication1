using SkillHub.Models;

namespace SkillHub.Data
{
    public class DatabaseSeeder
    {
        public static void SeedDatabase(SkillHubContext context)
        {
            // Only seed if the database is empty
            if (context.UserAccounts.Any())
            {
                return;
            }

            // Add admin user
            var admin = new UserAccount
            {
                Id = 1,
                FullName = "System Admin",
                Email = "admin@skillhub.com",
                Password = "Admin123!",
                Role = "Admin",
                Location = "",
                Bio = ""
            };
            context.UserAccounts.Add(admin);

            // Add sample professionals and their listings
            var angelica = new UserAccount
            {
                Id = 2,
                FullName = "Angelica Reyes",
                Email = "angelica@skillhub.com",
                Password = "Pass123!",
                Role = "Professional",
                Location = "",
                Bio = ""
            };
            context.UserAccounts.Add(angelica);

            var kristine = new UserAccount
            {
                Id = 3,
                FullName = "Kristine Bautista",
                Email = "kristine@skillhub.com",
                Password = "Pass123!",
                Role = "Professional",
                Location = "",
                Bio = ""
            };
            context.UserAccounts.Add(kristine);

            var paolo = new UserAccount
            {
                Id = 4,
                FullName = "Paolo Villanueva",
                Email = "paolo@skillhub.com",
                Password = "Pass123!",
                Role = "Professional",
                Location = "",
                Bio = ""
            };
            context.UserAccounts.Add(paolo);

            // Save users first to get their IDs
            context.SaveChanges();

            // Add sample listings
            var listing1 = new Listing
            {
                Id = 1,
                OwnerId = angelica.Id,
                Title = "Mathematics Tutor",
                Description = "I can help with algebra, geometry, and basic calculus.",
                Category = "Education",
                Type = "Tutor",
                HourlyRate = 300,
                Rating = 4.8,
                IsActive = true
            };
            context.Listings.Add(listing1);

            var listing2 = new Listing
            {
                Id = 2,
                OwnerId = kristine.Id,
                Title = "English Language Tutor",
                Description = "Friendly English lessons for speaking, writing, and grammar.",
                Category = "Education",
                Type = "Tutor",
                HourlyRate = 250,
                Rating = 4.7,
                IsActive = true
            };
            context.Listings.Add(listing2);

            var listing3 = new Listing
            {
                Id = 3,
                OwnerId = paolo.Id,
                Title = "Science Tutor",
                Description = "Physics, chemistry, and biology explained in a simple way.",
                Category = "Education",
                Type = "Tutor",
                HourlyRate = 350,
                Rating = 4.8,
                IsActive = true
            };
            context.Listings.Add(listing3);

            context.SaveChanges();
        }
    }
}
