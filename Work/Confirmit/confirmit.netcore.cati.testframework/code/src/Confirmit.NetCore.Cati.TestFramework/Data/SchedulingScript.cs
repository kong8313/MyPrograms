using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Serialization;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework.Common;

namespace Confirmit.NetCore.Cati.TestFramework.Data
{
    [Serializable]
    public class Parameter
    {
        [XmlText]
        public string Value { get; set; }


        [XmlIgnore]
        public string Constant
        {
            get
            {
                if (Type == ParamType.Constant)
                    return Value;
                return null;
            }
            set
            {
                Value = value;
                Type = ParamType.Constant;
            }
        }

        [XmlIgnore]
        public int? ParameterID
        {
            get
            {
                if (Type == ParamType.Parameter)
                    return Int32.Parse(Value);
                return null;
            }
            set
            {
                Value = value.ToString();
                Type = ParamType.Parameter;
            }
        }

        [XmlAttribute("Type")]
        public ParamType Type
        {
            get;
            set;
        }

        public enum ParamType
        {
            [XmlEnum("Constant")]
            Constant = 0,
            [XmlEnum("Parameter")]
            Parameter = 1
        }
    }

    public class Action
    {
        public static int _newID = 1;

        public enum Operation
        {
            [XmlEnum("0")]
            Invalidate = 0,
            [XmlEnum("1")]
            SuspendTheInterview = 1,
            [XmlEnum("2")]
            RecallAfterANumberOfMinutes = 2,
            [XmlEnum("3")]
            RecallAfterANumberOfShifts = 3,
            [XmlEnum("4")]
            RecallAfterNumberOfShiftsButChooseRandomTimeWithinShift = 4,
            [XmlEnum("5")]
            FulfillTheSpecifiedAppointment = 5,
            [XmlEnum("6")]
            TerminateTheInterview = 6,
            [XmlEnum("7")]
            RecallOnNextShiftOfSpecifiedType = 7,
            [XmlEnum("8")]
            SetTimeToNOW = 8,
            [XmlEnum("9")]
            RunCustomScript = 9,
            [XmlEnum("10")]
            IncrementQuantityVariable = 10,
            [XmlEnum("11")]
            SpecialIncrementQuantityVariable = 11,
            [XmlEnum("12")]
            DecrementQuantityVariable = 12,
            [XmlEnum("13")]
            SpecialDecrementQuantityVariable = 13,
            [XmlEnum("14")]
            ResetQuantityVariable = 14,
            [XmlEnum("15")]
            SpecialResetQuantityVariable = 15,
            [XmlEnum("16")]
            AssignValueToQuantityVariable = 16,
            [XmlEnum("17")]
            RecallAfterNumberOfShiftsSpecifiedByVariable = 17,
            [XmlEnum("18")]
            AssignFunctionCallResultToVariable = 18,
            [XmlEnum("19")]
            PlaceCallHistoryBookmark = 19,
            [XmlEnum("20")]
            RecallOnNextShiftOfTheTypeSpecifiedByVariable = 20,
            [XmlEnum("21")]
            PlaceCallHistoryBookmarkToNOW = 21,
            [XmlEnum("22")]
            StopExecution = 22,
            [XmlEnum("23")]
            GoTo = 23,
            [XmlEnum("24")]
            AssignVirtualExtension = 24,
            [XmlEnum("25")]
            SetNextRule = 25,
            [XmlEnum("26")]
            SetNewITS = 26,
            [XmlEnum("27")]
            SetNewCallPriority = 27,
            [XmlEnum("28")]
            IncrementPriority = 28,
            [XmlEnum("29")]
            DecrementPriority = 29,
            [XmlEnum("30")]
            AssignResource = 30,
            [XmlEnum("31")]
            SetCallExpirationTimeout = 31,
            [XmlEnum("32")]
            SetRole = 32,
            [XmlEnum("33")]
            SetTimeToCall = 33,
            [XmlEnum("34")]
            SetCallExpirationTime = 34,
            [XmlEnum("35")]
            RecallOnTheSpecificShift = 35,
            [XmlEnum("36")]
            RecallOnTheShiftSpecifiedByVariable = 36,
            [XmlEnum("37")]
            SetShiftType = 37,
            [XmlEnum("38")]
            SetDialingMode = 38,
            [XmlEnum("39")]
            EnableCall = 39,
            [XmlEnum("40")]
            DisableCall = 40,
            [XmlEnum("41")]
            AddAdditionalAssignmentOnGroup = 41,
            [XmlEnum("42")]
            RemoveAssignmentOnGroup = 42,
            [XmlEnum("43")]
            RestorePreviousCallState = 43,
            [XmlEnum("44")]
            AcceptInboundCall = 44
        }

