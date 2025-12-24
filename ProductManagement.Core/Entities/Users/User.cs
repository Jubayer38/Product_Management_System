namespace ProductManagement.Core.Entities.Users
{
    public class User
    {
        public string Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string[] Roles { get; set; } = new string[0];
        public DateTime CreatedAtUtc { get; set; }
    }
}

