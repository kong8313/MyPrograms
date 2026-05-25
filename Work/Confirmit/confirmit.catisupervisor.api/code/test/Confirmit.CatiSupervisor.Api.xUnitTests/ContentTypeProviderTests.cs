using Confirmit.CatiSupervisor.Api.Infrastructure;

namespace Confirmit.CatiSupervisor.Api.xUnitTests;
using Xunit;

public class ContentTypeProviderTests
{
    private readonly ContentTypeProvider _contentTypeProvider;
    
    public ContentTypeProviderTests()
    {
        _contentTypeProvider = new ContentTypeProvider();
    }

    [Theory]
    [InlineData(".mp3", "audio/mpeg")]
    [InlineData(".wav", "audio/wav")]
    [InlineData(".m4a", "audio/m4a")]
    [InlineData(".m4b", "audio/m4b")]
    [InlineData(".m4p", "audio/m4p")]
    [InlineData("m4r", "audio/x-m4r")]
    [InlineData(".aac", "audio/aac")]
    public void GetMimeType_ReturnsCorrectMimeType_ForValidExtension(string extension, string expectedMimeType)
    {
        string mimeType = _contentTypeProvider.GetMimeType(extension);
        Assert.Equal(expectedMimeType, mimeType);
    }

    [Theory]
    [InlineData(".pdf")]
    [InlineData(".docx")]
    [InlineData(".ppt")]
    public void GetMimeType_ReturnsDefaultMimeType_ForUnknownExtension(string extension)
    {
        string mimeType = _contentTypeProvider.GetMimeType(extension);
        Assert.Equal("application/octet-stream", mimeType);
    }

    [Fact]
    public void GetMimeType_ReturnsDefaultMimeType_ForNullExtension()
    {
        string mimeType = _contentTypeProvider.GetMimeType(null);
        Assert.Equal("application/octet-stream", mimeType);
    }

    [Fact]
    public void GetMimeType_ReturnsDefaultMimeType_ForEmptyExtension()
    {
        string mimeType = _contentTypeProvider.GetMimeType(string.Empty);
        Assert.Equal("application/octet-stream", mimeType);
    }
}