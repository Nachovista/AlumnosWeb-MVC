using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace CodeFirstMVC19_9.Models
{
    public class ApplicationUser : IdentityUser
    {

        [MaxLength(100)] public string? NombreCompleto { get; set; }
    }
}