using System.Collections.Generic;
using System.Collections.Specialized;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.Api.VoiceXml;
using Confirmit.CatiInterviewer.Api.VoiceXml.Exceptions;
using Confirmit.Extensibility.Sdk.SurveyEngine;
using Confirmit.Extensibility.Sdk.SurveyEngine.RenderingModel;
using Confirmit.CatiInterviewer.Api.VoiceXml.Utils;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Moq;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.VoiceXml;

public class VoiceXmlServiceTest
{
    private VoiceXmlPagePostModel Model;
    public VoiceXmlServiceTest()
    {
        Model = new VoiceXmlPagePostModel
        {
            CompanyId = 1,
            CallId = 1,
            InterviewerId = 1,
            InterviewId = 1,
            ProjectId = "p1",
            Sid = "1",
            Variables = new[]
            {
                new VoiceXmlVariableModel{ Name = "key1", Value = "'1'"},
                new VoiceXmlVariableModel{ Name = "key2", Value = "2"},
                new VoiceXmlVariableModel{ Name = "key3", Value = ""},
                new VoiceXmlVariableModel{ Name = "key4", Value = "'"},
            }
        };
    }
    
    [Fact]
    public void VoiceXmlServiceRenderPageInitial_PageRenderedWithInitialRequestParameters()
    {
        var mockVoiceXmlGenerator = new Mock<IVoiceXmlGenerator>();
        mockVoiceXmlGenerator.Setup(s => s.ToVoiceXmlPageModel(Model.CompanyId, Model.ProjectId, It.IsAny<Page>(), It.IsAny<SettingsModel>(), It.IsAny<NameValueCollection>())).Returns(() => new VoiceXmlPageModel()).Callback<int, string, Page, SettingsModel, NameValueCollection>((companyId, projectId, _, _, reqVars) =>
        {
            Assert.Equal(Model.CompanyId, companyId);
            Assert.Equal(Model.ProjectId, projectId);
            Assert.NotNull(reqVars);
            Assert.Equal(Model.Sid, reqVars["__sid__"]);
            Assert.Equal(Model.InterviewerId.ToString(), reqVars["__catiinterviewerid"]);
            Assert.Equal(Model.InterviewId.ToString(), reqVars["catiinterviewid__"]);
        });
        
        var mockSurveyHandler = new Mock<ISurveyHandler>();
        mockSurveyHandler.Setup(s => s.PostSurveyPage(Model.ProjectId, It.IsAny<NameValueCollection>())).Returns(new SurveyPageResponse()).Callback<string, NameValueCollection>((projectId, reqVars) =>
        {
            Assert.Equal(Model.ProjectId, projectId);
            Assert.NotNull(reqVars);
            Assert.Equal(Model.Sid, reqVars["__sid__"]);
            Assert.Equal(Model.InterviewerId.ToString(), reqVars["__catiinterviewerid"]);
            Assert.Equal(Model.InterviewId.ToString(), reqVars["catiinterviewid__"]);
        });
        new VoiceXmlService(mockVoiceXmlGenerator.Object, mockSurveyHandler.Object).RenderPage(Model, true);
        mockSurveyHandler.Verify(s => s.PostSurveyPage(Model.ProjectId, It.IsAny<NameValueCollection>()), Times.Once);
        mockVoiceXmlGenerator.Verify(s => s.ToVoiceXmlPageModel(Model.CompanyId, Model.ProjectId, It.IsAny<Page>(), It.IsAny<SettingsModel>(), It.IsAny<NameValueCollection>()), Times.Once);
    }
    
    [Fact]
    public void VoiceXmlServiceRenderPageInitial_PageRenderedWithPassedRequestParameters()
    {
        var mockVoiceXmlGenerator = new Mock<IVoiceXmlGenerator>();
        mockVoiceXmlGenerator.Setup(s => s.ToVoiceXmlPageModel(Model.CompanyId, Model.ProjectId, It.IsAny<Page>(), It.IsAny<SettingsModel>(), It.IsAny<NameValueCollection>())).Returns(() => new VoiceXmlPageModel()).Callback<int, string, Page, SettingsModel, NameValueCollection>((companyId, projectId, _, _, reqVars) =>
        {
            Assert.Equal(Model.CompanyId, companyId);
            Assert.Equal(Model.ProjectId, projectId);
            
            Assert.NotNull(reqVars);
            Assert.Equal(Model.Variables.Count, reqVars.Count);
            Assert.Equal("1", reqVars[Model.Variables[0].Name]);
            Assert.Equal(Model.Variables[1].Value, reqVars[Model.Variables[1].Name]);
            Assert.Equal(Model.Variables[2].Value, reqVars[Model.Variables[2].Name]);
            Assert.Equal(Model.Variables[3].Value, reqVars[Model.Variables[3].Name]);
        });
        
        var mockSurveyHandler = new Mock<ISurveyHandler>();
        mockSurveyHandler.Setup(s => s.PostSurveyPage(Model.ProjectId, It.IsAny<NameValueCollection>())).Returns(new SurveyPageResponse()).Callback<string, NameValueCollection>((projectId, reqVars) =>
        {
            Assert.Equal(Model.ProjectId, projectId);
            Assert.NotNull(reqVars);
            Assert.Equal(Model.Variables.Count, reqVars.Count);
            Assert.Equal("1", reqVars[Model.Variables[0].Name]);
            Assert.Equal(Model.Variables[1].Value, reqVars[Model.Variables[1].Name]);
            Assert.Equal(Model.Variables[2].Value, reqVars[Model.Variables[2].Name]);
            Assert.Equal(Model.Variables[3].Value, reqVars[Model.Variables[3].Name]);
        });
        new VoiceXmlService(mockVoiceXmlGenerator.Object, mockSurveyHandler.Object).RenderPage(Model, false);
        mockSurveyHandler.Verify(s => s.PostSurveyPage(Model.ProjectId, It.IsAny<NameValueCollection>()), Times.Once);
        mockVoiceXmlGenerator.Verify(s => s.ToVoiceXmlPageModel(Model.CompanyId, Model.ProjectId, It.IsAny<Page>(), It.IsAny<SettingsModel>(), It.IsAny<NameValueCollection>()), Times.Once);
    }
    
    [Fact]
    public void PostSurveyPageReturnsError_VoiceXmlServiceThrowsSurveyEngineResponseErrorException()
    {
        var mockVoiceXmlGenerator = new Mock<IVoiceXmlGenerator>();
        var mockSurveyHandler = new Mock<ISurveyHandler>();
        mockSurveyHandler.Setup(s => s.PostSurveyPage(Model.ProjectId, It.IsAny<NameValueCollection>()))
            .Returns(new SurveyPageResponse() {Status = SurveyPageStatus.Error});
        Assert.Throws<SurveyEngineResponseErrorException>(() =>
                new VoiceXmlService(mockVoiceXmlGenerator.Object, mockSurveyHandler.Object).RenderPage(Model, false)
        );
    }
}