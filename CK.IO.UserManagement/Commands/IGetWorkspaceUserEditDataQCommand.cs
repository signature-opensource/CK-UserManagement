using CK.Cris;
using CK.IO.Admin;

namespace CK.IO.UserManagement;

public partial interface IGetWorkspaceUserEditDataQCommand : ICommand<IEditWorkspaceUserData>, ICommandCurrentCulture, ICommandWorkspaceUserTarget
{
    public int UserId { get; set; }
}
