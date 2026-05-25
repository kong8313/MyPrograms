namespace Confirmit.CatiSupervisor.Api.Common.Constants
{
    public static class FailedRequestReasons
    {
        public const string CurrentTemplateIsSetForScheduledReport = "CurrentTemplateIsSetForScheduledReport";
        public const string NameExistsWhenTryingToCreateTemplate = "NameExistsWhenTryingToCreateTemplate";
        public const string FilterContainsInvalidVariable = "FilterContainsInvalidVariable";
        public const string FilterNotFound = "FilterNotFound";
    }
}