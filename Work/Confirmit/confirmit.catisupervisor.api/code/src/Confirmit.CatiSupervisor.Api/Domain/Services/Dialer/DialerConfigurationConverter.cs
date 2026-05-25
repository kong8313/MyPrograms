using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.Xml.Serialization;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Dialer
{
    public static class DialerConfigurationConverter
    {
        public static string GetDialerConnectionParametersXml(Dictionary<string, string> dialerConnectionParameters)
        {
            var document = new XDocument(
                new XDeclaration("1.0", "UTF-8", null)
            );
            document.AddFirst(new XElement("DialerConnectionParameters",
                dialerConnectionParameters.Select(GetXElement)
            ));
            return string.Concat(document.Declaration.ToString(), document.ToString(SaveOptions.DisableFormatting));
        }
        
        public static string GetDialerSurveyParametersXml(DialerSettingTemplate record)
        {
            var document = new XDocument(
                new XDeclaration("1.0", "UTF-8", null)
            );
            
            var serializer = new XmlSerializer(typeof(List<DialerParameter>), new XmlRootAttribute("DialerSurveyParameters"));
            using (var writer = document.CreateWriter())
            {
                serializer.Serialize(writer, record.DialerSurveyParameters);
                writer.Close();
            }

            return string.Concat(document.Declaration.ToString(), document.ToString(SaveOptions.DisableFormatting));
        }

        private static XElement GetXElement(KeyValuePair<string, string> parameter)
        {
            return new XElement(parameter.Key, parameter.Value);
        }

        public static string GetDialerConfigurationParametersXml(Dictionary<string, string> dialerConfigurationParameters)
        {
            var document = new XDocument(
                new XDeclaration("1.0", "UTF-8", null)
            );
            document.AddFirst(new XElement("DialerConfigurationParameters",
                dialerConfigurationParameters.Select(x => new XElement(x.Key, x.Value))
            ));

            return string.Concat(document.Declaration.ToString(), document.ToString(SaveOptions.DisableFormatting));
        }
        
        public static Dictionary<string, string> GetParams(string parameters)
        {
            var result = new Dictionary<string, string>();

            var document = XDocument.Parse(parameters);

            if (document.Root == null) return result;

            var elements = document.Root.Elements().Select(element => new KeyValuePair<string, string>(
                element.Name.ToString(),
                element.Value
            ));
            foreach (var (key, value) in elements)
            {
                result.Add(key, value);
            }

            return result;
        }
    }
}
