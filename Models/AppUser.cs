using Microsoft.AspNetCore.Identity;

namespace ANDtr_App.Models;

// One row per account for employees AND customers
// IdentityUser already has Id, UserName, Email, PasswordHash.
public class AppUser : IdentityUser
{
    public string? DisplayName { get; set; }

    //The display name if they have one, otherwise their username
    public string ShownName => string.IsNullOrWhiteSpace(DisplayName) ? UserName ?? "" : DisplayName;
}
