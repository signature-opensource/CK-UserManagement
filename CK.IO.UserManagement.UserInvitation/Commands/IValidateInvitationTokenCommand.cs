using CK.Cris;

namespace CK.IO.UserManagement;

public partial interface IValidateInvitationTokenCommand : ICommand<IValidateInvitationTokenResult>, ICommandCurrentCulture
{
    public string Token { get; set; }
}
