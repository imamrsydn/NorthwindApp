using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Northwind.ViewModel.UserAccount
{
    public class CreateUserAccountDto
    {
        [Required(ErrorMessage = "Username is required")]
        [MaxLength(50, ErrorMessage = "Username must be at most 50 characters")]
        public string Username { get; set; } = string.Empty;
        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; } = string.Empty;
        [Required(ErrorMessage = "Role is required")]
        [AllowedValues("SuperAdmin", "Employee", "Customer", ErrorMessage = "Invalid role specified")]
        public string Role { get; set; } = string.Empty;
        public string? CustomerId { get; set; }
        public int? EmployeeId { get; set; }
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }
    }
}
