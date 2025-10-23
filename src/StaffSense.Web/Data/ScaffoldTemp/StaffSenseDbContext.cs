using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class StaffSenseDbContext : DbContext
{
    public StaffSenseDbContext()
    {
    }

    public StaffSenseDbContext(DbContextOptions<StaffSenseDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ComplianceSnapshot> ComplianceSnapshots { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<FieldDefinition> FieldDefinitions { get; set; }

    public virtual DbSet<FieldOption> FieldOptions { get; set; }

    public virtual DbSet<IntegrationEvent> IntegrationEvents { get; set; }

    public virtual DbSet<IntegrationState> IntegrationStates { get; set; }

    public virtual DbSet<JobRole> JobRoles { get; set; }

    public virtual DbSet<JobRoleComplianceRequirement> JobRoleComplianceRequirements { get; set; }

    public virtual DbSet<LeaveBalance> LeaveBalances { get; set; }

    public virtual DbSet<LeaveRequest> LeaveRequests { get; set; }

    public virtual DbSet<LeaveRequestAlert> LeaveRequestAlerts { get; set; }

    public virtual DbSet<LeaveRequestAuditTrail> LeaveRequestAuditTrails { get; set; }

    public virtual DbSet<LeaveRequestScenario> LeaveRequestScenarios { get; set; }

    public virtual DbSet<MasterDocument> MasterDocuments { get; set; }

    public virtual DbSet<MasterDocumentApprovalRecord> MasterDocumentApprovalRecords { get; set; }

    public virtual DbSet<MasterDocumentAuditEntry> MasterDocumentAuditEntries { get; set; }

    public virtual DbSet<MasterDocumentAutomationRule> MasterDocumentAutomationRules { get; set; }

    public virtual DbSet<MasterDocumentBulkUpdateJob> MasterDocumentBulkUpdateJobs { get; set; }

    public virtual DbSet<MasterDocumentConformanceReport> MasterDocumentConformanceReports { get; set; }

    public virtual DbSet<MasterDocumentDistributionLog> MasterDocumentDistributionLogs { get; set; }

    public virtual DbSet<MasterDocumentFile> MasterDocumentFiles { get; set; }

    public virtual DbSet<MasterDocumentNotification> MasterDocumentNotifications { get; set; }

    public virtual DbSet<MasterDocumentQualityChecklist> MasterDocumentQualityChecklists { get; set; }

    public virtual DbSet<MasterDocumentReference> MasterDocumentReferences { get; set; }

    public virtual DbSet<MasterDocumentRelevanceLink> MasterDocumentRelevanceLinks { get; set; }

    public virtual DbSet<MasterDocumentTask> MasterDocumentTasks { get; set; }

    public virtual DbSet<MasterDocumentTemplate> MasterDocumentTemplates { get; set; }

    public virtual DbSet<MasterDocumentTrainingAssignment> MasterDocumentTrainingAssignments { get; set; }

    public virtual DbSet<MasterDocumentVersion> MasterDocumentVersions { get; set; }

    public virtual DbSet<TeamCalendarEntry> TeamCalendarEntries { get; set; }

    public virtual DbSet<UserAccount> UserAccounts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=StaffSenseDemo;Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComplianceSnapshot>(entity =>
        {
            entity.HasIndex(e => new { e.EmployeeId, e.Document }, "IX_ComplianceSnapshots_EmployeeId_Document").IsUnique();

            entity.Property(e => e.Category)
                .HasMaxLength(64)
                .HasDefaultValue("");
            entity.Property(e => e.ContentType)
                .HasMaxLength(128)
                .HasDefaultValue("");
            entity.Property(e => e.Document).HasMaxLength(128);
            entity.Property(e => e.DocumentChecksum)
                .HasMaxLength(128)
                .HasDefaultValue("");
            entity.Property(e => e.IssuedBy)
                .HasMaxLength(128)
                .HasDefaultValue("");
            entity.Property(e => e.Notes)
                .HasMaxLength(256)
                .HasDefaultValue("");
            entity.Property(e => e.OriginalFileName)
                .HasMaxLength(260)
                .HasDefaultValue("");
            entity.Property(e => e.ReferenceNumber)
                .HasMaxLength(64)
                .HasDefaultValue("");
            entity.Property(e => e.StorageProvider)
                .HasMaxLength(32)
                .HasDefaultValue("Local");
            entity.Property(e => e.StoredFileName)
                .HasMaxLength(260)
                .HasDefaultValue("");

            entity.HasOne(d => d.Employee).WithMany(p => p.ComplianceSnapshots).HasForeignKey(d => d.EmployeeId);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasIndex(e => e.JobRoleId, "IX_Employees_JobRoleId");

            entity.HasIndex(e => new { e.TenantId, e.Email }, "IX_Employees_TenantId_Email");

            entity.HasIndex(e => new { e.TenantId, e.EmployeeId }, "IX_Employees_TenantId_EmployeeId").IsUnique();

            entity.Property(e => e.AzureAdObjectId)
                .HasMaxLength(128)
                .HasDefaultValue("");
            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Department).HasMaxLength(64);
            entity.Property(e => e.Email)
                .HasMaxLength(256)
                .HasDefaultValue("");
            entity.Property(e => e.EmergencyContactName)
                .HasMaxLength(128)
                .HasDefaultValue("");
            entity.Property(e => e.EmergencyContactPhone)
                .HasMaxLength(32)
                .HasDefaultValue("");
            entity.Property(e => e.EmergencyContactRelationship)
                .HasMaxLength(64)
                .HasDefaultValue("");
            entity.Property(e => e.EmployeeId).HasMaxLength(32);
            entity.Property(e => e.EmployeeName).HasMaxLength(128);
            entity.Property(e => e.FirstName)
                .HasMaxLength(64)
                .HasDefaultValue("");
            entity.Property(e => e.JobTitle)
                .HasMaxLength(128)
                .HasDefaultValue("");
            entity.Property(e => e.LastName)
                .HasMaxLength(64)
                .HasDefaultValue("");
            entity.Property(e => e.Location)
                .HasMaxLength(128)
                .HasDefaultValue("");
            entity.Property(e => e.ManagerEmployeeId)
                .HasMaxLength(32)
                .HasDefaultValue("");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(32)
                .HasDefaultValue("");
            entity.Property(e => e.PrimaryRole).HasMaxLength(64);
            entity.Property(e => e.TenantId).HasMaxLength(64);
            entity.Property(e => e.UpdatedAtUtc).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.JobRole).WithMany(p => p.Employees)
                .HasForeignKey(d => d.JobRoleId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<FieldDefinition>(entity =>
        {
            entity.HasIndex(e => new { e.TenantId, e.Module, e.FieldKey }, "IX_FieldDefinitions_TenantId_Module_FieldKey").IsUnique();

            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.CreatedBy).HasMaxLength(128);
            entity.Property(e => e.DataType).HasMaxLength(32);
            entity.Property(e => e.Description).HasMaxLength(256);
            entity.Property(e => e.FieldKey).HasMaxLength(64);
            entity.Property(e => e.Label).HasMaxLength(128);
            entity.Property(e => e.Module).HasMaxLength(64);
            entity.Property(e => e.TenantId).HasMaxLength(64);
            entity.Property(e => e.UpdatedAtUtc).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.ValidationRulesJson).HasMaxLength(512);
        });

        modelBuilder.Entity<FieldOption>(entity =>
        {
            entity.HasIndex(e => new { e.FieldDefinitionId, e.Value }, "IX_FieldOptions_FieldDefinitionId_Value").IsUnique();

            entity.Property(e => e.Label).HasMaxLength(128);
            entity.Property(e => e.Value).HasMaxLength(128);

            entity.HasOne(d => d.FieldDefinition).WithMany(p => p.FieldOptions).HasForeignKey(d => d.FieldDefinitionId);
        });

        modelBuilder.Entity<IntegrationEvent>(entity =>
        {
            entity.HasIndex(e => new { e.ActorRole, e.TimestampUtc }, "IX_IntegrationEvents_ActorRole_TimestampUtc");

            entity.HasIndex(e => new { e.Channel, e.TimestampUtc }, "IX_IntegrationEvents_Channel_TimestampUtc");

            entity.HasIndex(e => e.TimestampUtc, "IX_IntegrationEvents_TimestampUtc");

            entity.Property(e => e.ActorRole).HasMaxLength(64);
            entity.Property(e => e.Channel).HasMaxLength(64);
            entity.Property(e => e.Message).HasMaxLength(512);
            entity.Property(e => e.TimestampUtc).HasDefaultValueSql("(sysutcdatetime())");
        });

        modelBuilder.Entity<IntegrationState>(entity =>
        {
            entity.ToTable("IntegrationState");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<JobRole>(entity =>
        {
            entity.HasIndex(e => new { e.TenantId, e.RoleId }, "IX_JobRoles_TenantId_RoleId").IsUnique();

            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Department).HasMaxLength(128);
            entity.Property(e => e.Description).HasMaxLength(256);
            entity.Property(e => e.Name).HasMaxLength(128);
            entity.Property(e => e.RiskTier).HasMaxLength(64);
            entity.Property(e => e.RoleId).HasMaxLength(64);
            entity.Property(e => e.TenantId).HasMaxLength(64);
            entity.Property(e => e.UpdatedAtUtc).HasDefaultValueSql("(sysutcdatetime())");
        });

        modelBuilder.Entity<JobRoleComplianceRequirement>(entity =>
        {
            entity.HasIndex(e => new { e.JobRoleId, e.Document }, "IX_JobRoleComplianceRequirements_JobRoleId_Document").IsUnique();

            entity.Property(e => e.Category).HasMaxLength(64);
            entity.Property(e => e.Document).HasMaxLength(128);
            entity.Property(e => e.Notes).HasMaxLength(256);
            entity.Property(e => e.ReminderLeadDays).HasDefaultValue(30);

            entity.HasOne(d => d.JobRole).WithMany(p => p.JobRoleComplianceRequirements).HasForeignKey(d => d.JobRoleId);
        });

        modelBuilder.Entity<LeaveBalance>(entity =>
        {
            entity.HasIndex(e => new { e.EmployeeId, e.LeaveType }, "IX_LeaveBalances_EmployeeId_LeaveType").IsUnique();

            entity.Property(e => e.Pending).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.Remaining).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.TotalAllocated).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.Used).HasColumnType("decimal(8, 2)");

            entity.HasOne(d => d.Employee).WithMany(p => p.LeaveBalances).HasForeignKey(d => d.EmployeeId);
        });

        modelBuilder.Entity<LeaveRequest>(entity =>
        {
            entity.HasIndex(e => e.EmployeeId, "IX_LeaveRequests_EmployeeId");

            entity.HasIndex(e => new { e.TenantId, e.SubmittedAtUtc }, "IX_LeaveRequests_TenantId_SubmittedAtUtc");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CalculatedCapacityPercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.CapacityThreshold).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Decision).HasMaxLength(128);
            entity.Property(e => e.ManagerDecision).HasMaxLength(128);
            entity.Property(e => e.ManagerNotes).HasMaxLength(512);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.Rationale).HasMaxLength(1024);
            entity.Property(e => e.RemainingBalance).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.RequestedDays).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.Status).HasMaxLength(128);
            entity.Property(e => e.TenantId).HasMaxLength(64);

            entity.HasOne(d => d.Employee).WithMany(p => p.LeaveRequests).HasForeignKey(d => d.EmployeeId);
        });

        modelBuilder.Entity<LeaveRequestAlert>(entity =>
        {
            entity.HasIndex(e => e.LeaveRequestId, "IX_LeaveRequestAlerts_LeaveRequestId");

            entity.Property(e => e.Message).HasMaxLength(512);

            entity.HasOne(d => d.LeaveRequest).WithMany(p => p.LeaveRequestAlerts).HasForeignKey(d => d.LeaveRequestId);
        });

        modelBuilder.Entity<LeaveRequestAuditTrail>(entity =>
        {
            entity.ToTable("LeaveRequestAuditTrail");

            entity.HasIndex(e => new { e.LeaveRequestId, e.TimestampUtc }, "IX_LeaveRequestAuditTrail_LeaveRequestId_TimestampUtc");

            entity.Property(e => e.Action).HasMaxLength(128);
            entity.Property(e => e.Details).HasMaxLength(1024);
            entity.Property(e => e.Source).HasMaxLength(64);

            entity.HasOne(d => d.LeaveRequest).WithMany(p => p.LeaveRequestAuditTrails).HasForeignKey(d => d.LeaveRequestId);
        });

        modelBuilder.Entity<LeaveRequestScenario>(entity =>
        {
            entity.HasIndex(e => e.LeaveRequestId, "IX_LeaveRequestScenarios_LeaveRequestId");

            entity.Property(e => e.ManualAlertsJson)
                .HasMaxLength(1024)
                .HasDefaultValue("[]");
            entity.Property(e => e.MaxAutoApprovalDays).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.OverrideCapacityPercent).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.OverrideRemainingBalance).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.LeaveRequest).WithMany(p => p.LeaveRequestScenarios).HasForeignKey(d => d.LeaveRequestId);
        });

        modelBuilder.Entity<MasterDocument>(entity =>
        {
            entity.HasIndex(e => e.CurrentVersionId, "IX_MasterDocuments_CurrentVersionId");

            entity.HasIndex(e => new { e.TenantId, e.DocNumber }, "IX_MasterDocuments_TenantId_DocNumber").IsUnique();

            entity.HasIndex(e => new { e.TenantId, e.DocumentKey }, "IX_MasterDocuments_TenantId_DocumentKey").IsUnique();

            entity.Property(e => e.ArchiveReason).HasMaxLength(256);
            entity.Property(e => e.ArchivedBy).HasMaxLength(128);
            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(128)
                .HasDefaultValue("");
            entity.Property(e => e.Department)
                .HasMaxLength(128)
                .HasDefaultValue("");
            entity.Property(e => e.DocNumber)
                .HasMaxLength(64)
                .HasDefaultValue("");
            entity.Property(e => e.DocumentKey).HasMaxLength(64);
            entity.Property(e => e.Location)
                .HasMaxLength(256)
                .HasDefaultValue("");
            entity.Property(e => e.MetadataJson)
                .HasMaxLength(2048)
                .HasDefaultValue("{}");
            entity.Property(e => e.Owner).HasMaxLength(128);
            entity.Property(e => e.OwnerContact)
                .HasMaxLength(128)
                .HasDefaultValue("");
            entity.Property(e => e.Status).HasMaxLength(32);
            entity.Property(e => e.TagsJson)
                .HasMaxLength(512)
                .HasDefaultValue("[]");
            entity.Property(e => e.TenantId).HasMaxLength(64);
            entity.Property(e => e.Title).HasMaxLength(256);
            entity.Property(e => e.Type).HasMaxLength(64);
            entity.Property(e => e.UpdatedAtUtc).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.UpdatedBy).HasMaxLength(128);

            entity.HasOne(d => d.CurrentVersion).WithMany(p => p.MasterDocuments).HasForeignKey(d => d.CurrentVersionId);
        });

        modelBuilder.Entity<MasterDocumentApprovalRecord>(entity =>
        {
            entity.HasIndex(e => new { e.MasterDocumentVersionId, e.Role }, "IX_MasterDocumentApprovalRecords_MasterDocumentVersionId_Role");

            entity.Property(e => e.ChecklistSnapshotJson).HasMaxLength(2048);
            entity.Property(e => e.Notes).HasMaxLength(512);
            entity.Property(e => e.Role).HasMaxLength(32);
            entity.Property(e => e.SignatureEnvelopeId).HasMaxLength(128);
            entity.Property(e => e.UserId).HasMaxLength(128);
            entity.Property(e => e.UserName).HasMaxLength(128);

            entity.HasOne(d => d.MasterDocumentVersion).WithMany(p => p.MasterDocumentApprovalRecords).HasForeignKey(d => d.MasterDocumentVersionId);
        });

        modelBuilder.Entity<MasterDocumentAuditEntry>(entity =>
        {
            entity.HasIndex(e => new { e.MasterDocumentId, e.TimestampUtc }, "IX_MasterDocumentAuditEntries_MasterDocumentId_TimestampUtc");

            entity.HasIndex(e => e.MasterDocumentVersionId, "IX_MasterDocumentAuditEntries_MasterDocumentVersionId");

            entity.Property(e => e.Action).HasMaxLength(64);
            entity.Property(e => e.Actor).HasMaxLength(128);
            entity.Property(e => e.Channel).HasMaxLength(256);
            entity.Property(e => e.CorrelationId).HasMaxLength(128);
            entity.Property(e => e.EntryHash)
                .HasMaxLength(128)
                .HasDefaultValue("");
            entity.Property(e => e.MetadataJson)
                .HasMaxLength(2048)
                .HasDefaultValue("");
            entity.Property(e => e.Notes).HasMaxLength(512);
            entity.Property(e => e.PreviousHash).HasMaxLength(128);
            entity.Property(e => e.TimestampUtc).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.MasterDocument).WithMany(p => p.MasterDocumentAuditEntries)
                .HasForeignKey(d => d.MasterDocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.MasterDocumentVersion).WithMany(p => p.MasterDocumentAuditEntries)
                .HasForeignKey(d => d.MasterDocumentVersionId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<MasterDocumentAutomationRule>(entity =>
        {
            entity.HasIndex(e => new { e.TenantId, e.RuleKey }, "IX_MasterDocumentAutomationRules_TenantId_RuleKey").IsUnique();

            entity.Property(e => e.ActionJson).HasMaxLength(2048);
            entity.Property(e => e.AppliesTo).HasMaxLength(64);
            entity.Property(e => e.ConditionJson).HasMaxLength(2048);
            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.CreatedBy).HasMaxLength(128);
            entity.Property(e => e.Description).HasMaxLength(512);
            entity.Property(e => e.Name).HasMaxLength(128);
            entity.Property(e => e.RuleKey).HasMaxLength(64);
            entity.Property(e => e.RuleType).HasMaxLength(32);
            entity.Property(e => e.Severity).HasMaxLength(32);
            entity.Property(e => e.TenantId).HasMaxLength(64);
            entity.Property(e => e.Trigger).HasMaxLength(64);
            entity.Property(e => e.UpdatedAtUtc).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.UpdatedBy).HasMaxLength(128);
        });

        modelBuilder.Entity<MasterDocumentBulkUpdateJob>(entity =>
        {
            entity.HasIndex(e => new { e.TenantId, e.RequestedAtUtc }, "IX_MasterDocumentBulkUpdateJobs_TenantId_RequestedAtUtc");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ManifestPath).HasMaxLength(2048);
            entity.Property(e => e.RequestedBy).HasMaxLength(128);
            entity.Property(e => e.ResultSummaryJson).HasMaxLength(2048);
            entity.Property(e => e.Status).HasMaxLength(32);
        });

        modelBuilder.Entity<MasterDocumentConformanceReport>(entity =>
        {
            entity.HasKey(e => e.MasterDocumentVersionId);

            entity.Property(e => e.MasterDocumentVersionId).ValueGeneratedNever();
            entity.Property(e => e.Classification).HasMaxLength(64);
            entity.Property(e => e.FormattingFindingsJson).HasMaxLength(2048);
            entity.Property(e => e.RegulatoryFindingsJson).HasMaxLength(2048);
            entity.Property(e => e.RegulatoryStandard).HasMaxLength(64);
            entity.Property(e => e.Score).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Status).HasMaxLength(32);
            entity.Property(e => e.StructuralFindingsJson).HasMaxLength(2048);
            entity.Property(e => e.SuggestedFixesJson).HasMaxLength(2048);

            entity.HasOne(d => d.MasterDocumentVersion).WithOne(p => p.MasterDocumentConformanceReport).HasForeignKey<MasterDocumentConformanceReport>(d => d.MasterDocumentVersionId);
        });

        modelBuilder.Entity<MasterDocumentDistributionLog>(entity =>
        {
            entity.HasIndex(e => e.MasterDocumentId, "IX_MasterDocumentDistributionLogs_MasterDocumentId");

            entity.HasIndex(e => new { e.MasterDocumentVersionId, e.RecipientReference, e.DistributedAtUtc }, "IX_MasterDocumentDistributionLogs_MasterDocumentVersionId_RecipientReference_DistributedAtUtc");

            entity.Property(e => e.Channel).HasMaxLength(64);
            entity.Property(e => e.Notes).HasMaxLength(512);
            entity.Property(e => e.RecipientReference).HasMaxLength(128);
            entity.Property(e => e.RecipientType).HasMaxLength(64);
            entity.Property(e => e.WatermarkToken).HasMaxLength(128);

            entity.HasOne(d => d.MasterDocument).WithMany(p => p.MasterDocumentDistributionLogs)
                .HasForeignKey(d => d.MasterDocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.MasterDocumentVersion).WithMany(p => p.MasterDocumentDistributionLogs).HasForeignKey(d => d.MasterDocumentVersionId);
        });

        modelBuilder.Entity<MasterDocumentFile>(entity =>
        {
            entity.HasIndex(e => new { e.MasterDocumentVersionId, e.StorageProvider }, "IX_MasterDocumentFiles_MasterDocumentVersionId_StorageProvider");

            entity.Property(e => e.Checksum).HasMaxLength(128);
            entity.Property(e => e.MimeType).HasMaxLength(128);
            entity.Property(e => e.Notes).HasMaxLength(512);
            entity.Property(e => e.StorageKey).HasMaxLength(512);
            entity.Property(e => e.StorageProvider).HasMaxLength(32);
            entity.Property(e => e.VirusScanStatus).HasMaxLength(64);

            entity.HasOne(d => d.MasterDocumentVersion).WithMany(p => p.MasterDocumentFiles).HasForeignKey(d => d.MasterDocumentVersionId);
        });

        modelBuilder.Entity<MasterDocumentNotification>(entity =>
        {
            entity.HasIndex(e => e.MasterDocumentId, "IX_MasterDocumentNotifications_MasterDocumentId");

            entity.HasIndex(e => e.MasterDocumentVersionId, "IX_MasterDocumentNotifications_MasterDocumentVersionId");

            entity.HasIndex(e => new { e.NotificationType, e.Status, e.CreatedAtUtc }, "IX_MasterDocumentNotifications_NotificationType_Status_CreatedAtUtc");

            entity.Property(e => e.NotificationType).HasMaxLength(64);
            entity.Property(e => e.PayloadJson).HasMaxLength(2048);
            entity.Property(e => e.Recipient).HasMaxLength(128);
            entity.Property(e => e.Status).HasMaxLength(32);

            entity.HasOne(d => d.MasterDocument).WithMany(p => p.MasterDocumentNotifications).HasForeignKey(d => d.MasterDocumentId);

            entity.HasOne(d => d.MasterDocumentVersion).WithMany(p => p.MasterDocumentNotifications).HasForeignKey(d => d.MasterDocumentVersionId);
        });

        modelBuilder.Entity<MasterDocumentQualityChecklist>(entity =>
        {
            entity.ToTable("MasterDocumentQualityChecklist");

            entity.HasIndex(e => new { e.MasterDocumentVersionId, e.Item }, "IX_MasterDocumentQualityChecklist_MasterDocumentVersionId_Item");

            entity.Property(e => e.Category)
                .HasMaxLength(64)
                .HasDefaultValue("");
            entity.Property(e => e.ChecklistName).HasMaxLength(128);
            entity.Property(e => e.CompletedBy).HasMaxLength(128);
            entity.Property(e => e.Item).HasMaxLength(256);
            entity.Property(e => e.Notes).HasMaxLength(512);
            entity.Property(e => e.RequiredRole).HasMaxLength(32);
            entity.Property(e => e.Severity)
                .HasMaxLength(32)
                .HasDefaultValue("");

            entity.HasOne(d => d.MasterDocumentVersion).WithMany(p => p.MasterDocumentQualityChecklists).HasForeignKey(d => d.MasterDocumentVersionId);
        });

        modelBuilder.Entity<MasterDocumentReference>(entity =>
        {
            entity.HasIndex(e => new { e.MasterDocumentId, e.SourceName }, "IX_MasterDocumentReferences_MasterDocumentId_SourceName").IsUnique();

            entity.Property(e => e.LastVerifiedBy).HasMaxLength(128);
            entity.Property(e => e.LinkMetadataJson)
                .HasMaxLength(1024)
                .HasDefaultValue("");
            entity.Property(e => e.Notes).HasMaxLength(512);
            entity.Property(e => e.ReferenceType).HasMaxLength(64);
            entity.Property(e => e.ReferenceUri).HasMaxLength(512);
            entity.Property(e => e.SourceName).HasMaxLength(128);
            entity.Property(e => e.VerificationStatus).HasMaxLength(32);

            entity.HasOne(d => d.MasterDocument).WithMany(p => p.MasterDocumentReferences).HasForeignKey(d => d.MasterDocumentId);
        });

        modelBuilder.Entity<MasterDocumentRelevanceLink>(entity =>
        {
            entity.HasIndex(e => new { e.MasterDocumentId, e.LinkType, e.TargetId }, "IX_MasterDocumentRelevanceLinks_MasterDocumentId_LinkType_TargetId");

            entity.HasIndex(e => e.MasterDocumentVersionId, "IX_MasterDocumentRelevanceLinks_MasterDocumentVersionId");

            entity.Property(e => e.AccessScope).HasMaxLength(64);
            entity.Property(e => e.LinkType).HasMaxLength(48);
            entity.Property(e => e.MetadataJson).HasMaxLength(512);
            entity.Property(e => e.TargetDisplay).HasMaxLength(256);
            entity.Property(e => e.TargetId).HasMaxLength(128);

            entity.HasOne(d => d.MasterDocument).WithMany(p => p.MasterDocumentRelevanceLinks)
                .HasForeignKey(d => d.MasterDocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.MasterDocumentVersion).WithMany(p => p.MasterDocumentRelevanceLinks)
                .HasForeignKey(d => d.MasterDocumentVersionId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<MasterDocumentTask>(entity =>
        {
            entity.HasIndex(e => new { e.MasterDocumentVersionId, e.Status }, "IX_MasterDocumentTasks_MasterDocumentVersionId_Status");

            entity.Property(e => e.AssignedRole).HasMaxLength(32);
            entity.Property(e => e.Category).HasMaxLength(64);
            entity.Property(e => e.Description).HasMaxLength(256);
            entity.Property(e => e.ResolutionNotes).HasMaxLength(512);
            entity.Property(e => e.ResolvedBy).HasMaxLength(128);
            entity.Property(e => e.Severity).HasMaxLength(32);
            entity.Property(e => e.Status).HasMaxLength(32);

            entity.HasOne(d => d.MasterDocumentVersion).WithMany(p => p.MasterDocumentTasks).HasForeignKey(d => d.MasterDocumentVersionId);
        });

        modelBuilder.Entity<MasterDocumentTemplate>(entity =>
        {
            entity.HasIndex(e => new { e.TenantId, e.TemplateKey }, "IX_MasterDocumentTemplates_TenantId_TemplateKey").IsUnique();

            entity.Property(e => e.ContentType).HasMaxLength(128);
            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.CreatedBy).HasMaxLength(128);
            entity.Property(e => e.Description).HasMaxLength(256);
            entity.Property(e => e.DocumentType).HasMaxLength(64);
            entity.Property(e => e.Hash).HasMaxLength(128);
            entity.Property(e => e.LifecycleStage).HasMaxLength(64);
            entity.Property(e => e.MetadataJson).HasMaxLength(1024);
            entity.Property(e => e.Name).HasMaxLength(128);
            entity.Property(e => e.StorageKey).HasMaxLength(260);
            entity.Property(e => e.StorageProvider).HasMaxLength(128);
            entity.Property(e => e.TagsJson).HasMaxLength(512);
            entity.Property(e => e.TemplateKey).HasMaxLength(64);
            entity.Property(e => e.TenantId).HasMaxLength(64);
            entity.Property(e => e.UpdatedAtUtc).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.UpdatedBy).HasMaxLength(128);
            entity.Property(e => e.VersionLabel).HasMaxLength(16);
        });

        modelBuilder.Entity<MasterDocumentTrainingAssignment>(entity =>
        {
            entity.HasIndex(e => e.MasterDocumentId, "IX_MasterDocumentTrainingAssignments_MasterDocumentId");

            entity.HasIndex(e => new { e.MasterDocumentVersionId, e.CurriculumId, e.AssignedRole }, "IX_MasterDocumentTrainingAssignments_MasterDocumentVersionId_CurriculumId_AssignedRole");

            entity.Property(e => e.AssignedDepartment).HasMaxLength(128);
            entity.Property(e => e.AssignedRole).HasMaxLength(128);
            entity.Property(e => e.CompletedBy).HasMaxLength(128);
            entity.Property(e => e.CurriculumId).HasMaxLength(128);
            entity.Property(e => e.Notes).HasMaxLength(512);

            entity.HasOne(d => d.MasterDocument).WithMany(p => p.MasterDocumentTrainingAssignments)
                .HasForeignKey(d => d.MasterDocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.MasterDocumentVersion).WithMany(p => p.MasterDocumentTrainingAssignments).HasForeignKey(d => d.MasterDocumentVersionId);
        });

        modelBuilder.Entity<MasterDocumentVersion>(entity =>
        {
            entity.HasIndex(e => new { e.MasterDocumentId, e.VersionLabel }, "IX_MasterDocumentVersions_MasterDocumentId_VersionLabel").IsUnique();

            entity.HasIndex(e => e.SupersedesVersionId, "IX_MasterDocumentVersions_SupersedesVersionId");

            entity.Property(e => e.ApprovedBySummary).HasMaxLength(256);
            entity.Property(e => e.ChangeSummary).HasMaxLength(512);
            entity.Property(e => e.ContentType).HasMaxLength(128);
            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.DiffSummaryJson)
                .HasMaxLength(1024)
                .HasDefaultValue("[]");
            entity.Property(e => e.FileChecksum).HasMaxLength(128);
            entity.Property(e => e.OcrTextLocation).HasMaxLength(512);
            entity.Property(e => e.OriginalFileName).HasMaxLength(260);
            entity.Property(e => e.ReasonForChange).HasMaxLength(512);
            entity.Property(e => e.ReviewerSummary).HasMaxLength(256);
            entity.Property(e => e.SourceLocation).HasMaxLength(512);
            entity.Property(e => e.Stage).HasMaxLength(32);
            entity.Property(e => e.Status).HasMaxLength(32);
            entity.Property(e => e.StoredFileName).HasMaxLength(260);
            entity.Property(e => e.TrainingCurriculumJson)
                .HasMaxLength(512)
                .HasDefaultValue("[]");
            entity.Property(e => e.UploadedBy).HasMaxLength(128);
            entity.Property(e => e.VersionLabel)
                .HasMaxLength(16)
                .HasDefaultValue("");

            entity.HasOne(d => d.MasterDocument).WithMany(p => p.MasterDocumentVersions).HasForeignKey(d => d.MasterDocumentId);

            entity.HasOne(d => d.SupersedesVersion).WithMany(p => p.InverseSupersedesVersion).HasForeignKey(d => d.SupersedesVersionId);
        });

        modelBuilder.Entity<TeamCalendarEntry>(entity =>
        {
            entity.HasIndex(e => new { e.EmployeeId, e.StartDate, e.EndDate }, "IX_TeamCalendarEntries_EmployeeId_StartDate_EndDate");

            entity.HasIndex(e => e.LeaveRequestId, "IX_TeamCalendarEntries_LeaveRequestId");

            entity.Property(e => e.DisplayName).HasMaxLength(128);

            entity.HasOne(d => d.Employee).WithMany(p => p.TeamCalendarEntries).HasForeignKey(d => d.EmployeeId);

            entity.HasOne(d => d.LeaveRequest).WithMany(p => p.TeamCalendarEntries).HasForeignKey(d => d.LeaveRequestId);
        });

        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.HasIndex(e => new { e.TenantId, e.NormalizedEmail }, "IX_UserAccounts_TenantId_NormalizedEmail").IsUnique();

            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.DisplayName).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
            entity.Property(e => e.Role)
                .HasMaxLength(64)
                .HasDefaultValue("Employee");
            entity.Property(e => e.TenantId)
                .HasMaxLength(64)
                .HasDefaultValue("demo");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