        [XmlElement("Id")]
        public int Id = _newID++;
        [XmlElement("ActionId")]
        public Operation ActionId = Operation.SuspendTheInterview;
        [XmlElement("Filter")]
        public string Filter = "";
        [XmlElement("Enabled")]
        public bool Enabled = true;
        [XmlElement("Description")]
        public string Description = "";
        [XmlElement("ParameterValue")]
        public Parameter Parameter = new Parameter();
        [XmlElement("FilterEnabled")]
        public bool FilterEnabled;
        [XmlIgnore]
        public CustomParameter CustomParam;

        // DO not remove. Need for the tests
        private Action() { }

        public Action(Operation operation)
        {
            ActionId = operation;
        }
        public Action(Operation operation, string paramValue)
        {
            ActionId = operation;
            Parameter.Constant = paramValue;
        }

        public Action(Operation operation, CustomParameter param)
        {
            ActionId = operation;
            Parameter.ParameterID = param.Id;
            CustomParam = param;
        }

        public Action(Operation operation, CustomParameter param, string filter)
        {
            ActionId = operation;
            Parameter.ParameterID = param.Id;
            CustomParam = param;
            Filter = filter;
            FilterEnabled = true;
        }

        public Action(Operation operation, string paramValue, string filter)
        {
            ActionId = operation;
            Parameter.Constant = paramValue;
            Filter = filter;
            FilterEnabled = true;
        }

        public Action(Operation operation, string paramValue, string filter, bool filterEnabled)
        {
            ActionId = operation;
            Parameter.Constant = paramValue;
            Filter = filter;
            FilterEnabled = filterEnabled;
        }
        public Action(Operation operation, string paramValue, string filter, bool filterEnabled, bool actionAnabled)
        {
            ActionId = operation;
            Parameter.Constant = paramValue;
            Filter = filter;
            FilterEnabled = filterEnabled;
            Enabled = actionAnabled;
        }
    }

    public class SubRule
    {
        [XmlElement("Id")]
        public Guid Id = Guid.NewGuid();
        [XmlElement("ItsId")]
        public int ItsId;
        [XmlElement("ShiftTypeId")]
        public int ShiftTypeId;
        [XmlElement("CallState")]
        public int Phase;
        [XmlElement("Filter")]
        public string Filter = "";
        [XmlElement("FilterEnabled")]
        public bool FilterEnabled = true;
        [XmlElement("Description")]
        public string Description = "subrule";
        [XmlArray("SubRuleActions"), XmlArrayItem("SubRuleAction")]
        public List<Action> Actions = new List<Action>();

        public SubRule()
        {

        }
        public SubRule(Action action)
        {
            Actions.Add(action);
        }
        public SubRule(Action action, int itsId, int shiftTypeId, int phase, string filter, bool filterEnabled)
            : this(new List<Action> { action }, itsId, shiftTypeId, phase, filter, filterEnabled)
        {
        }

        public SubRule(IEnumerable<Action> actions, int itsId, int shiftTypeId, int phase, string filter, bool filterEnabled)
        {
            Actions.AddRange(actions);
            ItsId = itsId;
            ShiftTypeId = shiftTypeId;
            Phase = phase;
            Filter = filter;
            FilterEnabled = filterEnabled;
        }

        public SubRule(IEnumerable<Action> actions)
        {
            Actions.AddRange(actions);
        }

        public SubRule(params Action[] actions)
        {
            Actions.AddRange(actions);
        }

        public SubRule(Guid subruleId, IEnumerable<Action> actions)
        {
            Id = subruleId;
            Actions.AddRange(actions);
        }
    }

    [XmlRoot("Rule")]
    public class Rule
    {
        [XmlElement("Id")]
        public Guid Id = Guid.NewGuid();
        [XmlElement("Description")]
        public string Description = "rule";
        [XmlAttribute("SampleUpdate")]
        public bool SampleUpdate = false;
        [XmlArray("SubRules"), XmlArrayItem("SubRule")]
        public List<SubRule> SubRules = new List<SubRule>();

        public Rule()
        {
        }

        public Rule(SubRule subrule)
        {
            SubRules.Add(subrule);
        }

        public Rule(SubRule subrule, string desc)
        {
            Description = desc;
            SubRules.Add(subrule);
        }

        public Rule(SubRule subrule, bool sampleUpdate)
        {
            SampleUpdate = sampleUpdate;
            SubRules.Add(subrule);
        }

        public Rule(SubRule[] subrules)
        {
            SubRules.AddRange(subrules);
        }

        public Rule(Guid ruleId, Action action)
        {
            Id = ruleId;
            SubRules.Add(new SubRule(action));
        }


        public Rule(Guid id, string desc)
        {
            Id = id;
            Description = desc;
        }
    }

    public class ShiftType
    {
        [XmlElement("Id")]
        public int Id;
        [XmlElement("Name")]
        public string Name;
        [XmlElement("ColorInt")]
        public int ColorInt;


        public ShiftType(int id)
        {
            Id = id;
            Name = "shiftType " + id.ToString(CultureInfo.InvariantCulture);
            ColorInt = 0;
        }
        public ShiftType()
        {

        }
    }

    public class ShiftTimezone
    {
        [XmlElement("Id")]
        public int? Id;

