using CK.Cris;
using CK.IO.Admin;

namespace CK.IO.UserManagement;

public partial interface IGetWorkspacePendingInvitationsQCommand : ICommand<List<IPendingInvitation>>, ICommandCurrentCulture, ICommandWorkspaceAdmin
{
}
