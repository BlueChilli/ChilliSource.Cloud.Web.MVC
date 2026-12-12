using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Html;

namespace ChilliSource.Cloud.Web.MVC.Tests;

public class HtmlStringExtension_Tests
{
    [Fact]
    public void ToHtmlString_RendersValueWithoutEncoding()
    {
        var html = "<b>Tom &amp; Jerry</b>".ToHtmlString();

        using var writer = new StringWriter();
        html.WriteTo(writer, HtmlEncoder.Default);

        Assert.Equal("<b>Tom &amp; Jerry</b>", writer.ToString());
        Assert.Equal("<b>Tom &amp; Jerry</b>", html.Value);
    }
}
