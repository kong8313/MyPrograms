using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Xml.Linq;
using System.Xml.XPath;
using Confirmit.CatiInterviewer.Api.VoiceXml;
using Confirmit.CatiInterviewer.Api.VoiceXml.Exceptions;
using Confirmit.Extensibility.Sdk.SurveyEngine;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.Api.Services;

public class VoiceXmlService : IVoiceXmlService
{
    private readonly IVoiceXmlGenerator _voiceXmlGenerator;
    private readonly ISurveyHandler _surveyHandler;

    public VoiceXmlService(IVoiceXmlGenerator voiceXmlGenerator, ISurveyHandler surveyHandler)
    {
        _voiceXmlGenerator = voiceXmlGenerator;
        _surveyHandler = surveyHandler;
    }

    public VoiceXmlPageModel RenderPage(VoiceXmlPagePostModel model, bool isInitial)
    {
        NameValueCollection requestVariables;
        if (isInitial)
        {
            requestVariables = new NameValueCollection
            {
                { "__sid__", model.Sid },
                { "__catiinterviewerid", model.InterviewerId.ToString() },
                { "catiinterviewid__", model.InterviewId.ToString() }
            };
        }
        else
        {
            requestVariables = model.Variables.Aggregate(
                new NameValueCollection(), (collection, var) =>
                {
                    collection.Add(var.Name, RemoveSingleQuotationMarksIfNeeded(var.Value));
                    return collection;
                });
        }
        var response = _surveyHandler.PostSurveyPage(model.ProjectId, requestVariables);

        if (response.Status != SurveyPageStatus.Ok)
        {
            throw new SurveyEngineResponseErrorException(response);
        }

        return _voiceXmlGenerator.ToVoiceXmlPageModel(model.CompanyId, model.ProjectId, response.SurveyPage, model.SettingsModel, requestVariables);
    }
    
    private string RemoveSingleQuotationMarksIfNeeded(string value)
    {
        if (value != null && value.Length >= 2 && value.First() == '\'' && value.Last() == '\'')
        {
            return value.Substring(1, value.Length - 2);
        }

        return value;
    }
    
    public KeyValuePair<string, string>[] GetVariablesFromVoiceXml(string voiceXml)
    {
        var doc = XDocument.Parse(voiceXml);

        RemoveNamespaces(doc);

        var formTag = doc.XPathSelectElement("vxml/form");

        if (formTag == null)
        {
            throw new Exception("No valid voice xml found.");
        }

        var variables = formTag.Descendants("var").Select(
            item => new KeyValuePair<string, string>(
                item.Attribute("name").Value,
                item.Attribute("expr").Value)).ToArray();
        return variables;
    }

    private void RemoveNamespaces(XDocument doc)
    {
        foreach (var e in doc.Root.DescendantsAndSelf())
        {
            if (e.Name.Namespace != XNamespace.None)
            {
                e.Name = XNamespace.None.GetName(e.Name.LocalName);
            }

            e.ReplaceAttributes(
                e.Attributes()
                    .Select(
                        a =>
                            a.IsNamespaceDeclaration
                                ? null
                                : a.Name.Namespace != XNamespace.None
                                    ? new XAttribute(XNamespace.None.GetName(a.Name.LocalName), a.Value)
                                    : a));
        }
    }
}