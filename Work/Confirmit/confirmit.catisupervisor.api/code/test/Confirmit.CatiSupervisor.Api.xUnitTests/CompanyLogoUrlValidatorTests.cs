using Confirmit.CatiSupervisor.Api.Common.Utilities;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xUnitTests
{
    public class CompanyLogoUrlValidatorTests
    {
        [Fact]
        public void ValidateUrlsCorrectly()
        {
            var validator = new CompanyLogoUrlValidator();
            Assert.True(validator.Validate(""));
            Assert.True(validator.Validate("http://www.ya.ru"));
            Assert.True(validator.Validate("http://ya.ru"));
            Assert.True(validator.Validate("http://ya.ru/fdfd/?dss=dsds"));
            Assert.True(validator.Validate("http://ya.ru/?dss=dsds&dsds=1q%"));
            Assert.True(validator.Validate("https://co-osl-devhv/isa/AYFQCDAVIOEQJR/%BA%D0%B0.jpg"));

            Assert.False(validator.Validate(null));
            Assert.False(validator.Validate("www.ya.ru"));
            Assert.False(validator.Validate("http1://co-osl-devhv/isa/AYFQCDAVIOEQJR/%BA%D0%B0.jpg"));
            Assert.False(validator.Validate("javascript:void"));
            Assert.False(validator.Validate("<script>alert();</script>http://www.ya.ru"));
            Assert.False(validator.Validate("http://www.ya.ru<script>alert();</script>"));
            Assert.False(validator.Validate("http://www.ya<script>alert();</script>.ru"));
        }
    }
}
