using CK.Core;
using CK.Cris;
using CK.IO.Admin;

namespace CK.IO.UserManagement;

/// <summary>
/// Creates a workspace user directly (no invitation e-mail): the user is created immediately from its
/// <see cref="UserName"/> and added to the given <see cref="Groups"/> of the current workspace. The core
/// is e-mail-agnostic; sign-in credentials are provisioned as a basic <see cref="Password"/> so the user
/// can log in right away with its <see cref="UserName"/>.
/// </summary>
public partial interface ICreateWorkspaceUserCommand : ICommand<SimpleUserMessage>, ICommandCurrentCulture, ICommandWorkspaceGroups
{
    public string UserName { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int ExtendedCultureId { get; set; }

    /// <summary>
    /// Initial basic-authentication password set for the new user so it can sign in with its
    /// <see cref="UserName"/>. Required.
    /// <para>
    /// It is always posed as a temporary password: the user must choose its own before using the
    /// application (exposed on its profile as <c>IsTemporaryPassword</c>).
    /// </para>
    /// </summary>
    public string Password { get; set; }

    /// <summary>Ids of the workspace groups the new user is added to.</summary>
    public List<int> Groups { get; set; }
}