        [XmlRoot("Data")]
        public class TimezoneData
        {
            [XmlElement("StartDayOfWeek")]
            public DayOfWeek StartDayOfWeek;
            [XmlElement("StartTime")]
            public string StartTime;
            [XmlElement("EndDayOfWeek")]
            public DayOfWeek EndDayOfWeek;
            [XmlElement("EndTime")]
            public string EndTime;
        }

        public TimezoneData Data = new TimezoneData();

        public ShiftTimezone(int? id, string start, string end)
        {
            Id = id;
            Data.StartTime = TimeSpanToTime(start, out Data.StartDayOfWeek);
            Data.EndTime = TimeSpanToTime(end, out Data.EndDayOfWeek);
        }

        public string TimeSpanToTime(string spanFormat, out DayOfWeek dayOfWeek)
        {
            TimeSpan span = TimeSpan.Parse(spanFormat);
            dayOfWeek = (DayOfWeek)span.Days;

            return span.Hours.ToString("00") + ":" + span.Minutes.ToString("00") + ":" + span.Seconds.ToString("00");
        }
        public ShiftTimezone()
        {

        }
    }

    [XmlRoot("Shift")]
    public class Shift
    {
        [XmlElement("Id")]
        public int Id;
        [XmlElement("ShiftTypeId")]
        public int ShiftTypeId;
        [XmlArray("Timezones"), XmlArrayItem("Timezone")]
        public List<ShiftTimezone> Timezones = new List<ShiftTimezone>();

        public Shift(int id, int typeID, params object[] timezones)
        {
            Id = id;
            ShiftTypeId = typeID;
            foreach (object tzObj in timezones)
            {
                if (tzObj is IEnumerable<ShiftTimezone>)
                    Timezones.AddRange((IEnumerable<ShiftTimezone>)tzObj);
                else if (tzObj is ShiftTimezone)
                    Timezones.Add((ShiftTimezone)tzObj);
                else
                    throw new NotSupportedException("Unexpected object");
            }
        }

        public Shift(int id, int typeID, string start, string end)
        {
            Id = id;
            ShiftTypeId = typeID;
            Timezones.Add(new ShiftTimezone(null, start, end));
        }
        public Shift()
        {

        }

        public static Shift Week = new Shift(1, 1, "0.00:00:00", "6.23:59:59");
        public static Shift Second = new Shift(1, 1, "0.00:00:00", "0.00:00:01");
    }

    public class ExclusionTimezone
    {
        [XmlElement("Id")]
        public int? Id;
        [XmlRoot("Data")]
        public class ExclusionData
        {
            [XmlElement("StartDate")]
            public string StartDate;
            [XmlElement("EndDate")]
            public string EndDate;
        }

        public ExclusionData Data = new ExclusionData();

        public ExclusionTimezone(int? tzID, string startDate, string endDate)
        {
            //only for Check
            DateTime.Parse(startDate);
            DateTime.Parse(endDate);
            //Init content
            Id = tzID;
            Data.StartDate = startDate;
            Data.EndDate = endDate;
        }
        public ExclusionTimezone()
        {

        }
    }

    [XmlRoot("Exclusion")]
    public class Exclusion
    {
        [XmlElement("Id")]
        public int Id;
        [XmlElement("ShiftTypeId")]
        public int ShiftTypeId;
        [XmlArray("Timezones"), XmlArrayItem("Timezone")]
        public List<ExclusionTimezone> Timezones = new List<ExclusionTimezone>();

        public Exclusion()
        {

        }

        public Exclusion(int id, params object[] timezones)
        {
            Id = id;
            foreach (object tzObj in timezones)
            {
                if (tzObj is IEnumerable<ExclusionTimezone>)
                    Timezones.AddRange((IEnumerable<ExclusionTimezone>)tzObj);
                else if (tzObj is ShiftTimezone)
                    Timezones.Add((ExclusionTimezone)tzObj);
                else
                    throw new NotSupportedException("Unexpected object");
            }
        }

        public Exclusion(int id, string start, string end)
        {
            Id = id;
            Timezones.Add(new ExclusionTimezone(null, start, end));
        }
    }

    [XmlRoot("CustomParameter")]
    public class CustomParameter
    {
        [XmlElement]
        public int Id;
        [XmlElement]
        public string Name;
        [XmlElement]
        public string Description;
        [XmlElement]
        public SchedulingParameterType Type;
        [XmlElement]
        public int Value;

    }

    public class SchedulingScript : TaggedObjectData
    {
        public string Name;
        public Rule[] Rules = { };
        public Shift[] Shifts = { new Shift(1, 1, "0.00:00:00", "6.23:59:59") };
        public Exclusion[] Exclusions = { };
        public CustomParameter[] CustomParameters = { };
        public string CustomScript = "";

        public Action Action
        {
            set => Rules = new[] { new Rule { SubRules = { new SubRule() { Actions = { value } } } } };
        }
        public SubRule SubRule
        {
            set => Rules = new[] { new Rule { SubRules = { value } } };
        }
    }
}
