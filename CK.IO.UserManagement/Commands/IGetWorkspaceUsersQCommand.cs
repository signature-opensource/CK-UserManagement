using CK.Cris;
using CK.IO.Admin;

namespace CK.IO.UserManagement;

public partial interface IGetWorkspaceUsersQCommand : ICommand<List<IWorkspaceUser>>, ICommandCurrentCulture, ICommandWorkspaceAdmin
{
}
