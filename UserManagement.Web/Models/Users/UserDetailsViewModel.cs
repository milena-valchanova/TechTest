using UserManagement.Web.Models.Logs;

namespace UserManagement.Web.Models.Users;

public class UserDetailsViewModel : UserListItemViewModel
{
    public required LogEntriesViewModel Logs { get; set; }
}
