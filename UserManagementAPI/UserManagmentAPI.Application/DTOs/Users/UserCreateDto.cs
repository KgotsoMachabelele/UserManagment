namespace UserManagmentAPI.Application.DTOs.Users
{
    public class UserCreateDto
    {
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public List<int>? GroupIds { get; set; }
    }

}
