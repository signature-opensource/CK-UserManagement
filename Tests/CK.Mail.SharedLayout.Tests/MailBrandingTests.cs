using CK.AppIdentity;
using CK.Core;
using CK.Monitoring;
using CK.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NUnit.Framework;
using Shouldly;
using static CK.Testing.MonitorTestHelper;

namespace CK.Mail.SharedLayout.Tests;

/// <summary>
/// The "MailBranding" feature: the branding of the mails of a local party (the root or a tenant domain).
/// </summary>
[TestFixture]
public class MailBrandingTests
{
    static async Task<(ServiceProvider Services, ApplicationIdentityService Service)> StartAsync( Action<MutableConfigurationSection> configure,
                                                                                                  CancellationToken cancel )
    {
        var c = ApplicationIdentityServiceConfiguration.Create( TestHelper.Monitor, c =>
        {
            c["FullName"] = "Mails/$App";
            // Every deployment is strict: an unknown key or an unreadable value is an error.
            c["StrictConfigurationMode"] = "true";
            c["StoreRootPath"] = TestHelper.CleanupFolder( Path.Combine( Path.GetTempPath(), "CK.Mail.SharedLayout.Tests" ) );
            configure( c );
        } ).ShouldNotBeNull();
        var services = new ServiceCollection();
        services.AddApplicationIdentityForTests( c, [typeof( MailBrandingFeatureDriver )] );
        var sp = services.BuildServiceProvider();
        var s = sp.GetRequiredService<ApplicationIdentityService>();
        await ((IHostedService)s).StartAsync( cancel );
        return (sp, s);
    }

    [Test]
    [CancelAfter( 5000 )]
    public async Task each_local_party_has_its_branding_read_along_the_Defaults_Async( CancellationToken cancel )
    {
        var (sp, s) = await StartAsync( c =>
        {
            // The same primary color for every local party, a brand name of its own.
            c["Defaults:MailBranding:PrimaryColor"] = "#009a9c";
            c["Local:MailBranding:BrandName"] = "Mails";
            c["Local:MailBranding:LogoUrl"] = "/logos/mails.png";
            // A tenant domain.
            c["Parties:0:FullName"] = "Acme/$Acme";
            c["Parties:0:Local:MailBranding:BrandName"] = "Acme";
            c["Parties:0:Local:MailBranding:HeaderBackgroundColor"] = "#ffffff";
            // A remote: the feature is a local one, the remotes are ignored.
            c["Parties:1:PartyName"] = "$Front";
        }, cancel );
        await using( sp )
        {
            await s.InitializationTask.WaitAsync( cancel );
            var driver = sp.GetRequiredService<MailBrandingFeatureDriver>();

            var root = driver.GetBranding( s );
            root.BrandName.ShouldBe( "Mails" );
            root.LogoUrl.ShouldBe( "/logos/mails.png" );
            root.PrimaryColor.ShouldBe( "#009a9c" );
            root.HeaderBackgroundColor.ShouldBe( "#1a1c20" );

            var acme = driver.GetBranding( s.TenantDomains.ShouldHaveSingleItem() );
            acme.BrandName.ShouldBe( "Acme" );
            acme.LogoUrl.ShouldBeEmpty();
            acme.PrimaryColor.ShouldBe( "#009a9c" );
            acme.HeaderBackgroundColor.ShouldBe( "#ffffff" );
        }
    }

    [Test]
    [CancelAfter( 5000 )]
    public async Task a_party_that_does_not_declare_the_feature_has_the_default_branding_Async( CancellationToken cancel )
    {
        var (sp, s) = await StartAsync( c => c["Parties:0:FullName"] = "Acme/$Acme", cancel );
        await using( sp )
        {
            await s.InitializationTask.WaitAsync( cancel );
            var driver = sp.GetRequiredService<MailBrandingFeatureDriver>();
            foreach( var party in new ILocalParty[] { s, s.TenantDomains.ShouldHaveSingleItem() } )
            {
                var b = driver.GetBranding( party );
                b.BrandName.ShouldBeEmpty();
                b.LogoUrl.ShouldBeEmpty();
                b.HeaderBackgroundColor.ShouldBe( "#1a1c20" );
            }
        }
    }

    [Test]
    [CancelAfter( 5000 )]
    public async Task an_unknown_key_is_an_error_in_StrictConfigurationMode_Async( CancellationToken cancel )
    {
        using var logs = GrandOutput.Default.ShouldNotBeNull().CreateMemoryCollector( 200 );
        var (sp, s) = await StartAsync( c => c["Local:MailBranding:BrandNme"] = "Mails", cancel );
        await using( sp )
        {
            await Should.ThrowAsync<CKException>( () => s.InitializationTask.WaitAsync( cancel ) );
            var texts = new List<string>();
            for( int i = 0; i < 50 && !texts.Any( t => t.Contains( "MailBranding:BrandNme" ) ); ++i )
            {
                texts.AddRange( logs.ExtractCurrentTexts() );
                await Task.Delay( 20, cancel );
            }
            texts.ShouldContain( t => t.Contains( "MailBranding:BrandNme" ) );
        }
    }
}
