namespace phierma_homes.Models
{
    public class UserViewModel
    {
        public UserProfile User { get; set; } = new UserProfile();
        public IEnumerable<UserProfile> UsersList { get; set; } = new List<UserProfile>();
    }
}
