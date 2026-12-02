using CricaStudio.Api.Blog;
using Xunit;

namespace CricaStudio.Application.Tests;

public sealed class BlogSeoTests
{
    [Theory]
    [InlineData("https://www.cricastudio.com", "pt", "https://www.cricastudio.com.br")]
    [InlineData("https://www.cricastudio.com.br", "pt", "https://www.cricastudio.com.br")]
    [InlineData("https://www.cricastudio.com.br", "en", "https://www.cricastudio.com")]
    [InlineData("https://www.cricastudio.com", "en", "https://www.cricastudio.com")]
    [InlineData("https://www.cricastudio.com.br", "es", "https://www.cricastudio.com")]
    [InlineData("https://www.cricastudio.com", "es", "https://www.cricastudio.com")]
    [InlineData("http://localhost:5031", "pt", "http://localhost:5031")]
    [InlineData("http://localhost:5031", "en", "http://localhost:5031")]
    public void PreferredOriginDoesNotDependOnTheVisitorHost(string site, string locale, string expected)
    {
        Assert.Equal(expected, BlogHtmlEndpoints.PreferredArticleSite(site, locale));
    }
}
