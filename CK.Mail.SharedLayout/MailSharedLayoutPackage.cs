using CK.Template.Fluid;

namespace CK.Mail.SharedLayout;

/// <summary>
/// Declares this assembly as a contributor of Fluid templates: the shared layout of the e-mails
/// (<c>_DefaultMailLayout.{fr,en}.liquid</c>: a header with the logo, the body, a footer with the company information).
/// </summary>
/// <remarks>
/// The assembly ships only layout templates, no bound Poco model: it has no <c>[FluidTemplate]</c> type that would
/// anchor its discovery, so it declares itself (this is the reason of <see cref="FluidTemplatePackage"/>). A mailer
/// renders its body, then the <c>_DefaultMailLayout</c> template by its name, with the body in <c>{{ bodyHtml }}</c>.
/// </remarks>
[FluidTemplatePackage]
public sealed class MailSharedLayoutPackage : FluidTemplatePackage
{
}
