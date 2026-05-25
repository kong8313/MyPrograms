using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class CatiDatabaseContext : DbContext
{
    public CatiDatabaseContext(DbContextOptions<CatiDatabaseContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AudioMonitoring> AudioMonitoring { get; set; }

    public virtual DbSet<BvActiveDial> BvActiveDial { get; set; }

    public virtual DbSet<BvActiveShiftTypeZone> BvActiveShiftTypeZone { get; set; }

    public virtual DbSet<BvAggregateSurvey> BvAggregateSurvey { get; set; }

    public virtual DbSet<BvAggregateSurveyAlertStatus> BvAggregateSurveyAlertStatus { get; set; }

    public virtual DbSet<BvAggregateSurveyDelta> BvAggregateSurveyDelta { get; set; }

    public virtual DbSet<BvAlerts> BvAlerts { get; set; }

    public virtual DbSet<BvAnswerSubmissionAlertHistory> BvAnswerSubmissionAlertHistory { get; set; }

    public virtual DbSet<BvAppLocks> BvAppLocks { get; set; }

    public virtual DbSet<BvAppointment> BvAppointment { get; set; }

    public virtual DbSet<BvAppointmentCounters> BvAppointmentCounters { get; set; }

    public virtual DbSet<BvAppointmentsAlertStatus> BvAppointmentsAlertStatus { get; set; }

    public virtual DbSet<BvAssignmentResource> BvAssignmentResource { get; set; }

    public virtual DbSet<BvAssignmentResourceItem> BvAssignmentResourceItem { get; set; }

    public virtual DbSet<BvAsyncOperationQueue> BvAsyncOperationQueue { get; set; }

    public virtual DbSet<BvAsyncTriggerNotifications> BvAsyncTriggerNotifications { get; set; }

    public virtual DbSet<BvBackendInstance> BvBackendInstance { get; set; }

    public virtual DbSet<BvBreakType> BvBreakType { get; set; }

    public virtual DbSet<BvCallCenter> BvCallCenter { get; set; }

    public virtual DbSet<BvCallGroup> BvCallGroup { get; set; }

    public virtual DbSet<BvCallGroupCondition> BvCallGroupCondition { get; set; }

    public virtual DbSet<BvCallGroupConditionPerSurvey> BvCallGroupConditionPerSurvey { get; set; }

    public virtual DbSet<BvCallHistory> BvCallHistory { get; set; }

    public virtual DbSet<BvCallsSentToDialer> BvCallsSentToDialer { get; set; }

    public virtual DbSet<BvClosedCellHistory> BvClosedCellHistory { get; set; }

    public virtual DbSet<BvClusteredQuotaCell> BvClusteredQuotaCell { get; set; }

    public virtual DbSet<BvConfirmitStatus> BvConfirmitStatus { get; set; }

    public virtual DbSet<BvConversationMessages> BvConversationMessages { get; set; }

    public virtual DbSet<BvConversationToInterviewer> BvConversationToInterviewer { get; set; }

    public virtual DbSet<BvConversationToSupervisor> BvConversationToSupervisor { get; set; }

    public virtual DbSet<BvConversations> BvConversations { get; set; }

    public virtual DbSet<BvDayAgregatedHistory> BvDayAgregatedHistory { get; set; }

    public virtual DbSet<BvDialHistory> BvDialHistory { get; set; }

    public virtual DbSet<BvDialHistoryToInterviewHistory> BvDialHistoryToInterviewHistory { get; set; }

    public virtual DbSet<BvDialType> BvDialType { get; set; }

    public virtual DbSet<BvDialerFeatures> BvDialerFeatures { get; set; }

    public virtual DbSet<BvDialerState> BvDialerState { get; set; }

    public virtual DbSet<BvDialers> BvDialers { get; set; }

    public virtual DbSet<BvExternalTransferTelephoneNumber> BvExternalTransferTelephoneNumber { get; set; }

    public virtual DbSet<BvExternalTransferTelephoneNumberAssignment> BvExternalTransferTelephoneNumberAssignment { get; set; }

    public virtual DbSet<BvFilterFields> BvFilterFields { get; set; }

    public virtual DbSet<BvFilters> BvFilters { get; set; }

    public virtual DbSet<BvHistory> BvHistory { get; set; }

    public virtual DbSet<BvHistoryCustomFields> BvHistoryCustomFields { get; set; }

    public virtual DbSet<BvHistoryDelta> BvHistoryDelta { get; set; }

    public virtual DbSet<BvHubDataChangeTracking> BvHubDataChangeTracking { get; set; }

    public virtual DbSet<BvInboundCallsHistory> BvInboundCallsHistory { get; set; }

    public virtual DbSet<BvInboundTelephoneNumber> BvInboundTelephoneNumber { get; set; }

    public virtual DbSet<BvInterview> BvInterview { get; set; }

    public virtual DbSet<BvInterviewQuotaCell> BvInterviewQuotaCell { get; set; }

    public virtual DbSet<BvInterviewerPerformance> BvInterviewerPerformance { get; set; }

    public virtual DbSet<BvInterviewerProductivityReportTemplate> BvInterviewerProductivityReportTemplate { get; set; }

    public virtual DbSet<BvIvrSettings> BvIvrSettings { get; set; }

    public virtual DbSet<BvLoginGroup> BvLoginGroup { get; set; }

    public virtual DbSet<BvMembership> BvMembership { get; set; }

    public virtual DbSet<BvMessageToPerson> BvMessageToPerson { get; set; }

    public virtual DbSet<BvMessages> BvMessages { get; set; }

    public virtual DbSet<BvMonthAgregatedHistory> BvMonthAgregatedHistory { get; set; }

    public virtual DbSet<BvPerson> BvPerson { get; set; }

    public virtual DbSet<BvPersonDeferredMonitoring> BvPersonDeferredMonitoring { get; set; }

    public virtual DbSet<BvPersonFailedLoginAttempts> BvPersonFailedLoginAttempts { get; set; }

    public virtual DbSet<BvPersonGroup> BvPersonGroup { get; set; }

    public virtual DbSet<BvPersonMonitoring> BvPersonMonitoring { get; set; }

    public virtual DbSet<BvPersonMonitoringEvents> BvPersonMonitoringEvents { get; set; }

    public virtual DbSet<BvPersonMonitoringLastId> BvPersonMonitoringLastId { get; set; }

    public virtual DbSet<BvPersonOrGroupAssignmentOnSurvey> BvPersonOrGroupAssignmentOnSurvey { get; set; }

    public virtual DbSet<BvPersonRel> BvPersonRel { get; set; }

    public virtual DbSet<BvPromotionHistory> BvPromotionHistory { get; set; }

    public virtual DbSet<BvQuotaBalancing> BvQuotaBalancing { get; set; }

    public virtual DbSet<BvQuotaFilter> BvQuotaFilter { get; set; }

    public virtual DbSet<BvReplicationColumns> BvReplicationColumns { get; set; }

    public virtual DbSet<BvReplicationTables> BvReplicationTables { get; set; }

    public virtual DbSet<BvReport> BvReport { get; set; }

    public virtual DbSet<BvReportBatch> BvReportBatch { get; set; }

    public virtual DbSet<BvReportParam> BvReportParam { get; set; }

    public virtual DbSet<BvRole> BvRole { get; set; }

    public virtual DbSet<BvSampleStatusSummary> BvSampleStatusSummary { get; set; }

    public virtual DbSet<BvSampleStatusSummaryDelta> BvSampleStatusSummaryDelta { get; set; }

    public virtual DbSet<BvSamples> BvSamples { get; set; }

    public virtual DbSet<BvSchedule> BvSchedule { get; set; }

    public virtual DbSet<BvScheduleError> BvScheduleError { get; set; }

    public virtual DbSet<BvScheduleParam> BvScheduleParam { get; set; }

    public virtual DbSet<BvScheduledEmailReports> BvScheduledEmailReports { get; set; }

    public virtual DbSet<BvSchedulingScriptLog> BvSchedulingScriptLog { get; set; }

    public virtual DbSet<BvSearchableFields> BvSearchableFields { get; set; }

    public virtual DbSet<BvSearchableFieldsOrdered> BvSearchableFieldsOrdered { get; set; }

    public virtual DbSet<BvShift> BvShift { get; set; }

    public virtual DbSet<BvShiftType> BvShiftType { get; set; }

    public virtual DbSet<BvShiftZones> BvShiftZones { get; set; }

    public virtual DbSet<BvSidcounter> BvSidcounter { get; set; }

    public virtual DbSet<BvStartedServices> BvStartedServices { get; set; }

    public virtual DbSet<BvState> BvState { get; set; }

    public virtual DbSet<BvStateGroup> BvStateGroup { get; set; }

    public virtual DbSet<BvSupervisorAssignment> BvSupervisorAssignment { get; set; }

    public virtual DbSet<BvSupervisorSettings> BvSupervisorSettings { get; set; }

    public virtual DbSet<BvSupervisorsActive> BvSupervisorsActive { get; set; }

    public virtual DbSet<BvSurvey> BvSurvey { get; set; }

    public virtual DbSet<BvSurveyAssignmentOnCallCenter> BvSurveyAssignmentOnCallCenter { get; set; }

    public virtual DbSet<BvSurveyDialer> BvSurveyDialer { get; set; }

    public virtual DbSet<BvSurveyListAlertsViewConfiguration> BvSurveyListAlertsViewConfiguration { get; set; }

    public virtual DbSet<BvSurveyQuota> BvSurveyQuota { get; set; }

    public virtual DbSet<BvSurveyQuotaCell> BvSurveyQuotaCell { get; set; }

    public virtual DbSet<BvSvySchedule> BvSvySchedule { get; set; }

    public virtual DbSet<BvSvyScheduleRuntimeStatistics> BvSvyScheduleRuntimeStatistics { get; set; }

    public virtual DbSet<BvSvyScheduleRuntimeStatisticsDelta> BvSvyScheduleRuntimeStatisticsDelta { get; set; }

    public virtual DbSet<BvSystemSettings> BvSystemSettings { get; set; }

    public virtual DbSet<BvSystemState> BvSystemState { get; set; }

    public virtual DbSet<BvTasks> BvTasks { get; set; }

    public virtual DbSet<BvTelephoneBlacklist> BvTelephoneBlacklist { get; set; }

    public virtual DbSet<BvThresholdIts> BvThresholdIts { get; set; }

    public virtual DbSet<BvThresholdTypes> BvThresholdTypes { get; set; }

    public virtual DbSet<BvThresholds> BvThresholds { get; set; }

    public virtual DbSet<BvTimeBreaksHistory> BvTimeBreaksHistory { get; set; }

    public virtual DbSet<BvTimezone> BvTimezone { get; set; }

    public virtual DbSet<BvTimezoneMaster> BvTimezoneMaster { get; set; }

    public virtual DbSet<BvTimezoneShift> BvTimezoneShift { get; set; }

    public virtual DbSet<BvTransferArrays> BvTransferArrays { get; set; }

    public virtual DbSet<BvTransferBatches> BvTransferBatches { get; set; }

    public virtual DbSet<BvTzPeriodicalShifts> BvTzPeriodicalShifts { get; set; }

    public virtual DbSet<BvTzUnPeriodicalShifts> BvTzUnPeriodicalShifts { get; set; }

    public virtual DbSet<BvUserNotification> BvUserNotification { get; set; }

    public virtual DbSet<BvUserSurveyList> BvUserSurveyList { get; set; }

    public virtual DbSet<BvUserSurveyPermission> BvUserSurveyPermission { get; set; }

    public virtual DbSet<BvVersionHistory> BvVersionHistory { get; set; }

    public virtual DbSet<BvViewInnerShiftType> BvViewInnerShiftType { get; set; }

    public virtual DbSet<BvViewPersonAndGroup> BvViewPersonAndGroup { get; set; }

    public virtual DbSet<RestViewBreakHistory> RestViewBreakHistory { get; set; }

    public virtual DbSet<RestViewCallHistory> RestViewCallHistory { get; set; }

    public virtual DbSet<RestViewGroup> RestViewGroup { get; set; }

    public virtual DbSet<RestViewInterviewer> RestViewInterviewer { get; set; }

    public virtual DbSet<RestViewSurvey> RestViewSurvey { get; set; }

    public virtual DbSet<SessionState> SessionState { get; set; }

    public virtual DbSet<VLogins> VLogins { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AudioMonitoring>(entity =>
        {
            entity.HasKey(e => e.SupervisorName).HasName("PK_AudioMonitoring_SupervisorName");

            entity.Property(e => e.SupervisorName).HasMaxLength(255);
            entity.Property(e => e.InterviewerSid).HasColumnName("InterviewerSID");
            entity.Property(e => e.SessionId)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("SessionID");
            entity.Property(e => e.TelephoneNumber)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<BvActiveDial>(entity =>
        {
            entity.HasIndex(e => e.CallId, "IX_BvActiveDial_CallId");

            entity.HasIndex(e => e.TransferId, "IX_BvActiveDial_TransferId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AnswerTime).HasColumnType("datetime");
            entity.Property(e => e.DialerCallerId).HasMaxLength(255);
            entity.Property(e => e.StartTime).HasColumnType("datetime");
            entity.Property(e => e.TransferId).HasMaxLength(800);
        });

        modelBuilder.Entity<BvActiveShiftTypeZone>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.SurveyId });
        });

        modelBuilder.Entity<BvAggregateSurvey>(entity =>
        {
            entity.HasKey(e => e.Sid).HasName("PkBvAggregateSurvey");

            entity.Property(e => e.Sid)
                .ValueGeneratedNever()
                .HasColumnName("SID");

            entity.HasOne(d => d.SidNavigation).WithOne(p => p.BvAggregateSurvey)
                .HasForeignKey<BvAggregateSurvey>(d => d.Sid)
                .HasConstraintName("FkBvAggregateSurvey_Survey");
        });

        modelBuilder.Entity<BvAggregateSurveyAlertStatus>(entity =>
        {
            entity.HasKey(e => e.Sid).HasName("PkBvAggregateSurveyAlertStatus");

            entity.Property(e => e.Sid)
                .ValueGeneratedNever()
                .HasColumnName("SID");
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.MaxStatusOfItsalerts).HasColumnName("MaxStatusOfITSAlerts");
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.NextAppointmentTime).HasColumnType("datetime");

            entity.HasOne(d => d.SidNavigation).WithOne(p => p.BvAggregateSurveyAlertStatus)
                .HasForeignKey<BvAggregateSurveyAlertStatus>(d => d.Sid)
                .HasConstraintName("FkBvAggregateSurveyAlertStatus_Survey");
        });

        modelBuilder.Entity<BvAggregateSurveyDelta>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("BvAggregateSurveyDelta_PK_ID");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Sid).HasColumnName("SID");
        });

        modelBuilder.Entity<BvAlerts>(entity =>
        {
            entity.Property(e => e.TriggerTime).HasColumnType("datetime");
            entity.Property(e => e.Type)
                .IsRequired()
                .HasMaxLength(100);
        });

        modelBuilder.Entity<BvAnswerSubmissionAlertHistory>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => e.SubmissionTime, "IX_BvAnswerSubmissionAlertHistory").IsClustered();

            entity.Property(e => e.QuestionId).HasMaxLength(256);
            entity.Property(e => e.SubmissionTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<BvAppLocks>(entity =>
        {
            entity.HasKey(e => e.ResourceName).HasName("PK_BvAppLocks_ResourceName");

            entity.Property(e => e.ResourceName).HasMaxLength(255);
            entity.Property(e => e.ServerName).HasMaxLength(255);
            entity.Property(e => e.TimeLockEnter).HasColumnType("datetime");
            entity.Property(e => e.TimeLockLeave).HasColumnType("datetime");
        });

        modelBuilder.Entity<BvAppointment>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.SurveySid }).HasName("Pk_app");

            entity.HasIndex(e => new { e.SurveySid, e.ExpTime }, "IX_BvAppointment_ExpTime");

            entity.HasIndex(e => new { e.SurveySid, e.Time }, "IX_BvAppointment_Time");

            entity.HasIndex(e => new { e.SurveySid, e.InterviewSid }, "IX_app_SurveySID_InterviewSID_State");

            entity.HasIndex(e => new { e.State, e.Time }, "IX_app_alert").IsDescending(false, true);

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.SurveySid).HasColumnName("SurveySID");
            entity.Property(e => e.BatchId).HasColumnName("BatchID");
            entity.Property(e => e.ContactName)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.ExpTime).HasColumnType("datetime");
            entity.Property(e => e.InterviewSid).HasColumnName("InterviewSID");
            entity.Property(e => e.RespondentName).HasMaxLength(255);
            entity.Property(e => e.TempId).HasColumnName("TempID");
            entity.Property(e => e.Time).HasColumnType("datetime");
            entity.Property(e => e.Tzid).HasColumnName("TZID");
        });

        modelBuilder.Entity<BvAppointmentCounters>(entity =>
        {
            entity.HasKey(e => e.SurveySid).HasName("PkBvAppointmentCounters");

            entity.Property(e => e.SurveySid)
                .ValueGeneratedNever()
                .HasColumnName("SurveySID");
            entity.Property(e => e.ProjectId)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("ProjectID");
            entity.Property(e => e.SurveyName)
                .IsRequired()
                .HasMaxLength(255);

            entity.HasOne(d => d.SurveyS).WithOne(p => p.BvAppointmentCounters)
                .HasForeignKey<BvAppointmentCounters>(d => d.SurveySid)
                .HasConstraintName("FkBvAppointmentCounters_Survey");
        });

        modelBuilder.Entity<BvAppointmentsAlertStatus>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => new { e.SurveySid, e.AlertStatus, e.AppointmentTime, e.Id }, "IX_BvAppointmentsAlertStatus")
                .IsDescending(false, true, true, false)
                .IsClustered();

            entity.HasIndex(e => e.ExtendedStatus, "IX_BvAppointmentsAlertStatus_ExtendedStatus");

            entity.Property(e => e.AppointmentTime).HasColumnType("datetime");
            entity.Property(e => e.CallId).HasColumnName("CallID");
            entity.Property(e => e.Contact)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.InterviewId).HasColumnName("InterviewID");
            entity.Property(e => e.ProjectId)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("ProjectID");
            entity.Property(e => e.Resource).HasMaxLength(255);
            entity.Property(e => e.SurveyName)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.SurveySid).HasColumnName("SurveySID");
            entity.Property(e => e.Tzid).HasColumnName("TZID");
        });

        modelBuilder.Entity<BvAssignmentResource>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => e.Qualifier, "IX_BvAssignmentResource_Qualifier").IsUnique();

            entity.HasIndex(e => e.Id, "PK_BvAssignmentResource_ID")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Qualifier).IsUnicode(false);
        });

        modelBuilder.Entity<BvAssignmentResourceItem>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => e.ResourceId, "IX_BvAssignmentResourceItem_ResourceId");

            entity.HasIndex(e => new { e.AssignmentId, e.ResourceId }, "PK_BvAssignmentResourceItem")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.AssignmentId).HasColumnName("AssignmentID");
            entity.Property(e => e.ResourceId).HasColumnName("ResourceID");
        });

        modelBuilder.Entity<BvAsyncOperationQueue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_BvAsyncOperationQueue_Id");

            entity.HasIndex(e => new { e.Priority, e.Id }, "IX_BvAsyncOperationQueue_Priority_Id").IsUnique();

            entity.HasIndex(e => new { e.State, e.Priority, e.Id }, "IX_BvAsyncOperationQueue_State_Priority_Id");

            entity.Property(e => e.AbortedBySupervisorName).HasMaxLength(255);
            entity.Property(e => e.CreatedBySupervisorName).HasMaxLength(255);
            entity.Property(e => e.FinishedDate).HasColumnType("datetime");
            entity.Property(e => e.HeartBeat).HasColumnType("datetime");
            entity.Property(e => e.Parameters)
                .IsRequired()
                .HasColumnType("xml");
            entity.Property(e => e.QueuedDate).HasColumnType("datetime");
            entity.Property(e => e.Server)
                .IsRequired()
                .HasMaxLength(256);
            entity.Property(e => e.StartedDate).HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(255);
        });

        modelBuilder.Entity<BvAsyncTriggerNotifications>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Body).IsRequired();
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(256)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BvBackendInstance>(entity =>
        {
            entity.HasKey(e => e.ServiceName).IsClustered(false);

            entity.Property(e => e.ServiceName).HasMaxLength(64);
        });

        modelBuilder.Entity<BvBreakType>(entity =>
        {
            entity.HasIndex(e => e.Name, "UC_BvBreakType").IsUnique();

            entity.Property(e => e.Description).IsRequired();
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(256);
        });

        modelBuilder.Entity<BvCallCenter>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).IsRequired();

            entity.HasMany(d => d.Dialer).WithMany(p => p.CallCenter)
                .UsingEntity<Dictionary<string, object>>(
                    "BvDialerToCallCenter",
                    r => r.HasOne<BvDialers>().WithMany()
                        .HasForeignKey("DialerId")
                        .HasConstraintName("FK_BvDialerToCallCenter_BvDialers"),
                    l => l.HasOne<BvCallCenter>().WithMany()
                        .HasForeignKey("CallCenterId")
                        .HasConstraintName("FK_BvDialerToCallCenter_BvCallCenter"),
                    j =>
                    {
                        j.HasKey("CallCenterId", "DialerId");
                    });
        });

        modelBuilder.Entity<BvCallGroup>(entity =>
        {
            entity.Property(e => e.DesignStateGroupId).HasColumnName("DesignStateGroupID");
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(256);

            entity.HasOne(d => d.DesignStateGroup).WithMany(p => p.BvCallGroup)
                .HasForeignKey(d => d.DesignStateGroupId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_BvCallGroup_BvStateGroup");
        });

        modelBuilder.Entity<BvCallGroupCondition>(entity =>
        {
            entity.HasKey(e => new { e.CallGroupId, e.ConditionValue });

            entity.ToTable(tb =>
                {
                    tb.HasTrigger("TrCallGroupCondition_Delete");
                    tb.HasTrigger("TrCallGroupCondition_Insert");
                    tb.HasTrigger("TrCallGroupCondition_Update");
                });

            entity.Property(e => e.RotatePriority)
                .IsRequired()
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<BvCallGroupConditionPerSurvey>(entity =>
        {
            entity.HasKey(e => new { e.SurveyId, e.CallGroupId, e.ConditionValue });

            entity.Property(e => e.RotatePriority)
                .IsRequired()
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<BvCallHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_BVCallHistory_ID");

            entity.HasIndex(e => e.FiredTime, "IX_BvCallHistoryFiredTime_i_its_SurveyId");

            entity.HasIndex(e => new { e.SurveyId, e.InterviewId }, "IX_BvCallHistorySurveyID_InterviewID_i_FiredTime");

            entity.HasIndex(e => new { e.BlockedByFcd, e.SurveyId, e.InterviewId }, "IX_BvCallHistory_BlockByFCD_SurveyId_InterviewId");

            entity.Property(e => e.ApptId).HasColumnName("ApptID");
            entity.Property(e => e.BlockedByFcd).HasComputedColumnSql("(case when [OperationType]=(9) then CONVERT([bit],(1)) when [OperationType]=(11) then CONVERT([bit],(1)) when [OperationType]=(28) then CONVERT([bit],(1)) when [OperationType]=(29) then CONVERT([bit],(1)) else CONVERT([bit],(0)) end)", true);
            entity.Property(e => e.ExpireTime).HasColumnType("datetime");
            entity.Property(e => e.ExplicitSid).HasColumnName("ExplicitSID");
            entity.Property(e => e.FiredTime).HasColumnType("datetime");
            entity.Property(e => e.InterviewId).HasColumnName("InterviewID");
            entity.Property(e => e.Its).HasColumnName("ITS");
            entity.Property(e => e.ShiftTypeId).HasColumnName("ShiftTypeID");
            entity.Property(e => e.TimeInShift).HasColumnType("datetime");
        });

        modelBuilder.Entity<BvCallsSentToDialer>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => e.Time, "IX_BvCallsSentToDialer_Time").IsClustered();

            entity.Property(e => e.ExplicitSid).HasColumnName("ExplicitSID");
            entity.Property(e => e.SurveySid).HasColumnName("SurveySID");
            entity.Property(e => e.Time).HasColumnType("datetime");
        });

        modelBuilder.Entity<BvClosedCellHistory>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => new { e.SurveySid, e.ClosingTime }, "IX_Date_ClosedCellHistory");

            entity.Property(e => e.ClosingTime).HasColumnType("datetime");
            entity.Property(e => e.GeneratedWhereForCell).IsRequired();
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<BvClusteredQuotaCell>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => new { e.SurveyId, e.Name }, "IX_BvClusteredQuotaCell_SurveyId_Name").IsUnique();

            entity.HasIndex(e => new { e.SurveyId, e.CellId }, "PK_BvClusteredQuotaCell")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<BvConfirmitStatus>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => e.StatusCodeCnf, "IX_BvConfirmitStatus");

            entity.Property(e => e.StatusCodeBvFee).HasColumnName("StatusCode_BvFEE");
            entity.Property(e => e.StatusCodeCnf)
                .HasMaxLength(256)
                .HasColumnName("StatusCode_Cnf");
            entity.Property(e => e.StatusNameCnf)
                .IsRequired()
                .HasMaxLength(256)
                .HasColumnName("StatusName_Cnf");
        });

        modelBuilder.Entity<BvConversationMessages>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ConversationMessages");

            entity.HasIndex(e => new { e.ConversationId, e.SenderType }, "IX_BvConversationMessages_ConversationId_SenderType");

            entity.Property(e => e.Body)
                .IsRequired()
                .HasMaxLength(1024);
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.SenderFullName)
                .IsRequired()
                .HasMaxLength(130)
                .IsUnicode(false);
            entity.Property(e => e.SenderId)
                .IsRequired()
                .HasMaxLength(64)
                .IsUnicode(false);

            entity.HasOne(d => d.Conversation).WithMany(p => p.BvConversationMessages)
                .HasForeignKey(d => d.ConversationId)
                .HasConstraintName("FK_BvConversationMessage_BvConversation");
        });

        modelBuilder.Entity<BvConversationToInterviewer>(entity =>
        {
            entity.HasKey(e => new { e.InterviewerId, e.ConversationId });

            entity.HasOne(d => d.Conversation).WithMany(p => p.BvConversationToInterviewer)
                .HasForeignKey(d => d.ConversationId)
                .HasConstraintName("FK_BvConversationToInterviewer_BvConversations");

            entity.HasOne(d => d.LastReadMessage).WithMany(p => p.BvConversationToInterviewer)
                .HasForeignKey(d => d.LastReadMessageId)
                .HasConstraintName("FK_BvConversationToInterviewer_BvMessages");
        });

        modelBuilder.Entity<BvConversationToSupervisor>(entity =>
        {
            entity.HasKey(e => new { e.SupervisorName, e.ConversationId });

            entity.Property(e => e.SupervisorName)
                .HasMaxLength(64)
                .IsUnicode(false);

            entity.HasOne(d => d.Conversation).WithMany(p => p.BvConversationToSupervisor)
                .HasForeignKey(d => d.ConversationId)
                .HasConstraintName("FK_BvConversationToSupervisor_BvConversations");

            entity.HasOne(d => d.LastReadMessage).WithMany(p => p.BvConversationToSupervisor)
                .HasForeignKey(d => d.LastReadMessageId)
                .HasConstraintName("FK_BvConversationToSupervisor_BvMessages");
        });

        modelBuilder.Entity<BvConversations>(entity =>
        {
            entity.Property(e => e.TitleForSupervisor)
                .IsRequired()
                .HasMaxLength(255);

            entity.HasOne(d => d.CallCenter).WithMany(p => p.BvConversations)
                .HasForeignKey(d => d.CallCenterId)
                .HasConstraintName("FK_BvConversation_BvCallCenter");
        });

        modelBuilder.Entity<BvDayAgregatedHistory>(entity =>
        {
            entity.HasKey(e => new { e.SurveyId, e.PersonId, e.Its, e.StartTime });

            entity.Property(e => e.Its).HasColumnName("ITS");
            entity.Property(e => e.StartTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<BvDialHistory>(entity =>
        {
            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.AnswerTime).HasColumnType("datetime");
            entity.Property(e => e.DialerCallerId).HasMaxLength(255);
            entity.Property(e => e.FinishTime).HasColumnType("datetime");
            entity.Property(e => e.StartTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<BvDialHistoryToInterviewHistory>(entity =>
        {
            entity.HasKey(e => new { e.InterviewHistoryId, e.DialHistoryId });

            entity.HasIndex(e => e.DialHistoryId, "IX_BvDialHistoryToInterviewHistory_DialHistoryId");

            entity.Property(e => e.FinishTime).HasColumnType("datetime");
            entity.Property(e => e.StartTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<BvDialType>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Name).IsRequired();
        });

        modelBuilder.Entity<BvDialerFeatures>(entity =>
        {
            entity.HasKey(e => new { e.DialerId, e.Name });

            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<BvDialerState>(entity =>
        {
            entity.HasKey(e => new { e.ServerName, e.DialerId }).HasName("PK_BvDialerState_ServerName");

            entity.Property(e => e.ServerName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DialerNotificationExpirationTime)
                .HasDefaultValue(new DateTime(1900, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .HasColumnType("datetime");
            entity.Property(e => e.LatestDialerNotificationDateTime)
                .HasDefaultValue(new DateTime(1900, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .HasColumnType("datetime");
            entity.Property(e => e.LatestGetStateRequestDateTime)
                .HasDefaultValue(new DateTime(1900, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .HasColumnType("datetime");
            entity.Property(e => e.LatestSuccessfulGetStateDateTime)
                .HasDefaultValue(new DateTime(1900, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<BvDialers>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_BvDialers_Id");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DialerDriver)
                .IsRequired()
                .HasMaxLength(255)
                .HasDefaultValue("");
            entity.Property(e => e.DialerDriverVersion)
                .IsRequired()
                .HasMaxLength(255)
                .HasDefaultValue("");
            entity.Property(e => e.DialerInterfaceVersion)
                .IsRequired()
                .HasMaxLength(255)
                .HasDefaultValue("");
            entity.Property(e => e.ExpectedState).HasDefaultValue(2);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastSelected)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255)
                .HasDefaultValue("");
            entity.Property(e => e.ReconnectionDuration).HasDefaultValue(7200000);
            entity.Property(e => e.WhiteList).HasDefaultValueSql("(NULL)");
        });

        modelBuilder.Entity<BvExternalTransferTelephoneNumber>(entity =>
        {
            entity.Property(e => e.Description).HasMaxLength(256);
            entity.Property(e => e.TelephoneNumber).HasMaxLength(256);
        });

        modelBuilder.Entity<BvExternalTransferTelephoneNumberAssignment>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => e.SurveyId, "IX_BvExternalTransferTelephoneNumberAssignment_SurveyId");

            entity.HasIndex(e => new { e.ExternalTransferTelephoneNumberId, e.SurveyId }, "PK_BvExternalTransferTelephoneNumberAssignment")
                .IsUnique()
                .IsClustered();

            entity.HasOne(d => d.ExternalTransferTelephoneNumber).WithMany()
                .HasForeignKey(d => d.ExternalTransferTelephoneNumberId)
                .HasConstraintName("FK_BvExternalTransferTelephoneNumberAssignment_ExternalTransferTelephoneNumberId");

            entity.HasOne(d => d.Survey).WithMany()
                .HasForeignKey(d => d.SurveyId)
                .HasConstraintName("FK_BvExternalTransferTelephoneNumberAssignment_SurveyId");
        });

        modelBuilder.Entity<BvFilterFields>(entity =>
        {
            entity.HasIndex(e => e.FilterSid, "IX_BvFilterFieldsFilter");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Column)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.FilterSid).HasColumnName("FilterSID");
            entity.Property(e => e.Value)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<BvFilters>(entity =>
        {
            entity.HasKey(e => e.Sid);

            entity.HasIndex(e => e.Name, "IX_BvFilters").IsUnique();

            entity.Property(e => e.Sid)
                .ValueGeneratedNever()
                .HasColumnName("SID");
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.SurveySid).HasColumnName("SurveySID");
        });

        modelBuilder.Entity<BvHistory>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK_BvHistory_Id")
                .IsClustered(false);

            entity.ToTable(tb => tb.HasTrigger("BvTrBvHistory_HistoryInsert"));

            entity.HasIndex(e => new { e.FiredTime, e.RoleId, e.PersonSid, e.Its }, "IX_BvHistory_InterviewerPerformance");

            entity.HasIndex(e => new { e.SurveyId, e.RoleId, e.FiredTime, e.Its }, "IX_History_Main").IsClustered();

            entity.HasIndex(e => e.LinkedInterviewSessionId, "IX_LinkedInterviewSessionId_i_SurveyId_InterviewId_Filtered").HasFilter("([LinkedInterviewSessionId] IS NOT NULL)");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AppointmentId).HasColumnName("AppointmentID");
            entity.Property(e => e.CallCenterId).HasColumnName("CallCenterID");
            entity.Property(e => e.FiredTime).HasColumnType("datetime");
            entity.Property(e => e.Its).HasColumnName("ITS");
            entity.Property(e => e.PersonSid).HasColumnName("PersonSID");
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.TelephoneNumber).HasMaxLength(255);
        });

        modelBuilder.Entity<BvHistoryCustomFields>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BvHistor__3214EC077999D494");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.DisplayName).HasMaxLength(50);
            entity.Property(e => e.SourceFieldName)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<BvHistoryDelta>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_BvHistoryDelta_Id");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.FiredTime).HasColumnType("datetime");
            entity.Property(e => e.Its).HasColumnName("ITS");
        });

        modelBuilder.Entity<BvHubDataChangeTracking>(entity =>
        {
            entity.HasKey(e => e.HubId);

            entity.Property(e => e.HubId).ValueGeneratedNever();
            entity.Property(e => e.LastPublishedTime).HasPrecision(3);
        });

        modelBuilder.Entity<BvInboundCallsHistory>(entity =>
        {
            entity.HasIndex(e => new { e.SurveyId, e.InterviewId }, "IX_BvInboundCallsHistory_SurveyId_InterviewId");

            entity.Property(e => e.FiredTime).HasColumnType("datetime");
            entity.Property(e => e.InboundCallId)
                .IsRequired()
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.InboundTelNumber)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.RespondentTelNumber)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BvInboundTelephoneNumber>(entity =>
        {
            entity.HasKey(e => e.TelephoneNumber);

            entity.HasIndex(e => e.SurveyId, "IX_BvInboundTelephoneNumber_SurveyId");

            entity.Property(e => e.TelephoneNumber).HasMaxLength(256);

            entity.HasOne(d => d.Survey).WithMany(p => p.BvInboundTelephoneNumber)
                .HasForeignKey(d => d.SurveyId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_BvInboundTelephoneNumberBvSurvey");
        });

        modelBuilder.Entity<BvInterview>(entity =>
        {
            entity.HasKey(e => new { e.SurveySid, e.Id }).HasName("BvPk_int");

            entity.ToTable(tb =>
                {
                    tb.HasTrigger("BvTrBvInterview_InterviewsDelete");
                    tb.HasTrigger("BvTrBvInterview_InterviewsInsert");
                    tb.HasTrigger("BvTrBvInterview_InterviewsUpdate");
                });

            entity.HasIndex(e => e.BatchId, "BvIx_int_Batch");

            entity.HasIndex(e => new { e.SurveySid, e.TransientState }, "BvIx_int_State");

            entity.HasIndex(e => new { e.SurveySid, e.DialTypeId }, "IX_BvInterview_DialTypeId");

            entity.HasIndex(e => new { e.SurveySid, e.DialingMode }, "IX_BvInterview_DialingMode");

            entity.HasIndex(e => new { e.SurveySid, e.LastCallTime }, "IX_BvInterview_LastCallTime");

            entity.HasIndex(e => new { e.SurveySid, e.RespondentName }, "IX_BvInterview_RespondentName");

            entity.HasIndex(e => new { e.SurveySid, e.TelephoneNumber }, "IX_BvInterview_TelephoneNumber");

            entity.HasIndex(e => new { e.SurveySid, e.TimezoneId }, "IX_BvInterview_TimezoneID");

            entity.Property(e => e.SurveySid).HasColumnName("SurveySID");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BatchId).HasColumnName("BatchID");
            entity.Property(e => e.ConfirmitSid)
                .IsRequired()
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.ExtensionNumber)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.LastCallPersonSid).HasColumnName("LastCallPersonSID");
            entity.Property(e => e.LastCallTime).HasColumnType("datetime");
            entity.Property(e => e.LastChannelId).HasColumnName("LastChannelID");
            entity.Property(e => e.RespondentName).HasMaxLength(255);
            entity.Property(e => e.TelephoneNumber)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TimezoneId).HasColumnName("TimezoneID");
        });

        modelBuilder.Entity<BvInterviewQuotaCell>(entity =>
        {
            entity.HasKey(e => new { e.SurveyId, e.InterviewId, e.QuotaId, e.CellId });

            entity.HasIndex(e => new { e.SurveyId, e.QuotaId, e.CellId, e.InterviewId }, "IX_BvInterviewQuotaCell_SurveyId_QuotaId_CellID_InterviewId");

            entity.Property(e => e.SurveyId).HasColumnName("SurveyID");
            entity.Property(e => e.QuotaId).HasColumnName("QuotaID");
            entity.Property(e => e.CellId).HasColumnName("CellID");

            entity.HasOne(d => d.BvInterview).WithMany(p => p.BvInterviewQuotaCell)
                .HasForeignKey(d => new { d.SurveyId, d.InterviewId })
                .HasConstraintName("FK_BvInterviewQuotaCell_Interview");

            entity.HasOne(d => d.BvSurveyQuotaCell).WithMany(p => p.BvInterviewQuotaCell)
                .HasForeignKey(d => new { d.SurveyId, d.QuotaId, d.CellId })
                .HasConstraintName("FK_BvInterviewQuotaCell_SurveyQuotaCell");
        });

        modelBuilder.Entity<BvInterviewerPerformance>(entity =>
        {
            entity.HasKey(e => new { e.InterviewerId, e.SurveyId }).HasName("PK_BvInterviewerPerformance_InterviewerId_SurveyId");

            entity.Property(e => e.InterviewerName)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<BvInterviewerProductivityReportTemplate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_BvInterviewerProductivityReportTemplate_Id");

            entity.HasIndex(e => e.Name, "UC_BvInterviewerProductivityReportTemplate").IsUnique();

            entity.HasIndex(e => e.IsDefault, "UIXF_BvInterviewerProductivityReportTemplate_IsDefault_filtered")
                .IsUnique()
                .HasFilter("([IsDefault]=(1))");

            entity.Property(e => e.ColumnData)
                .IsRequired()
                .HasColumnType("xml");
            entity.Property(e => e.CreatorLogin)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.CreatorName)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.DateCreated).HasColumnType("datetime");
            entity.Property(e => e.LastModified).HasColumnType("datetime");
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<BvIvrSettings>(entity =>
        {
            entity.HasKey(e => e.LanguageId).HasName("PK_BvIvrSettings_LanguageId");

            entity.Property(e => e.LanguageId).ValueGeneratedNever();
            entity.Property(e => e.LanguageDescription)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.WrongInputAudioUrl)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.WrongInputExitAudioUrl)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.WrongInputExitText)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.WrongInputText)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<BvLoginGroup>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => new { e.PersonSid, e.ObjectSid, e.SurveySid }, "IX_BvLoginGroup")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.ObjectSid).HasColumnName("ObjectSID");
            entity.Property(e => e.PersonSid).HasColumnName("PersonSID");
            entity.Property(e => e.SurveySid).HasColumnName("SurveySID");
        });

        modelBuilder.Entity<BvMembership>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => e.ContainerSid, "IX_BvMembership_ContainerSID");

            entity.HasIndex(e => e.ObjectSid, "IX_BvMembership_ObjectSID");

            entity.Property(e => e.ContainerSid).HasColumnName("ContainerSID");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");
            entity.Property(e => e.ObjectSid).HasColumnName("ObjectSID");
        });

        modelBuilder.Entity<BvMessageToPerson>(entity =>
        {
            entity.HasKey(e => new { e.InterviewerId, e.MessageId });

            entity.HasOne(d => d.Interviewer).WithMany(p => p.BvMessageToPerson)
                .HasForeignKey(d => d.InterviewerId)
                .HasConstraintName("FK_BvMessageToPerson_BvPerson");

            entity.HasOne(d => d.Message).WithMany(p => p.BvMessageToPerson)
                .HasForeignKey(d => d.MessageId)
                .HasConstraintName("FK_BvMessageToPerson_BvMessages");
        });

        modelBuilder.Entity<BvMessages>(entity =>
        {
            entity.Property(e => e.Body)
                .IsRequired()
                .HasMaxLength(1024);
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.SupervisorName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<BvMonthAgregatedHistory>(entity =>
        {
            entity.HasKey(e => new { e.SurveyId, e.PersonId, e.Its, e.StartTime });

            entity.Property(e => e.Its).HasColumnName("ITS");
            entity.Property(e => e.StartTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<BvPerson>(entity =>
        {
            entity.HasKey(e => e.Sid).HasName("PK_BvPerson_SID");

            entity.HasIndex(e => e.CallCenterId, "IX_BvPerson_CallCenterId");

            entity.HasIndex(e => e.Name, "UQ_BvPerson_Name").IsUnique();

            entity.Property(e => e.Sid)
                .ValueGeneratedNever()
                .HasColumnName("SID");
            entity.Property(e => e.AllowedChoices).HasDefaultValueSql("(NULL)");
            entity.Property(e => e.AutomaticSurveyId).HasColumnName("AutomaticSurveyID");
            entity.Property(e => e.CallCenterId).HasColumnName("CallCenterID");
            entity.Property(e => e.CallGroupId).HasColumnName("CallGroupID");
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(255)
                .HasDefaultValue(" ");
            entity.Property(e => e.EnableSoftphoneIntegration).HasDefaultValue(true);
            entity.Property(e => e.FullName)
                .IsRequired()
                .HasMaxLength(255)
                .HasDefaultValue(" ");
            entity.Property(e => e.HasNewMessage).HasDefaultValueSql("(NULL)");
            entity.Property(e => e.ImproperLogoutBbcc).HasColumnName("ImproperLogoutBBCC");
            entity.Property(e => e.Location)
                .HasMaxLength(256)
                .HasDefaultValueSql("(NULL)");
            entity.Property(e => e.LockedDate).HasColumnType("datetime");
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255)
                .HasDefaultValue(" ");
            entity.Property(e => e.PwdHashTxt)
                .IsRequired()
                .HasMaxLength(256)
                .HasDefaultValue("");
            entity.Property(e => e.PwdSaltTxt)
                .IsRequired()
                .HasMaxLength(256)
                .HasDefaultValue("");
            entity.Property(e => e.PwdSetDate)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.AutomaticSurvey).WithMany(p => p.BvPerson)
                .HasForeignKey(d => d.AutomaticSurveyId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_BvPerson_BvSurvey");

            entity.HasOne(d => d.CallGroup).WithMany(p => p.BvPerson)
                .HasForeignKey(d => d.CallGroupId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_BvPerson_CallGroupID");
        });

        modelBuilder.Entity<BvPersonDeferredMonitoring>(entity =>
        {
            entity.HasIndex(e => new { e.PersonSid, e.IsRecording, e.IsComplete }, "IX_BvPersonDeferredMonitoring");

            entity.HasIndex(e => e.CallId, "IX_BvPersonDeferredMonitoring_CallID")
                .IsUnique()
                .HasFilter("([CallID] IS NOT NULL)");

            entity.HasIndex(e => new { e.InterviewId, e.Id, e.IsComplete }, "IX_BvPersonDeferredMonitoring_InterviewId");

            entity.HasIndex(e => new { e.IsComplete, e.SurveySid, e.PersonSid }, "IX_BvPersonDeferredMonitoring_IsComplete_SurveySID_PersonSID");

            entity.HasIndex(e => new { e.IsComplete, e.TimeStamp }, "IX_BvPersonDeferredMonitoring_IsComplete_TimeStamp");

            entity.HasIndex(e => new { e.IsRetained, e.SurveySid }, "IX_BvPersonDeferredMonitoring_IsRetained_SurveySID");

            entity.HasIndex(e => new { e.SurveySid, e.InterviewId, e.PersonSid }, "IX_BvPersonDeferredMonitoring_SurveySID_InterviewId_PersonSID");

            entity.HasIndex(e => new { e.TimeStamp, e.IsRetained }, "IX_BvPersonDeferredMonitoring_TimeStamp");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CallId)
                .IsSparse()
                .HasColumnName("CallID");
            entity.Property(e => e.ClientTimeUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Comment).HasMaxLength(1024);
            entity.Property(e => e.EventsFile).IsRequired();
            entity.Property(e => e.InterviewId).HasColumnName("InterviewID");
            entity.Property(e => e.IsRecording).HasDefaultValue(true);
            entity.Property(e => e.PersonSid).HasColumnName("PersonSID");
            entity.Property(e => e.RecordCreationTime)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RespondentName).HasMaxLength(255);
            entity.Property(e => e.ServerTimeUtc)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SurveySid).HasColumnName("SurveySID");
            entity.Property(e => e.TelephoneNumber)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TimeStamp).HasColumnType("datetime");
        });

        modelBuilder.Entity<BvPersonFailedLoginAttempts>(entity =>
        {
            entity.HasKey(e => e.PersonId);

            entity.Property(e => e.PersonId).ValueGeneratedNever();
        });

        modelBuilder.Entity<BvPersonGroup>(entity =>
        {
            entity.HasKey(e => e.Sid).HasName("PkBvPersonGroup");

            entity.HasIndex(e => e.Name, "IX_BvPersonGroup_Name").IsUnique();

            entity.Property(e => e.Sid)
                .ValueGeneratedNever()
                .HasColumnName("SID");
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<BvPersonMonitoring>(entity =>
        {
            entity.HasKey(e => e.PersonSid);

            entity.HasIndex(e => e.MonitoringSessionId, "NCLIDX_BvPersonMonitoring_MonitoringSessionID");

            entity.Property(e => e.PersonSid)
                .ValueGeneratedNever()
                .HasColumnName("PersonSID");
            entity.Property(e => e.MonitoringSessionId).HasColumnName("MonitoringSessionID");
            entity.Property(e => e.SupervisorName)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("supervisorName");
            entity.Property(e => e.TelephoneNumber).HasMaxLength(256);

            entity.HasOne(d => d.PersonS).WithOne(p => p.BvPersonMonitoring)
                .HasForeignKey<BvPersonMonitoring>(d => d.PersonSid)
                .HasConstraintName("FK_BvPersonMonitoring_BvPerson");
        });

        modelBuilder.Entity<BvPersonMonitoringEvents>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.HasIndex(e => new { e.PersonSid, e.MonitoringSessionId }, "CLIDX_BvPersonMonitoringEvents_PersonSID_MonitoringSessionID").IsClustered();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MonitoringSessionId).HasColumnName("MonitoringSessionID");
            entity.Property(e => e.PersonSid).HasColumnName("PersonSID");
            entity.Property(e => e.TimeStamp).HasColumnType("datetime");

            entity.HasOne(d => d.PersonS).WithMany(p => p.BvPersonMonitoringEvents)
                .HasForeignKey(d => d.PersonSid)
                .HasConstraintName("FK_BvPersonMonitoringEvents_BvPersonMonitoring");
        });

        modelBuilder.Entity<BvPersonMonitoringLastId>(entity =>
        {
            entity.HasKey(e => e.PersonSid).IsClustered(false);

            entity.ToTable("BvPersonMonitoringLastID");

            entity.HasIndex(e => e.PersonSid, "CLIDX_BvPersonMonitoringLastID_PersonSID")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.PersonSid)
                .ValueGeneratedNever()
                .HasColumnName("PersonSID");
            entity.Property(e => e.LastSentId).HasColumnName("LastSentID");
            entity.Property(e => e.MonitoringSessionId).HasColumnName("MonitoringSessionID");

            entity.HasOne(d => d.PersonS).WithOne(p => p.BvPersonMonitoringLastId)
                .HasForeignKey<BvPersonMonitoringLastId>(d => d.PersonSid)
                .HasConstraintName("FK_BvPersonMonitoringLastID_BvPersonMonitoring");
        });

        modelBuilder.Entity<BvPersonOrGroupAssignmentOnSurvey>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PersonOrGroupAssignmentOnSurvey");

            entity.Property(e => e.CallCenterId).HasColumnName("CallCenterID");
        });

        modelBuilder.Entity<BvPersonRel>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable(tb =>
                {
                    tb.HasTrigger("BvTrBvPersonRel_Delete");
                    tb.HasTrigger("BvTrBvPersonRel_Insert");
                });

            entity.HasIndex(e => new { e.PersonSid, e.ObjectSid }, "Pk_BvPersonRel")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.ObjectSid).HasColumnName("ObjectSID");
            entity.Property(e => e.PersonSid).HasColumnName("PersonSID");
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
        });

        modelBuilder.Entity<BvPromotionHistory>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.CellInfo).IsRequired();
            entity.Property(e => e.FiredTime).HasColumnType("datetime");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.QuotaName)
                .IsRequired()
                .HasMaxLength(256)
                .HasColumnName("quotaName");
        });

        modelBuilder.Entity<BvQuotaBalancing>(entity =>
        {
            entity.HasKey(e => new { e.SurveyId, e.QuotaId });

            entity.Property(e => e.SurveyId).HasColumnName("surveyId");
            entity.Property(e => e.QuotaId).HasColumnName("quotaId");
            entity.Property(e => e.Priority)
                .HasDefaultValue(500)
                .HasColumnName("priority");
            entity.Property(e => e.PromotionCoefficient)
                .HasDefaultValue(0.8f)
                .HasColumnName("promotionCoefficient");
            entity.Property(e => e.PromotionThreshold).HasColumnName("promotionThreshold");
            entity.Property(e => e.QuotaName)
                .IsRequired()
                .HasMaxLength(256)
                .HasColumnName("quotaName");

            entity.HasOne(d => d.Survey).WithMany(p => p.BvQuotaBalancing)
                .HasForeignKey(d => d.SurveyId)
                .HasConstraintName("FK_BvQuotaBalancing_surveyId");
        });

        modelBuilder.Entity<BvQuotaFilter>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => e.SurveyId, "IX_BvQuotaFilter_Clustered_SurveyId").IsClustered();

            entity.Property(e => e.FieldName).IsRequired();
            entity.Property(e => e.SurveyId).HasColumnName("surveyId");

            entity.HasOne(d => d.Survey).WithMany()
                .HasForeignKey(d => d.SurveyId)
                .HasConstraintName("FK_BvQuotaFilter_surveyId");
        });

        modelBuilder.Entity<BvReplicationColumns>(entity =>
        {
            entity.HasKey(e => new { e.TableId, e.ColumnId });

            entity.Property(e => e.TableId).HasColumnName("TableID");
            entity.Property(e => e.ColumnId).HasColumnName("ColumnID");
            entity.Property(e => e.ColumnName)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<BvReplicationTables>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.PrimaryKey)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.TableName)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<BvReport>(entity =>
        {
            entity.HasKey(e => e.RptId).HasName("PK__BvReport__267ABA7A");

            entity.Property(e => e.RptId).HasColumnName("Rpt_ID");
            entity.Property(e => e.RptDialogFileName)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("Rpt_DialogFileName");
            entity.Property(e => e.RptFileName)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("Rpt_FileName");
            entity.Property(e => e.RptName)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("Rpt_Name");
            entity.Property(e => e.RptTargetClassId).HasColumnName("Rpt_TargetClassID");
        });

        modelBuilder.Entity<BvReportBatch>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.PersonSid).HasColumnName("PersonSID");
            entity.Property(e => e.ReportId).HasColumnName("ReportID");
            entity.Property(e => e.TimeCreated).HasColumnType("datetime");

            entity.HasOne(d => d.Report).WithMany(p => p.BvReportBatch)
                .HasForeignKey(d => d.ReportId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BvReportBatch_BvReport");
        });

        modelBuilder.Entity<BvReportParam>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.BatchId).HasColumnName("BatchID");
            entity.Property(e => e.ParamId).HasColumnName("ParamID");

            entity.HasOne(d => d.Batch).WithMany()
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BvReportParam_BvReportBatch");
        });

        modelBuilder.Entity<BvRole>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PkBvRole");

            entity.Property(e => e.RoleId)
                .ValueGeneratedNever()
                .HasColumnName("RoleID");
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<BvSampleStatusSummary>(entity =>
        {
            entity.HasKey(e => new { e.SurveySid, e.Its, e.IsCati }).HasName("Pk_BvSampleStatusSummary");

            entity.HasIndex(e => e.Its, "IX_BvSampleStatusSummary_ITS");

            entity.Property(e => e.SurveySid).HasColumnName("SurveySID");
            entity.Property(e => e.Its).HasColumnName("ITS");
        });

        modelBuilder.Entity<BvSampleStatusSummaryDelta>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("BvSampleStatusSummaryDelta_PK_ID");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Its).HasColumnName("ITS");
            entity.Property(e => e.SurveySid).HasColumnName("SurveySID");
        });

        modelBuilder.Entity<BvSamples>(entity =>
        {
            entity.HasKey(e => new { e.BatchId, e.SampleType }).HasName("Pk_BvSamples");

            entity.HasIndex(e => new { e.SurveySid, e.StartedTime }, "ix_BvSamples");

            entity.HasIndex(e => new { e.State, e.SampleType }, "ix_BvSamples1");

            entity.Property(e => e.BatchId).HasColumnName("BatchID");
            entity.Property(e => e.FinishedTime).HasColumnType("datetime");
            entity.Property(e => e.StartedTime).HasColumnType("datetime");
            entity.Property(e => e.StateDescription).IsRequired();
            entity.Property(e => e.SurveySid).HasColumnName("SurveySID");
        });

        modelBuilder.Entity<BvSchedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId);

            entity.HasIndex(e => e.Name, "UQ_BvSchedule_Name").IsUnique();

            entity.Property(e => e.ScheduleId)
                .ValueGeneratedNever()
                .HasColumnName("ScheduleID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.DesignStateGroupId).HasColumnName("DesignStateGroupID");
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.XmlInUse)
                .IsRequired()
                .HasDefaultValue("");
            entity.Property(e => e.XmlUnderDev)
                .IsRequired()
                .HasDefaultValue("");

            entity.HasOne(d => d.DesignStateGroup).WithMany(p => p.BvSchedule)
                .HasForeignKey(d => d.DesignStateGroupId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_BvSchedule_BvStateGroup");
        });

        modelBuilder.Entity<BvScheduleError>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK_BvScheduleError_ID")
                .IsClustered(false);

            entity.HasIndex(e => new { e.ScheduleId, e.Timestamp }, "IX_BvScheduleError_ScheduleID_Timestamp").IsClustered();

            entity.Property(e => e.Action)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.ExtendedStatus)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.Message).IsRequired();
            entity.Property(e => e.RuleNumber)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.ScheduleId).HasColumnName("ScheduleID");
            entity.Property(e => e.Timestamp).HasColumnType("datetime");
            entity.Property(e => e.TriggeredBy)
                .IsRequired()
                .HasMaxLength(255);

            entity.HasOne(d => d.Schedule).WithMany(p => p.BvScheduleError)
                .HasForeignKey(d => d.ScheduleId)
                .HasConstraintName("FK_BvScheduleError_BvSchedule.table");
        });

        modelBuilder.Entity<BvScheduleParam>(entity =>
        {
            entity.HasKey(e => new { e.ScheduleId, e.SurveySid, e.ParamId }).HasName("PK_BvScheduleParam_SurveySIDParamID");

            entity.Property(e => e.ScheduleId).HasColumnName("ScheduleID");
            entity.Property(e => e.SurveySid).HasColumnName("SurveySID");
            entity.Property(e => e.ParamId).HasColumnName("ParamID");
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(256);
        });

        modelBuilder.Entity<BvScheduledEmailReports>(entity =>
        {
            entity.HasKey(e => e.ReportType).HasName("PK_BvScheduledEmailReports_ReportType");

            entity.Property(e => e.ReportType).ValueGeneratedNever();
            entity.Property(e => e.LastSent).HasColumnType("datetime");
        });

        modelBuilder.Entity<BvSchedulingScriptLog>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK_BvSchedulingScriptLog_ID")
                .IsClustered(false);

            entity.HasIndex(e => new { e.SurveySid, e.InterviewId }, "IX_BvSchedulingScriptLog_SurveySid_InterviewId").IsClustered();

            entity.HasIndex(e => e.Timestamp, "IX_BvSchedulingScriptLog_TimeStamp");

            entity.Property(e => e.LogMessages).IsRequired();
            entity.Property(e => e.ScheduleId).HasColumnName("ScheduleID");
            entity.Property(e => e.Timestamp).HasColumnType("datetime");
        });

        modelBuilder.Entity<BvSearchableFields>(entity =>
        {
            entity.HasKey(e => new { e.SurveyId, e.ColumnId, e.TableId });
        });

        modelBuilder.Entity<BvSearchableFieldsOrdered>(entity =>
        {
            entity.HasKey(e => new { e.SurveyId, e.FieldName });

            entity.Property(e => e.FieldName).HasMaxLength(128);

            entity.HasOne(d => d.Survey).WithMany(p => p.BvSearchableFieldsOrdered)
                .HasForeignKey(d => d.SurveyId)
                .HasConstraintName("FK_BvSearchableFieldsOrdered_SurveyId");
        });

        modelBuilder.Entity<BvShift>(entity =>
        {
            entity.HasKey(e => new { e.OwnerSid, e.Id }).HasName("BvPkShIFt");

            entity.ToTable(tb =>
                {
                    tb.HasTrigger("TrShiftDelete");
                    tb.HasTrigger("TrShiftInsert");
                    tb.HasTrigger("TrShiftUpdate");
                });

            entity.Property(e => e.OwnerSid).HasColumnName("OwnerSID");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.FinishTime).HasColumnType("datetime");
            entity.Property(e => e.ShiftTypeId).HasColumnName("ShiftTypeID");
            entity.Property(e => e.StartTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<BvShiftType>(entity =>
        {
            entity.HasKey(e => e.ObjectId);

            entity.HasIndex(e => new { e.OwnerSid, e.Name }, "IX_BvShiftType").IsUnique();

            entity.Property(e => e.ObjectId).HasColumnName("ObjectID");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.OwnerSid).HasColumnName("OwnerSID");
        });

        modelBuilder.Entity<BvShiftZones>(entity =>
        {
            entity.HasIndex(e => new { e.TimeZoneId, e.ShiftTypeId }, "IX_BvShiftZones").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ShiftTypeId).HasColumnName("ShiftTypeID");
            entity.Property(e => e.TimeZoneId).HasColumnName("TimeZoneID");
        });

        modelBuilder.Entity<BvSidcounter>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("BvSIDCounter");

            entity.Property(e => e.Sid).HasColumnName("SID");
        });

        modelBuilder.Entity<BvStartedServices>(entity =>
        {
            entity.HasKey(e => new { e.MachineName, e.ServiceName });

            entity.Property(e => e.MachineName).HasMaxLength(128);
            entity.Property(e => e.ServiceName).HasMaxLength(128);
        });

        modelBuilder.Entity<BvState>(entity =>
        {
            entity.HasKey(e => new { e.StateGroupId, e.StateId });

            entity.Property(e => e.StateGroupId).HasColumnName("StateGroupID");
            entity.Property(e => e.StateId).HasColumnName("StateID");
            entity.Property(e => e.AaporCode).HasMaxLength(10);
            entity.Property(e => e.Da).HasColumnName("DA");
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.Priority).HasDefaultValue(1);
        });

        modelBuilder.Entity<BvStateGroup>(entity =>
        {
            entity.HasKey(e => e.Id).IsClustered(false);

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<BvSupervisorAssignment>(entity =>
        {
            entity.HasKey(e => e.Name);

            entity.Property(e => e.Name).HasMaxLength(256);
        });

        modelBuilder.Entity<BvSupervisorSettings>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => new { e.SettingType, e.UserName }, "IX_BvSupervisorSettings_SettingType_UserName").IsClustered();

            entity.HasIndex(e => new { e.SettingType, e.UserName, e.SurveyId }, "IX_BvSupervisorSettings_SettingType_UserName_SurveyId").IsUnique();

            entity.Property(e => e.SettingType)
                .IsRequired()
                .HasMaxLength(64)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<BvSupervisorsActive>(entity =>
        {
            entity.HasKey(e => e.UserName);

            entity.Property(e => e.UserName).HasMaxLength(255);
            entity.Property(e => e.LastActiveTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<BvSurvey>(entity =>
        {
            entity.HasKey(e => e.Sid).HasName("PkBvSurvey");

            entity.ToTable(tb => tb.HasTrigger("TrSurvey_Changed"));

            entity.HasIndex(e => new { e.State, e.Sid }, "IX_BvSurvey_SurveyActivity").IsUnique();

            entity.HasIndex(e => e.Name, "UQ_BvSurvey_1__33").IsUnique();

            entity.Property(e => e.Sid)
                .ValueGeneratedNever()
                .HasColumnName("SID");
            entity.Property(e => e.CfDbSchemaPath)
                .IsRequired()
                .HasMaxLength(255)
                .HasDefaultValue("");
            entity.Property(e => e.ClusteredQuotaName).HasMaxLength(256);
            entity.Property(e => e.Comment).HasMaxLength(100);
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasDefaultValue(" ");
            entity.Property(e => e.DestinationTableName).HasMaxLength(255);
            entity.Property(e => e.ExternalTransferType).HasDefaultValue((byte)1);
            entity.Property(e => e.InternalTransferType).HasDefaultValue((byte)1);
            entity.Property(e => e.IsLiveMonitoringEnabled).HasDefaultValue(true);
            entity.Property(e => e.LastTouchTime)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("smalldatetime");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasDefaultValue(" ");
            entity.Property(e => e.NotificationEmail).HasComment("Email address to receive emails triggered by scripting errors in an interview.");
            entity.Property(e => e.ScheduleId).HasColumnName("ScheduleID");
            entity.Property(e => e.StateGroupId).HasColumnName("StateGroupID");
            entity.Property(e => e.SurveySqlServerName).HasMaxLength(255);

            entity.HasOne(d => d.Schedule).WithMany(p => p.BvSurvey)
                .HasForeignKey(d => d.ScheduleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BvSurvey_Schedule");
        });

        modelBuilder.Entity<BvSurveyAssignmentOnCallCenter>(entity =>
        {
            entity.HasKey(e => new { e.SurveyId, e.CallCenterId });
        });

        modelBuilder.Entity<BvSurveyDialer>(entity =>
        {
            entity.HasKey(e => new { e.SurveyId, e.DialTypeId }).HasName("PK_BvSurveyDialer_SurveyId_DialTypeId");
        });

        modelBuilder.Entity<BvSurveyListAlertsViewConfiguration>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.IdlePeriodMaxCountOfChecks).HasDefaultValue(60);
            entity.Property(e => e.IdlePeriodMaxSeconds).HasDefaultValue(3600);
            entity.Property(e => e.LastCall).HasColumnType("datetime");
            entity.Property(e => e.SyncLastCall).HasColumnType("datetime");
            entity.Property(e => e.SyncUpdatingTime).HasDefaultValue(3600);
            entity.Property(e => e.UpdatingTime).HasDefaultValue(15);
        });

        modelBuilder.Entity<BvSurveyQuota>(entity =>
        {
            entity.HasKey(e => new { e.SurveyId, e.QuotaId });

            entity.Property(e => e.SurveyId).HasColumnName("SurveyID");
            entity.Property(e => e.QuotaId).HasColumnName("QuotaID");
            entity.Property(e => e.Email)
                .HasMaxLength(128)
                .IsUnicode(false);
            entity.Property(e => e.IsFcd).HasColumnName("IsFCD");
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(16)
                .IsUnicode(false);
            entity.Property(e => e.TableName)
                .IsRequired()
                .HasMaxLength(16)
                .IsUnicode(false);
            entity.Property(e => e.XmlData).HasColumnType("xml");

            entity.HasOne(d => d.Survey).WithMany(p => p.BvSurveyQuota)
                .HasForeignKey(d => d.SurveyId)
                .HasConstraintName("FK_BvSurveyQuota_Survey");
        });

        modelBuilder.Entity<BvSurveyQuotaCell>(entity =>
        {
            entity.HasKey(e => new { e.SurveyId, e.QuotaId, e.CellId });

            entity.Property(e => e.SurveyId).HasColumnName("SurveyID");
            entity.Property(e => e.QuotaId).HasColumnName("QuotaID");
            entity.Property(e => e.CellId).HasColumnName("CellID");
            entity.Property(e => e.IsOpen).HasDefaultValue(true);
            entity.Property(e => e.XmlData).HasColumnType("xml");

            entity.HasOne(d => d.BvSurveyQuota).WithMany(p => p.BvSurveyQuotaCell)
                .HasForeignKey(d => new { d.SurveyId, d.QuotaId })
                .HasConstraintName("FK_BvSurveyQuotaCell_SurveyQuota");
        });

        modelBuilder.Entity<BvSvySchedule>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable(tb =>
                {
                    tb.HasTrigger("BvTrBvSvySchedule_CallsDelete");
                    tb.HasTrigger("BvTrBvSvySchedule_CallsInsert");
                    tb.HasTrigger("BvTrBvSvySchedule_CallsUpdate");
                });

            entity.HasIndex(e => e.Id, "IX_BvSvyScheduleCallID").IsUnique();

            entity.HasIndex(e => new { e.SurveySid, e.ShiftTypeId, e.ExplicitSid, e.DialTypeId, e.CellId, e.Priority, e.TimeInShift, e.ExplicitType, e.CallOrder, e.InterviewId }, "IX_BvSvyScheduleMain")
                .IsUnique()
                .IsDescending(false, false, false, false, false, true, false, true, false, false);

            entity.HasIndex(e => new { e.SurveySid, e.Priority }, "IX_BvSvySchedule_Priority");

            entity.HasIndex(e => new { e.ExplicitSid, e.DialTypeId }, "IX_BvSvySchedule_Rel");

            entity.HasIndex(e => new { e.SurveySid, e.ShiftTypeId }, "IX_BvSvySchedule_ShiftTypeID");

            entity.HasIndex(e => new { e.SurveySid, e.CallState, e.DialTypeId, e.ShiftTypeId, e.ExplicitSid, e.TimeInShift, e.Priority }, "IX_BvSvySchedule_SurveySid_CallState_DialTypeId_ShiftTypeID_ExplicitSID_TimeInShift_Priority").IsDescending(false, false, false, false, false, false, true);

            entity.HasIndex(e => new { e.SurveySid, e.TimeInShift }, "IX_BvSvySchedule_TimeInShift");

            entity.HasIndex(e => e.ExpireTime, "IX_BvTime");

            entity.HasIndex(e => new { e.SurveySid, e.ShiftTypeId, e.ExplicitSid, e.DialTypeId, e.ConditionValue, e.Priority, e.TimeInShift, e.ExplicitType, e.CallOrder }, "IX_GetCallByCondition")
                .IsDescending(false, false, false, false, false, true, false, true, false)
                .HasFilter("([ConditionValue]<>(0))");

            entity.HasIndex(e => new { e.SurveySid, e.ShiftTypeId, e.ExplicitSid, e.DialTypeId, e.Priority, e.TimeInShift, e.ExplicitType, e.CallOrder }, "IX_GetCallBySurvey")
                .IsDescending(false, false, false, false, true, false, true, false)
                .HasFilter("([ConditionValue]<>(0))");

            entity.HasIndex(e => new { e.SurveySid, e.InterviewId }, "IX_Priority")
                .IsUnique()
                .IsClustered();

            entity.Property(e => e.ApptId).HasColumnName("ApptID");
            entity.Property(e => e.ExpireTime)
                .HasDefaultValue(new DateTime(9999, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                .HasColumnType("datetime");
            entity.Property(e => e.ExplicitSid).HasColumnName("ExplicitSID");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.InterviewId).HasColumnName("InterviewID");
            entity.Property(e => e.ShiftTypeId).HasColumnName("ShiftTypeID");
            entity.Property(e => e.SurveySid).HasColumnName("SurveySID");
            entity.Property(e => e.TimeInShift).HasColumnType("datetime");
        });

        modelBuilder.Entity<BvSvyScheduleRuntimeStatistics>(entity =>
        {
            entity.HasKey(e => new { e.SurveyId, e.ShiftTypeId, e.ExplicitSid });

            entity.Property(e => e.ShiftTypeId).HasColumnName("ShiftTypeID");
            entity.Property(e => e.ExplicitSid).HasColumnName("ExplicitSID");
        });

        modelBuilder.Entity<BvSvyScheduleRuntimeStatisticsDelta>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.ExplicitSid).HasColumnName("ExplicitSID");
            entity.Property(e => e.ShiftTypeId).HasColumnName("ShiftTypeID");
        });

        modelBuilder.Entity<BvSystemSettings>(entity =>
        {
            entity.HasKey(e => e.SystemName).HasName("PK_BvSystemSettings_SystemName");

            entity.Property(e => e.SystemName).HasMaxLength(256);
            entity.Property(e => e.Description).IsRequired();
            entity.Property(e => e.DisplayName).HasMaxLength(256);
            entity.Property(e => e.Group)
                .IsRequired()
                .HasMaxLength(256);
        });

        modelBuilder.Entity<BvSystemState>(entity =>
        {
            entity.HasKey(e => e.SystemName).HasName("PK_BvSystemState_SystemName");

            entity.Property(e => e.SystemName).HasMaxLength(256);
        });

        modelBuilder.Entity<BvTasks>(entity =>
        {
            entity.HasKey(e => e.PersonSid).HasName("PkBvTasks");

            entity.ToTable(tb => tb.HasTrigger("trBvTasksDelete"));

            entity.HasIndex(e => e.DialerId, "IX_BvTask_DialerId");

            entity.HasIndex(e => new { e.SurveySid, e.InterviewId }, "IX_BvTasks_SurveySID_InterviewId");

            entity.Property(e => e.PersonSid)
                .ValueGeneratedNever()
                .HasColumnName("PersonSID");
            entity.Property(e => e.CallCenterId).HasColumnName("CallCenterID");
            entity.Property(e => e.CallId).HasColumnName("CallID");
            entity.Property(e => e.CallOutcome).HasDefaultValue(-1);
            entity.Property(e => e.CurrentUtcTime)
                .HasComputedColumnSql("([dbo].[GetUtcNow]())", false)
                .HasColumnType("datetime");
            entity.Property(e => e.EncryptionIv)
                .IsRequired()
                .HasMaxLength(64)
                .HasColumnName("EncryptionIV");
            entity.Property(e => e.EncryptionKey)
                .IsRequired()
                .HasMaxLength(64);
            entity.Property(e => e.InterviewId).HasColumnName("InterviewID");
            entity.Property(e => e.IsLoginRctoDialer).HasColumnName("IsLoginRCToDialer");
            entity.Property(e => e.LastKeepAliveTime).HasColumnType("datetime");
            entity.Property(e => e.LockTime).HasColumnType("smalldatetime");
            entity.Property(e => e.NewSurveySid).HasColumnName("NewSurveySID");
            entity.Property(e => e.OpenEndReviewStartTime).HasColumnType("datetime");
            entity.Property(e => e.StartSessionTime).HasColumnType("datetime");
            entity.Property(e => e.StartTime).HasColumnType("datetime");
            entity.Property(e => e.State).HasMaxLength(256);
            entity.Property(e => e.StationExtensionNumber)
                .IsRequired()
                .HasMaxLength(256)
                .HasDefaultValue("");
            entity.Property(e => e.StationId)
                .IsRequired()
                .HasMaxLength(256)
                .HasDefaultValue("");
            entity.Property(e => e.SurveySid).HasColumnName("SurveySID");
            entity.Property(e => e.TimeCallDelivered).HasColumnType("datetime");
            entity.Property(e => e.TimeStateChanged).HasColumnType("datetime");
            entity.Property(e => e.TzId).HasColumnName("TzID");
        });

        modelBuilder.Entity<BvTelephoneBlacklist>(entity =>
        {
            entity.HasIndex(e => new { e.Type, e.TelephoneNumber }, "IX_BvTelephoneBlacklist").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(NEXT VALUE FOR [dbo].[BvTelephoneBlacklistIdSequence])");
            entity.Property(e => e.Comment)
                .HasMaxLength(74)
                .IsUnicode(false);
            entity.Property(e => e.TelephoneNumber)
                .IsRequired()
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Timestamp)
                .HasPrecision(0)
                .HasDefaultValueSql("(getutcdate())");
        });

        modelBuilder.Entity<BvThresholdIts>(entity =>
        {
            entity.HasKey(e => new { e.SurveySid, e.Its }).HasName("Pk_BvThresholdITS");

            entity.ToTable("BvThresholdITS");

            entity.Property(e => e.SurveySid).HasColumnName("SurveySID");
            entity.Property(e => e.Its).HasColumnName("ITS");
            entity.Property(e => e.Amber).HasDefaultValue(2147483647);
            entity.Property(e => e.Red).HasDefaultValue(2147483647);
        });

        modelBuilder.Entity<BvThresholdTypes>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Pk_BvThresholdTypes");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<BvThresholds>(entity =>
        {
            entity.HasKey(e => new { e.ObjectSid, e.ThresholdsTypeId }).HasName("PkBvThresholds");

            entity.Property(e => e.ObjectSid).HasColumnName("ObjectSID");
            entity.Property(e => e.ThresholdsTypeId).HasColumnName("ThresholdsTypeID");

            entity.HasOne(d => d.ThresholdsType).WithMany(p => p.BvThresholds)
                .HasForeignKey(d => d.ThresholdsTypeId)
                .HasConstraintName("FkBvThresholds_ThresholdTypes");
        });

        modelBuilder.Entity<BvTimeBreaksHistory>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK_BvTimeBreaksHistory_Id")
                .IsClustered(false);

            entity.HasIndex(e => new { e.InterviewerId, e.StartTime }, "IX_BvTimeBreaksHistory_Clustered");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Duration).HasComment("Duration is measured in seconds");
            entity.Property(e => e.StartTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<BvTimezone>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_BvTimezone_Id");

            entity.ToTable(tb =>
                {
                    tb.HasTrigger("TrTimezoneDelete");
                    tb.HasTrigger("TrTimezoneInsert");
                });

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.DaylightName)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.DaylightStart).HasColumnType("datetime");
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.ParentId).HasColumnName("ParentID");
            entity.Property(e => e.StandardName)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.StandardStart).HasColumnType("datetime");
        });

        modelBuilder.Entity<BvTimezoneMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_BvTimezoneMaster_Id");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.DaylightName)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.DaylightStart).HasColumnType("datetime");
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.StandardName)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.StandardStart).HasColumnType("datetime");
        });

        modelBuilder.Entity<BvTimezoneShift>(entity =>
        {
            entity.HasKey(e => new { e.OwnerSid, e.ShiftId, e.TimezoneId }).HasName("BvPkTimezoneShIFt");

            entity.ToTable(tb =>
                {
                    tb.HasTrigger("TrTimezoneShiftDelete");
                    tb.HasTrigger("TrTimezoneShiftInsert");
                    tb.HasTrigger("TrTimezoneShiftUpdate");
                });

            entity.Property(e => e.OwnerSid).HasColumnName("OwnerSID");
            entity.Property(e => e.ShiftId).HasColumnName("ShiftID");
            entity.Property(e => e.TimezoneId).HasColumnName("TimezoneID");
            entity.Property(e => e.FinishTime).HasColumnType("datetime");
            entity.Property(e => e.StartTime).HasColumnType("datetime");

            entity.HasOne(d => d.Timezone).WithMany(p => p.BvTimezoneShift)
                .HasForeignKey(d => d.TimezoneId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BvTimezoneShift_TimezoneID");
        });

        modelBuilder.Entity<BvTransferArrays>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => new { e.BatchId, e.ItemId }, "IX_BvTransferArrays").IsClustered();

            entity.Property(e => e.BatchId).HasColumnName("BatchID");
            entity.Property(e => e.ItemId).HasColumnName("ItemID");
        });

        modelBuilder.Entity<BvTransferBatches>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.LastBatchId).HasColumnName("LastBatchID");
        });

        modelBuilder.Entity<BvTzPeriodicalShifts>(entity =>
        {
            entity.HasKey(e => new { e.TzId, e.StartDt, e.FinishDt, e.OwnerId, e.ShiftId, e.TypeId }).HasName("pk_BvTzPeriodicalShifts");

            entity.Property(e => e.TzId).HasColumnName("tz_id");
            entity.Property(e => e.StartDt).HasColumnName("start_dt");
            entity.Property(e => e.FinishDt).HasColumnName("finish_dt");
            entity.Property(e => e.OwnerId).HasColumnName("owner_id");
            entity.Property(e => e.ShiftId).HasColumnName("shift_id");
            entity.Property(e => e.TypeId).HasColumnName("type_id");
        });

        modelBuilder.Entity<BvTzUnPeriodicalShifts>(entity =>
        {
            entity.HasKey(e => new { e.TzId, e.StartDt, e.FinishDt, e.OwnerId, e.ShiftId, e.TypeId }).HasName("pk_BvTzUnPeriodicalShifts");

            entity.Property(e => e.TzId).HasColumnName("tz_id");
            entity.Property(e => e.StartDt)
                .HasColumnType("smalldatetime")
                .HasColumnName("start_dt");
            entity.Property(e => e.FinishDt)
                .HasColumnType("smalldatetime")
                .HasColumnName("finish_dt");
            entity.Property(e => e.OwnerId).HasColumnName("owner_id");
            entity.Property(e => e.ShiftId).HasColumnName("shift_id");
            entity.Property(e => e.TypeId).HasColumnName("type_id");
        });

        modelBuilder.Entity<BvUserNotification>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.SendDate).HasColumnType("datetime");
            entity.Property(e => e.Subject).IsRequired();
        });

        modelBuilder.Entity<BvUserSurveyList>(entity =>
        {
            entity.HasKey(e => new { e.UserName, e.ListType, e.SurveyId }).HasName("PK_BvUserSurveyList_UserName_SurveyId");

            entity.HasIndex(e => new { e.UserName, e.ListType, e.AddedTime }, "IX_BvUserSurveyList_UserName_AddedTime");

            entity.Property(e => e.UserName).HasMaxLength(255);
            entity.Property(e => e.AddedTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<BvUserSurveyPermission>(entity =>
        {
            entity.HasKey(e => new { e.UserName, e.SurveySid }).HasName("pk_BvUserSurveyPermission");

            entity.HasIndex(e => e.SurveySid, "IX_BvUserSurveyPermission_SurveySID");

            entity.Property(e => e.UserName).HasMaxLength(255);
            entity.Property(e => e.SurveySid).HasColumnName("SurveySID");

            entity.HasOne(d => d.SurveyS).WithMany(p => p.BvUserSurveyPermission)
                .HasForeignKey(d => d.SurveySid)
                .HasConstraintName("FkBvUserSurveyPermission_Survey");
        });

        modelBuilder.Entity<BvVersionHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_BvVersionHistory_Id");

            entity.Property(e => e.ActiveUser).IsRequired();
            entity.Property(e => e.BranchName).IsRequired();
            entity.Property(e => e.DbUpateUtilityVersion).IsRequired();
            entity.Property(e => e.Description)
                .IsRequired()
                .HasComment("The description from ScriptDefinitionFile");
            entity.Property(e => e.Duration).HasComment("Time in milliseconds took to apply the script");
            entity.Property(e => e.IsAppliedDuringDbcreation).HasColumnName("IsAppliedDuringDBCreation");
            entity.Property(e => e.ScriptAppliedDate).HasColumnType("datetime");
            entity.Property(e => e.ScriptOutput).IsRequired();
            entity.Property(e => e.ScriptText).IsRequired();
        });

        modelBuilder.Entity<BvViewInnerShiftType>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("BvViewInnerShiftType");

            entity.Property(e => e.ShiftTypeName)
                .IsRequired()
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BvViewPersonAndGroup>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("BvViewPersonAndGroup");

            entity.Property(e => e.CallCenterId).HasColumnName("CallCenterID");
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.FullName)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.Sid).HasColumnName("SID");
        });

        modelBuilder.Entity<RestViewBreakHistory>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("RestView_BreakHistory");

            entity.Property(e => e.BreakTypeName).HasMaxLength(256);
            entity.Property(e => e.SurveyId).HasMaxLength(255);
        });

        modelBuilder.Entity<RestViewCallHistory>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("RestView_CallHistory");

            entity.Property(e => e.SurveyId).HasMaxLength(255);
            entity.Property(e => e.TelephoneNumber).HasMaxLength(255);
        });

        modelBuilder.Entity<RestViewGroup>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("RestView_Group");

            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<RestViewInterviewer>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("RestView_Interviewer");

            entity.Property(e => e.AutomaticSurveyId).HasMaxLength(255);
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.Location).HasMaxLength(256);
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<RestViewSurvey>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("RestView_Survey");

            entity.Property(e => e.SurveyId).HasMaxLength(255);
            entity.Property(e => e.SurveyName).HasMaxLength(255);
        });

        modelBuilder.Entity<SessionState>(entity =>
        {
            entity.HasKey(e => new { e.ResourceId, e.SessionId }).HasName("pk_session_state");

            entity.ToTable("session_state");

            entity.Property(e => e.ResourceId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("resource_id");
            entity.Property(e => e.SessionId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("session_id");
            entity.Property(e => e.ModifiedDate)
                .HasColumnType("datetime")
                .HasColumnName("modified_date");
            entity.Property(e => e.ResourceData)
                .HasColumnType("image")
                .HasColumnName("resource_data");
        });

        modelBuilder.Entity<VLogins>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vLogins");

            entity.Property(e => e.Cnt).HasColumnName("cnt");
            entity.Property(e => e.Sid).HasColumnName("sid");
            entity.Property(e => e.SurveySid).HasColumnName("SurveySID");
        });
        modelBuilder.HasSequence("BvDialIdSequence");
        modelBuilder.HasSequence<int>("BvTelephoneBlacklistIdSequence");
        modelBuilder.HasSequence<int>("CustomTimezoneIdSequence").StartsAt(1000L);
        modelBuilder.HasSequence<int>("LinkedInterviewSessionSequence");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
