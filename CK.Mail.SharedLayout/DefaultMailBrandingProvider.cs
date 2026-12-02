using CK.AppIdentity;
using CK.Core;
using System.IO;

namespace CK.Mail.SharedLayout;

/// <summary>
/// Default <see cref="IMailBrandingProvider"/>: the branding of a local party is its "MailBranding" feature (see
/// <see cref="MailBrandingFeatureDriver"/>), the defaults of <see cref="MailBrandingConfiguration"/> when it doesn't
/// declare it. It has no inline logo.
/// </summary>
public sealed class DefaultMailBrandingProvider : IMailBrandingProvider
{
    readonly PocoDirectory _pocoDirectory;
    readonly MailBrandingFeatureDriver _driver;

    /// <summary>
    /// Initializes a new <see cref="DefaultMailBrandingProvider"/>.
    /// </summary>
    /// <param name="pocoDirectory">The Poco directory.</param>
    /// <param name="driver">The "MailBranding" feature driver.</param>
    public DefaultMailBrandingProvider( PocoDirectory pocoDirectory, MailBrandingFeatureDriver driver )
    {
        _pocoDirectory = pocoDirectory;
        _driver = driver;
    }

    /// <inheritdoc />
    public IMailBranding GetBranding( ILocalParty party )
    {
        var c = _driver.GetBranding( party );
        return _pocoDirectory.Create<IMailBranding>( b =>
        {
            b.LogoUrl = c.LogoUrl;
            b.BrandName = c.BrandName;
            b.PrimaryColor = c.PrimaryColor;
            b.PrimaryColorHover = c.PrimaryColorHover;
            b.HeaderBackgroundColor = c.HeaderBackgroundColor;
            b.FooterAddress = c.FooterAddress;
            b.FooterPhone = c.FooterPhone;
            b.FooterEmail = c.FooterEmail;
        } );
    }

    /// <inheritdoc />
    public Stream? OpenLogo() => null;

    /// <inheritdoc />
    public string LogoContentId => string.Empty;

    /// <inheritdoc />
    public string LogoContentType => string.Empty;
}
