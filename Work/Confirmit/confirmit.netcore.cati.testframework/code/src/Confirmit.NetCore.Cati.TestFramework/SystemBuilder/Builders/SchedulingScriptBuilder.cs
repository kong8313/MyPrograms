using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders.Common;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit.Model;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders
{
    public class SchedulingScriptBuilder : BaseObjectBuilder<SchedulingScript>
    {
        public SchedulingScriptBuilder(TestBuilder builder, TestContext context, SchedulingScript data) : base(builder, context, data)
        {
        }

        public override async Task CreateAsync()
        {
            if (String.IsNullOrEmpty(Data.Name))
                Data.Name = "schedulingScript " + Guid.NewGuid();

            var scheduleId = await Builder.SupervisorApi.CreateSchedulingScript(new CreateSchedulingScriptModel()
            {
                Name = Data.Name,
                Xml = GenerateXml()
            });

            await Builder.SupervisorService.LaunchScheduleAsync(scheduleId);

            Context.SchedulingScripts.TryAdd(Data.Tag, new SchedulingScriptRef(scheduleId, Data));
        }

        public string GenerateXml()
        {
            var CustomParameters = PickCustomParameters();

            // make ShiftTypes
            var shiftTypes = new List<ShiftType>();
            if (Data.Exclusions.Length > 0)
                shiftTypes.Add(new ShiftType(0));
            var ids = new Dictionary<int, int>();
            foreach (Shift shift in Data.Shifts)
            {
                if (ids.ContainsKey(shift.ShiftTypeId))
                    continue;
                ids.Add(shift.ShiftTypeId, shift.ShiftTypeId);
                shiftTypes.Add(new ShiftType(shift.ShiftTypeId));
            }

            string xml = "";

            using (var stream = new MemoryStream())
            {
                // Rules
                var serializer = new XmlSerializer(Data.Rules.GetType());
                serializer.Serialize(stream, Data.Rules);

                //ShiftTypes
                serializer = new XmlSerializer(shiftTypes.GetType());
                serializer.Serialize(stream, shiftTypes);


                //Shifts
                serializer = new XmlSerializer(Data.Shifts.GetType());
                serializer.Serialize(stream, Data.Shifts);

                //Exclusions
                serializer = new XmlSerializer(Data.Exclusions.GetType());
                serializer.Serialize(stream, Data.Exclusions);

                //Custom parameters
                serializer = new XmlSerializer(CustomParameters.GetType());
                serializer.Serialize(stream, CustomParameters);

                stream.Seek(0, SeekOrigin.Begin);
                using (var sr = new StreamReader(stream))
                {
                    xml += sr.ReadToEnd();
                }
            }

            xml = xml.Replace("ArrayOfRule", "Rules").
                Replace("ArrayOfShiftType", "ShiftTypes").
                Replace("ArrayOfShift", "Shifts").
                Replace("ArrayOfExclusion", "Exclusions").
                Replace("ArrayOfCustomParameter", "CustomParameters").
                Replace("<?xml version=\"1.0\" encoding=\"utf-8\"?>", "");

            xml = "<?xml version=\"1.0\"?>" +
                            "<Schedule xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">" +
                                "<Id xsi:nil=\"true\" />" +
                                    "<Name />" + xml;

            xml += @"<CustomScript>
                        <Id>1</Id>
                        <LanguageName>JScript.Net</LanguageName>
                        <Body>" + Data.CustomScript + @"</Body>
                    </CustomScript>
                </Schedule>";


            return xml;
        }

        private CustomParameter[] PickCustomParameters()
        {
            // make CustomParams
            var customParams = new Dictionary<int, CustomParameter>();
            List<CustomParameter> parameters = new List<CustomParameter>(Data.CustomParameters);
            foreach (var param in parameters)
            {
                if (customParams.ContainsKey(param.Id))
                    throw new Exception(String.Format("param with Id = {0} duplicated", param.Id));
                customParams.Add(param.Id, param);
            }

            foreach (var rule in Data.Rules)
                foreach (var subrule in rule.SubRules)
                    foreach (var action in subrule.Actions)
                    {
                        if (action.Parameter.Type == Parameter.ParamType.Parameter)
                        {
                            CustomParameter customParam;
                            if (customParams.TryGetValue(action.CustomParam.Id, out customParam))
                            {
                                if (customParam != action.CustomParam)
                                    throw new Exception("Invalid scheduling script. scheduling script is used two different custom parameters with identical id");
                            }
                            else
                            {
                                customParams.Add(action.CustomParam.Id, action.CustomParam);
                                parameters.Add(action.CustomParam);
                            }
                        }
                    }
            return parameters.ToArray();
        }
    }
}
