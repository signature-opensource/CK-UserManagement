using CK.AppIdentity;
using CK.Core;
using System.Threading.Tasks;

namespace CK.Mail.SharedLayout;

/// <summary>
/// The opt-in "MailBranding" feature: the branding of the mails of a local party (the <see cref="ApplicationIdentityService"/>
/// or a <see cref="ITenantDomainParty"/>), its <see cref="MailBrandingConfiguration"/>. It is read along the levels: a
/// "Defaults" gives the same branding to every local party below it, a tenant overrides it in its own "Local".
/// <para>
/// The feature is a local one: the remotes are ignored. This driver sets nothing up, it gives the branding of a local
/// party (see <see cref="GetBranding(ILocalParty)"/>).
/// </para>
/// </summary>
[PartyFeature( "MailBranding", LocalOnly = true )]
public sealed class MailBrandingFeatureDriver : ApplicationIdentityFeatureDriver<MailBrandingConfiguration>
{
    static readonly MailBrandingConfiguration _defaults = new();

    /// <summary>
    /// Initializes a new <see cref="MailBrandingFeatureDriver"/>.
    /// </summary>
    /// <param name="s">The identity service.</param>
    public MailBrandingFeatureDriver( ApplicationIdentityService s )
        : base( s )
    {
    }

    /// <summary>
    /// Gets the branding of the mails of a local party: its model when it declares the feature, the defaults of
    /// <see cref="MailBrandingConfiguration"/> otherwise.
    /// </summary>
    /// <param name="party">The local party (the root or a tenant domain).</param>
    /// <returns>The branding.</returns>
    public MailBrandingConfiguration GetBranding( ILocalParty party )
    {
        Throw.CheckNotNullArgument( party );
        return IsAllowedFeature( party ) ? GetModel( party ) : _defaults;
    }

    /// <summary>
    /// Does nothing: the model is read with the party.
    /// </summary>
    /// <param name="context">The setup context.</param>
    /// <returns>True.</returns>
    protected override Task<bool> SetupAsync( FeatureLifetimeContext context ) => Task.FromResult( true );

    /// <summary>
    /// Does nothing: the model of a dynamic tenant is read with it.
    /// </summary>
    /// <param name="context">The setup context.</param>
    /// <param name="party">The dynamic party.</param>
    /// <returns>True.</returns>
    protected override Task<bool> SetupDynamicRemoteAsync( FeatureLifetimeContext context, IOwnedParty party ) => Task.FromResult( true );

    /// <summary>
    /// Does nothing.
    /// </summary>
    /// <param name="context">The teardown context.</param>
    /// <param name="party">The dynamic party.</param>
    /// <returns>The awaitable.</returns>
    protected override Task TeardownDynamicRemoteAsync( FeatureLifetimeContext context, IOwnedParty party ) => Task.CompletedTask;

    /// <summary>
    /// Does nothing.
    /// </summary>
    /// <param name="context">The teardown context.</param>
    /// <returns>The awaitable.</returns>
    protected override Task TeardownAsync( FeatureLifetimeContext context ) => Task.CompletedTask;
}
