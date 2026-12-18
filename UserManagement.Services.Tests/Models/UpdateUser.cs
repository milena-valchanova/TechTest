using UserManagement.Services.Models;

namespace UserManagement.Services.Tests.Models;
internal class UpdateUser : CreateUser, IUpdateUser
{
    public long Id { get; set; }
}
