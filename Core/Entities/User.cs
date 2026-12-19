using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = String.Empty;
        public string PasswordHash { get; set; } = String.Empty;
        public string Role { get; set; } = Roles.Student;
    }
    public static class Roles
    {
        public const string Admin = "Admin", Instructor = "Instructor", Student = "Student";
    }
}
