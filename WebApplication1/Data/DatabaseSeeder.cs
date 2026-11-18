using SkillHub.Models;

namespace SkillHub.Data
{
    public class DatabaseSeeder
    {
        public static void SeedDatabase(SkillHubContext context)
        {
            // Only seed if database is empty
            if (context.UserAccounts.Any())
                return;

            // Add admin user
            var admin = new UserAccount
            {
                FullName = "System Admin",
                Email = "admin@skillhub.com",
                Password = "Admin123!",
                Role = "Admin",
                Location = "",
                Bio = ""
            };
            context.UserAccounts.Add(admin);
            context.SaveChanges();

            // Add sample users with listings
            var user1 = new UserAccount
            {
                FullName = "Angelica Reyes",
                Email = "angelica@skillhub.com",
                Password = "Pass123!",
                Role = "Professional",
                Location = "",
                Bio = ""
            };
            context.UserAccounts.Add(user1);

            var user2 = new UserAccount
            {
                FullName = "Kristine Bautista",
                Email = "kristine@skillhub.com",
                Password = "Pass123!",
                Role = "Professional",
                Location = "",
                Bio = ""
            };
            context.UserAccounts.Add(user2);

            var user3 = new UserAccount
            {
                FullName = "Paolo Villanueva",
                Email = "paolo@skillhub.com",
                Password = "Pass123!",
                Role = "Professional",
                Location = "",
                Bio = ""
            };
            context.UserAccounts.Add(user3);

            context.SaveChanges();

            // Add sample listings
            var listing1 = new Listing
            {
                OwnerId = user1.Id,
                UserId = user1.Id,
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
                OwnerId = user2.Id,
                UserId = user2.Id,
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
                OwnerId = user3.Id,
                UserId = user3.Id,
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
