using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Services
{
    public class StationInfoParser
    {
        private const string StationIdentifierFormat = @"^[a-zA-Z]{1,8}(?<extNumber>\d{0,6})(?<hasLocal>L)?$";

        public static StationInfo TryParse(string stationId)
        {
            var match = Regex.Match(stationId, StationIdentifierFormat);

            if (!match.Success)
            {
                return null;
            }

            if (!int.TryParse(match.Groups["extNumber"].Value, out var dialerIdAndExtensionNumber))
                return null;

            return new StationInfo
            {
                IsLocal = !string.IsNullOrEmpty(match.Groups["hasLocal"].Value),
                ExtensionNumber = (dialerIdAndExtensionNumber % 100000).ToString(),
                DialerId = (dialerIdAndExtensionNumber / 100000) + 1,
                StationId = stationId
            };
        }
    }
}
