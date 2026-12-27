using CustomerSupport.Core.Enums;
using Microsoft.AspNetCore.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
// Alerady provided by thhe Identity : Id, Email And PasswordHash
    public string FullName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; } = false;

    //public UserRole Role { get; set; } = UserRole.Customer;      AspNetUserRoles instead

}