using Confirmit.CatiInterviewer.Api.VoiceXml.Utils;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.VoiceXml
{
    public class CustomerCrypticFolderTest
    {
        [Fact]
        public void CrypticFolderNamesAreGeneratedCorrectly()
        {
            var target = new CustomerCrypticFolder();

            var companyId = 1;
            var expected = "BDJPFRDMEYBPBKLVADAYFQCDAVIOEQJR"; // For the companyId = 1

            var actual = target.GetName(companyId);

            Assert.Equal(expected, actual);

            companyId = 2;
            expected = "PYAMLMFAKKOYIBEYNHKRJRBIMIEALXOH"; // For the companyId = 2

            actual = target.GetName(companyId);

            Assert.Equal(expected, actual);
        }
    }
}