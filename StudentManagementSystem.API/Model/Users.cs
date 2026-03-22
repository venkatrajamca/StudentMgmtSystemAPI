using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.API.Model
{
    public class Users
    {
        [Key]
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public int CountryId { get; set; }
        public int StateId { get; set; }
        public int CityId { get; set; }
        public string Status { get; set; } = string.Empty;

    }
}
