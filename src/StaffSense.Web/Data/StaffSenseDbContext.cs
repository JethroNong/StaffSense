using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using StaffSense.Web.Data.Entities;
using StaffSense.Web.Data.Migrations;
using StaffSense.Web.Models;

namespace StaffSense.Web.Data;

public class StaffSenseDbContext : DbContext
{
    public StaffSenseDbContext(DbContextOptions<StaffSenseDbContext> options)
        : base(options)
    {
    }

    public DbSet<ComplianceSnapshotEntity> ComplianceSnapshots => Set<ComplianceSnapshotEntity>();
    public DbSet<EmployeeEntity> Employees => Set<EmployeeEntity>();
    public DbSet<FieldDefinitionEntity> FieldDefinitions => Set<FieldDefinitionEntity>();
    public DbSet<FieldOptionEntity> FieldOptions => Set<FieldOptionEntity>();
    public DbSet<IntegrationEventEntity> IntegrationEvents => Set<IntegrationEventEntity>();
    public DbSet<IntegrationStateEntity> IntegrationState => Set<IntegrationStateEntity>();
    public DbSet<JobRoleEntity> JobRoles => Set<JobRoleEntity>();
    public DbSet<JobRoleComplianceRequirementEntity> JobRoleComplianceRequirements => Set<JobRoleComplianceRequirementEntity>();
    public DbSet<LeaveBalanceEntity> LeaveBalances => Set<LeaveBalanceEntity>();
    public DbSet<LeaveRequestEntity> LeaveRequests => Set<LeaveRequestEntity>();
    public DbSet<LeaveRequestScenarioEntity> LeaveRequestScenarios => Set<LeaveRequestScenarioEntity>();
    public DbSet<LeaveRequestAlertEntity> LeaveRequestAlerts => Set<LeaveRequestAlertEntity>();
    public DbSet<LeaveRequestAuditEntryEntity> LeaveRequestAuditTrail => Set<LeaveRequestAuditEntryEntity>();
    public DbSet<TeamCalendarEntryEntity> TeamCalendarEntries => Set<TeamCalendarEntryEntity>();
    public DbSet<MasterDocumentEntity> MasterDocuments => Set<MasterDocumentEntity>();
    public DbSet<MasterDocumentVersionEntity> MasterDocumentVersions => Set<MasterDocumentVersionEntity>();
    public DbSet<MasterDocumentReferenceEntity> MasterDocumentReferences => Set<MasterDocumentReferenceEntity>();
    public DbSet<MasterDocumentQualityChecklistEntity> MasterDocumentQualityChecklist => Set<MasterDocumentQualityChecklistEntity>();
    public DbSet<MasterDocumentAuditEntryEntity> MasterDocumentAuditEntries => Set<MasterDocumentAuditEntryEntity>();
    public DbSet<MasterDocumentFileEntity> MasterDocumentFiles => Set<MasterDocumentFileEntity>();
    public DbSet<MasterDocumentTaskEntity> MasterDocumentTasks => Set<MasterDocumentTaskEntity>();
    public DbSet<MasterDocumentApprovalRecordEntity> MasterDocumentApprovalRecords => Set<MasterDocumentApprovalRecordEntity>();
    public DbSet<MasterDocumentConformanceReportEntity> MasterDocumentConformanceReports => Set<MasterDocumentConformanceReportEntity>();
    public DbSet<MasterDocumentRelevanceLinkEntity> MasterDocumentRelevanceLinks => Set<MasterDocumentRelevanceLinkEntity>();
    public DbSet<MasterDocumentTrainingAssignmentEntity> MasterDocumentTrainingAssignments => Set<MasterDocumentTrainingAssignmentEntity>();
    public DbSet<MasterDocumentDistributionLogEntity> MasterDocumentDistributionLogs => Set<MasterDocumentDistributionLogEntity>();
    public DbSet<MasterDocumentBulkUpdateJobEntity> MasterDocumentBulkUpdateJobs => Set<MasterDocumentBulkUpdateJobEntity>();
    public DbSet<MasterDocumentNotificationEntity> MasterDocumentNotifications => Set<MasterDocumentNotificationEntity>();
    public DbSet<MasterDocumentAutomationRuleEntity> MasterDocumentAutomationRules => Set<MasterDocumentAutomationRuleEntity>();
    public DbSet<MasterDocumentTemplateEntity> MasterDocumentTemplates => Set<MasterDocumentTemplateEntity>();
    public DbSet<UserAccountEntity> UserAccounts => Set<UserAccountEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


        var snapshot = new StaffSenseDbContextModelSnapshot();


        var buildModel = typeof(ModelSnapshot).GetMethod("BuildModel", BindingFlags.Instance | BindingFlags.NonPublic);
        buildModel?.Invoke(snapshot, new object[] { modelBuilder });
        modelBuilder.Entity<ComplianceSnapshotEntity>()
            .Property(e => e.Status)
            .HasConversion<int>();

        modelBuilder.Entity<EmployeeEntity>()
            .Property(e => e.EmploymentType)
            .HasConversion<int>();

        modelBuilder.Entity<EmployeeEntity>()
            .Property(e => e.EmploymentStatus)
            .HasConversion<int>();

        modelBuilder.Entity<LeaveRequestEntity>()
            .Property(r => r.LeaveType)
            .HasConversion<int>();

        modelBuilder.Entity<LeaveRequestEntity>()
            .Property(r => r.Status)
            .HasMaxLength(128);
    }
}
