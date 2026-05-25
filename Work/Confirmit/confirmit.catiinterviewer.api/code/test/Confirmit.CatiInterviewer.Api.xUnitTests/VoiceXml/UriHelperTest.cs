using System;
using Confirmit.CatiInterviewer.Api.VoiceXml.Utils;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.VoiceXml
{
    public class UriHelperTest
    {
        [Fact]
        public void MergeUriQuery_IdenticalUris_SameUri()
        {
            var uri1 = new Uri("https://survey.testlab.firmglobal.net/wix/01234/cati_p9159093.aspx?__contenttype=xml&__sid__=A5hRB9KsGQUcXGZIzKjWTUJRxlgxMYjJ_rZVY_cJBTnwmaQjXSk-dGL8g-fx6yUetP2Xx9YWLa8mm4XxbsI4OIdV5ykgRtOjkjgTmNPYL0iSGgJpRg7XskWI7eIicxHO0&l=9");
            var uri2 = new Uri("https://survey.testlab.firmglobal.net/wix/01234/cati_p9159093.aspx?__contenttype=xml&__sid__=A5hRB9KsGQUcXGZIzKjWTUJRxlgxMYjJ_rZVY_cJBTnwmaQjXSk-dGL8g-fx6yUetP2Xx9YWLa8mm4XxbsI4OIdV5ykgRtOjkjgTmNPYL0iSGgJpRg7XskWI7eIicxHO0&l=9");

            var merged = uri1.MergeUriQuery(uri2);

            Assert.Equal(uri1.ToString(), merged.ToString());
        }

        [Fact]
        public void MergeUriQuery_DifferentUris_MergedQuery()
        {
            var uri1 = new Uri("https://survey.testlab.firmglobal.net/wix/01234/cati_p9159093.aspx?__sid__=A5hRB9KsGQUcXGZIzKjWTUJRxlgxMYjJ_rZVY_cJBTnwmaQjXSk-dGL8g-fx6yUetP2Xx9YWLa8mm4XxbsI4OIdV5ykgRtOjkjgTmNPYL0iSGgJpRg7XskWI7eIicxHO0&l=9");
            var uri2 = new Uri("https://survey.testlab.firmglobal.net/wix/cati_p9159093.aspx?__contenttype=xml");

            var merged = uri1.MergeUriQuery(uri2);

            Assert.Equal("https://survey.testlab.firmglobal.net/wix/01234/cati_p9159093.aspx?__sid__=A5hRB9KsGQUcXGZIzKjWTUJRxlgxMYjJ_rZVY_cJBTnwmaQjXSk-dGL8g-fx6yUetP2Xx9YWLa8mm4XxbsI4OIdV5ykgRtOjkjgTmNPYL0iSGgJpRg7XskWI7eIicxHO0&l=9&__contenttype=xml", merged.ToString());
        }
    }
}