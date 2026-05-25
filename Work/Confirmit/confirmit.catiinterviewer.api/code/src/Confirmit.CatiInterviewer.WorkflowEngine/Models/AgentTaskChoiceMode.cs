namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    public enum AgentTaskChoiceMode
    {
        /// <summary>
        /// The system decides which campaign this interviewer should work with, and which call should be delivered to the
        /// interviewer at each moment.
        /// </summary>
        Automatic = 0,

        /// <summary>
        /// The interviewer selects both a campaign and a call himself.
        /// </summary>
        Manual = 1,

        /// <summary>
        /// The interviewer selects a campaign, and the system selects a call to work with.
        /// </summary>
        CampaignAssignment = 2,

        /// <summary>
        /// Interviewer can choose task choice by himself.
        /// </summary>
        Choice = 3
    }
}