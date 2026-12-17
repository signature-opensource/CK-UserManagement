using CK.Core;

namespace CK.IO.UserManagement;

public partial interface IGetWorkspaceUsersResult : IPoco
{
    public List<IWorkspaceUser> Users { get; set; }
}
