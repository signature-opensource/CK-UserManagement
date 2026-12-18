using CK.Cris;
using CK.IO.Admin;

namespace CK.IO.UserManagement;

public partial interface IGetUserCreationDataQCommand : ICommand<IUserCreationDataResult>, ICommandCurrentCulture, ICommandPlatformAdmin
{
}
