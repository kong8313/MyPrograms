using System;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using YamlDotNet.Serialization;

namespace Confirmit.NetCore.Cati.Framework.ActivityLogging.Model
{
    public class ManagementActivityEventDetails : BaseEventDetails
    {
    }

    public class NoManagementParameters : ManagementActivityEventDetails
    {
    }

    public abstract class BaseManagementActivityEvent<TDetails> where TDetails : ManagementActivityEventDetails, new()
    {
        public ManagementEventCategory Category { get; }
        public DateTime StartTime { get; set; }
        public int ObjectId { get; set; }
        public string ObjectName { get; set; }
        public int? SurveySid { get; set; }
        public string ProjectId { get; set; }
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the additional event parameters
        /// </summary>
        public TDetails Details { get; protected set; }

        protected BaseManagementActivityEvent(ManagementEventCategory category)
        {
            Category = category;
            Details = new TDetails();
        }

        /// <summary>
        /// Serializes the additional event parameters to XML.
        /// </summary>
        /// <returns>String with additional event parameters as XML.</returns>
        internal virtual string DetailsToXml()
        {
            if (IsEmptyDetails()) return null;

            var serializer = new XmlSerializer(typeof(TDetails));

            var namespaces = new XmlSerializerNamespaces();
            namespaces.Add(String.Empty, String.Empty);

            using (var stringWriter = new StringWriter())
            {
                serializer.Serialize(stringWriter, Details, namespaces);
                return stringWriter.ToString();
            }
        }

        /// <summary>
        /// Serializes the additional event parameters to YAML.
        /// </summary>
        internal virtual string DetailsToYaml()
        {
            if (IsEmptyDetails()) return null;

            var serializer = new SerializerBuilder().Build();
            var yaml = serializer.Serialize(Details);

            return yaml;
        }

        private bool IsEmptyDetails()
        {
            var noTimings = (Details.Timings == null) || !Details.Timings.Any();
            var noMessages = (Details.Messages == null) || !Details.Messages.Any();
            var noDetails = typeof(TDetails) == typeof(NoManagementParameters);

            return noDetails && noTimings && noMessages;
        }

        public override string ToString()
        {
            return $"Management activity: {GetType().Name}{GetMessageParameters()}";
        }

        private string GetMessageParameters()
        {
            if (ProjectId != null)
            {
                return !string.IsNullOrEmpty(ProjectId) ? " ProjectId=" + ProjectId : "";
            }
            else
            {
                var id = ObjectId != 0 ? " ID=" + ObjectId : "";
                var name = !string.IsNullOrEmpty(ObjectName) ? " Name=" + ObjectName : "";

                return id + name;
            }
        }
    }
}