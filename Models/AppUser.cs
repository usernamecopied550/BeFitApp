using Microsoft.AspNetCore.Identity;


namespace BeFitApp.Models

{
    public class AppUser : IdentityUser
    {
        public string? FullName { get; set; }

        // Optional: If you want to track user’s training sessions
  
    }
}
