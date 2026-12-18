using CK.Core;

namespace CK.IO.UserManagement;

public partial interface IValidateInvitationTokenResult : IPoco
{
    public SimpleUserMessage? UserMessage { get; set; }
    public IPendingUser? User { get; set; }
}
