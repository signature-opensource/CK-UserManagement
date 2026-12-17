using CK.Cris;
using CK.IO.Admin;

namespace CK.IO.UserManagement;

public partial interface IGetWorkspaceInvitationDataQCommand : ICommand<IWorkspaceInvitationData>, ICommandCurrentCulture, ICommandWorkspaceAdmin
{
}
