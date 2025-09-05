namespace UserManagmentAPI.Application.DTOs.Users
{
    public class UserReadDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<GroupMiniDto> Groups { get; set; } = new();
    }
    public class GroupMiniDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
