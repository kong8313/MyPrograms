using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated
{
    public partial class CatiDatabaseContext
    {
        public virtual DbSet<RecordedInterview> RecordedInterview { get; set; }
        public virtual DbSet<CallHistory> CallHistory { get; set; }
        public virtual DbSet<SurveysListItem> SurveysListItem { get; set; }
        public virtual DbSet<InterviewsListItemOdata> InterviewsListItemOdata { get; set; }
        public virtual DbSet<InterviewersListItem> InterviewersListItem { get; set; }
        public virtual DbSet<BvHubDataChangeTracking> HubDataChangeTrackings { get; set; }
        public virtual DbSet<PersonGroupInfo> PersonGroupInfo { get; set; }
        public virtual DbSet<SurveyAssignmentListItem> SurveyAssignmentItem { get; set; }
        public virtual DbSet<QuotaCellWithAggregatedData> QuotaCellWithAggregatedData { get; set; }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => optionsBuilder.AddInterceptors(new OptionRecompileInterceptor());
        
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BvSupervisorSettings>(entity =>
            {
                entity.Metadata.IsKeyless = false;
                entity.HasKey(e => new { e.SettingType, e.UserName }).IsClustered();
            });

            modelBuilder.Entity<BvExternalTransferTelephoneNumberAssignment>(entity =>
            {
                entity.Metadata.IsKeyless = false;
                entity.HasKey(e => new { e.SurveyId, e.ExternalTransferTelephoneNumberId }).IsClustered();
            });

            modelBuilder.Entity<BvMembership>(entity =>
            {
                entity.Metadata.IsKeyless = false;
                entity.HasKey(e => new { e.Id }).IsClustered();
            });
            
            modelBuilder.Entity<RecordedInterview>().HasNoKey();
            modelBuilder.Entity<CallHistory>().HasNoKey();
            modelBuilder.Entity<SurveysListItem>().HasNoKey();
            modelBuilder.Entity<InterviewsListItemOdata>().HasNoKey();
            modelBuilder.Entity<InterviewersListItem>().HasNoKey();
            modelBuilder.Entity<PersonGroupInfo>().HasNoKey();
            modelBuilder.Entity<QuotaCellWithAggregatedData>().HasNoKey();
            modelBuilder.Entity<SurveyAssignmentListItem>().HasNoKey();
        }
    }
}
