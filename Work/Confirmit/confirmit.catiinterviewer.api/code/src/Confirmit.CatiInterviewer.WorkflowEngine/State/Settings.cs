using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.State
{
    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class Settings
    {
        public bool EnableTelephony { get; set; }

        public bool IgnoreDialerIdFromStationId { get; set; }

        public bool ShowRedialButton { get; set; }

        public bool EnableCallTransfer { get; set; }

        public bool EnableInternalTransfer { get; set; }

        public bool EnableExternalTransfer { get; set; }

        public bool EnablePreviousPageToolbarButton { get; set; }

        public bool EnableNextPageToolbarButton { get; set; }

        public bool EnableAppointmentToolbarButton { get; set; }

        public bool EnableRedoToolbarButton { get; set; }

        public bool EnableFastForwardToolbarButton { get; set; }

        public bool EnableRedialToolbarButton { get; set; }

        public bool EnableInternalCallTransferButton { get; set; }

        public bool EnableExternalCallTransferButton { get; set; }

        public bool EnableHangUpToolbarButton { get; set; }

        public bool EnableLogoutAfterFinishToolbarButton { get; set; }

        public bool EnableTerminateToolbarButton { get; set; }

        public bool EnableTakeBreakToolbarButton { get; set; }

        public bool EnableChangeTaskChoiceToolbarButton { get; set; }

        public bool EnableAppointmentsListToolbarButton { get; set; }

        public bool EnableRefreshToolbarButton { get; set; }

        public bool EnableLogoutToolbarButton { get; set; }

        public bool EnableRedialNewNumberRedialDialogAbility { get; set; }

        public bool EnableAbilityToCreateAppointmentsOutsideOfThePermittedShiftTimes { get; set; }

        public bool EnableMessaging { get; set; }

        public bool EnableTwoWayMessaging { get; set; }

        public bool EnableSoftphoneIntegration { get; set; }

        public bool EnableAbilityToCancelDial { get; set; }

        public bool EnableLogoutFromErrorAndWaitingScreen { get; set; }

        public bool EnableScriptErrorsLogging { get; set; }

        public int GoodConnectionThresholdMs { get; set; }

        public int NormalConnectionThresholdMs { get; set; }

        public IEnumerable<BreakType> BreakTypes { get; set; }

        public bool EnableAppointmentTimeZoneAdjustment { get; set; }
        
        public bool UseNewDialerApi { get; set; }

        public bool EnableAutomaticScrolling { get; set; }
        
        public bool EnforceCatiHostNameForSurveys { get; set; }
        
        public bool SendGoNotReadyImmediately { get; set; }
        public bool ManualDialTypeSelection { get; set; }
        public bool EnforceManualSelectionForCellPhonePerson { get; set; }
        public bool ShowPerfomanceMetrics { get; set; }
        public bool EnableAgentAssistedDialling { get; set; }
        public bool EnableTCPA { get; set; }
    }
}