using CK.Cris;
using CK.IO.Admin;

namespace CK.IO.UserManagement;

public partial interface IGetPlatformPendingInvitationsQCommand : ICommand<List<IPendingInvitation>>, ICommandCurrentCulture, ICommandPlatformAdmin
{
}
