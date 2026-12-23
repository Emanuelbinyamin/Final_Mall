namespace Clients.Blazor.Services
{
    public enum UserRole
    {
        None,
        Client,
        Manager
    }

    public class UserStateService
    {
        public string Email { get; set; }
        public UserRole? Role { get; set; }
        public bool IsLoggedIn => !string.IsNullOrEmpty(Email) && Role.HasValue;
        public int? HighlightedStoreId { get; set; }
        public int? SelectedClientId { get; set; }
        public int? selectedStoreId { get; set; }
        public string? PageFromThereCame { get; set; }
    }


}
