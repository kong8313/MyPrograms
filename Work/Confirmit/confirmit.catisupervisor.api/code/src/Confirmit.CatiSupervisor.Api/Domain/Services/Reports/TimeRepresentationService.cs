using Confirmit.CatiSupervisor.Api.Common.Enums;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports;

public class TimeRepresentationService
{
    public string GetHoursString(int timeInSeconds, TimeRepresentationType representationType)
    {
        if (representationType == TimeRepresentationType.Decimal)
        {
            var hours = timeInSeconds / 3600.0;

            return $"{hours:F}";
        }
        else
        {
            var hours = timeInSeconds / 3600;
            timeInSeconds %= 3600;
            var minutes = timeInSeconds / 60;
            timeInSeconds %= 60;
            var seconds = timeInSeconds;

            return $"{hours:00}:{minutes:00}:{seconds:00}";
        }
    }
    
    public string GetMinutesString(int timeInSeconds, TimeRepresentationType representationType)
    {
        if (representationType == TimeRepresentationType.Decimal)
        {
            var minutes = timeInSeconds / 60.0;

            return $"{minutes:F}";
        }
        else
        {

            return GetHoursString(timeInSeconds, TimeRepresentationType.DateTimeString);
        }
    }
}