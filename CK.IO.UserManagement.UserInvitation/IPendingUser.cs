using CK.Core;

namespace CK.IO.UserManagement;

public partial interface IPendingUser : IPoco
{
    public int DefaultXLCID { get; set; }
    public string Email { get; set; }
}
