using System;
using System.Collections.Generic;
using API.Dal.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Dal.Context;

public partial class CpaContext : DbContext
{
    public CpaContext(DbContextOptions<CpaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AppClient> AppClients { get; set; }

    public virtual DbSet<AppClientAnnualReport> AppClientAnnualReports { get; set; }

    public virtual DbSet<AppClientBank> AppClientBanks { get; set; }

    public virtual DbSet<AppClientComment> AppClientComments { get; set; }

    public virtual DbSet<AppClientCommentFile> AppClientCommentFiles { get; set; }

    public virtual DbSet<AppClientContact> AppClientContacts { get; set; }

    public virtual DbSet<AppClientFile> AppClientFiles { get; set; }

    public virtual DbSet<AppClientMikdamotEmploye> AppClientMikdamotEmployes { get; set; }

    public virtual DbSet<AppClientMonthlyMaamReport> AppClientMonthlyMaamReports { get; set; }

    public virtual DbSet<AppClientMonthlyReport> AppClientMonthlyReports { get; set; }

    public virtual DbSet<AppClientMonthlyReportHistory> AppClientMonthlyReportHistories { get; set; }

    public virtual DbSet<AppClientMontlyReportComment> AppClientMontlyReportComments { get; set; }

    public virtual DbSet<AppClientMontlyReportCommentFile> AppClientMontlyReportCommentFiles { get; set; }

    public virtual DbSet<AppClientMontlyReportCommentForClient> AppClientMontlyReportCommentForClients { get; set; }

    public virtual DbSet<AppClientMontlyReportFile> AppClientMontlyReportFiles { get; set; }

    public virtual DbSet<AppClientPassword> AppClientPasswords { get; set; }

    public virtual DbSet<AppClientSoftwarePassword> AppClientSoftwarePasswords { get; set; }

    public virtual DbSet<AppClientSupervisor> AppClientSupervisors { get; set; }

    public virtual DbSet<AppClientSupport> AppClientSupports { get; set; }

    public virtual DbSet<AppDiscussionFile> AppDiscussionFiles { get; set; }

    public virtual DbSet<AppFeedback> AppFeedbacks { get; set; }

    public virtual DbSet<AppFile> AppFiles { get; set; }

    public virtual DbSet<AppMasterClient> AppMasterClients { get; set; }

    public virtual DbSet<AppNote> AppNotes { get; set; }

    public virtual DbSet<AppNoteCheckbox> AppNoteCheckboxes { get; set; }

    public virtual DbSet<AppOffice> AppOffices { get; set; }

    public virtual DbSet<AppOfficeContact> AppOfficeContacts { get; set; }

    public virtual DbSet<AppOfficeFile> AppOfficeFiles { get; set; }

    public virtual DbSet<AppOfficePassword> AppOfficePasswords { get; set; }

    public virtual DbSet<AppTask> AppTasks { get; set; }

    public virtual DbSet<AppTaskDiscussion> AppTaskDiscussions { get; set; }

    public virtual DbSet<AppUser> AppUsers { get; set; }

    public virtual DbSet<AppUserAttendance> AppUserAttendances { get; set; }

    public virtual DbSet<ConfGloblaParamter> ConfGloblaParamters { get; set; }

    public virtual DbSet<Log> Logs { get; set; }

    public virtual DbSet<TBituachLeumiStatus> TBituachLeumiStatuses { get; set; }

    public virtual DbSet<TClientStatus> TClientStatuses { get; set; }

    public virtual DbSet<TClientType> TClientTypes { get; set; }

    public virtual DbSet<TCommentType> TCommentTypes { get; set; }

    public virtual DbSet<TDivuachType> TDivuachTypes { get; set; }

    public virtual DbSet<TFeedbackType> TFeedbackTypes { get; set; }

    public virtual DbSet<TFileTable> TFileTables { get; set; }

    public virtual DbSet<TGeneralTask> TGeneralTasks { get; set; }

    public virtual DbSet<THatamotBankStatus> THatamotBankStatuses { get; set; }

    public virtual DbSet<THatamotCartisimStatus> THatamotCartisimStatuses { get; set; }

    public virtual DbSet<TKsafimStatus> TKsafimStatuses { get; set; }

    public virtual DbSet<TMaamReportType> TMaamReportTypes { get; set; }

    public virtual DbSet<TMaamStatus> TMaamStatuses { get; set; }

    public virtual DbSet<TMikdamotStatus> TMikdamotStatuses { get; set; }

    public virtual DbSet<TMonthlyReportCommentType> TMonthlyReportCommentTypes { get; set; }

    public virtual DbSet<TNikuimStatus> TNikuimStatuses { get; set; }

    public virtual DbSet<TNoteType> TNoteTypes { get; set; }

    public virtual DbSet<TPensiaStatus> TPensiaStatuses { get; set; }

    public virtual DbSet<TSacharStatus> TSacharStatuses { get; set; }

    public virtual DbSet<TScharTirchaType> TScharTirchaTypes { get; set; }

    public virtual DbSet<TScreenType> TScreenTypes { get; set; }

    public virtual DbSet<TSugTipulType> TSugTipulTypes { get; set; }

    public virtual DbSet<TTaskStatus> TTaskStatuses { get; set; }

    public virtual DbSet<TTofes100Status> TTofes100Statuses { get; set; }

    public virtual DbSet<TUserRole> TUserRoles { get; set; }

    public virtual DbSet<TUserSupervisorType> TUserSupervisorTypes { get; set; }

    public virtual DbSet<TempStarterTable> TempStarterTables { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppClient>(entity =>
        {
            entity.HasKey(e => e.ClientId);

            entity.ToTable("App_Client");

            entity.Property(e => e.AchuzMikdamot).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.AchuzNikuyBamakor).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.Comment).HasMaxLength(1000);
            entity.Property(e => e.IdentityNumBenZug).HasMaxLength(10);
            entity.Property(e => e.MasavMosadSholeach).HasMaxLength(20);
            entity.Property(e => e.MasavNoseGemel).HasMaxLength(20);
            entity.Property(e => e.MasavNoseMascorot).HasMaxLength(20);
            entity.Property(e => e.MasavNoseSapakim).HasMaxLength(20);
            entity.Property(e => e.MisparHishiMikdamot).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.NikuyBamakorToDate).HasColumnType("datetime");
            entity.Property(e => e.PaymentSalaryType).HasMaxLength(50);
            entity.Property(e => e.ScharTirchaBeforeMaam).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ScharTirchaComment).HasMaxLength(500);
            entity.Property(e => e.TikMasHachnasaNum).HasMaxLength(100);
            entity.Property(e => e.TikNikuim).HasMaxLength(100);

            entity.HasOne(d => d.ClientType).WithMany(p => p.AppClients)
                .HasForeignKey(d => d.ClientTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_Client_T_ClientType");

            entity.HasOne(d => d.DivuahMaamReportType).WithMany(p => p.AppClientDivuahMaamReportTypes)
                .HasForeignKey(d => d.DivuahMaamReportTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_Client_T_DivuachType3");

            entity.HasOne(d => d.DivuahMikdamotType).WithMany(p => p.AppClientDivuahMikdamotTypes)
                .HasForeignKey(d => d.DivuahMikdamotTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_Client_T_DivuachType");

            entity.HasOne(d => d.DivuahNikuimBituachLeumiType).WithMany(p => p.AppClientDivuahNikuimBituachLeumiTypes)
                .HasForeignKey(d => d.DivuahNikuimBituachLeumiTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_Client_T_DivuachType1");

            entity.HasOne(d => d.DivuahNikuimMasAchnasaType).WithMany(p => p.AppClientDivuahNikuimMasAchnasaTypes)
                .HasForeignKey(d => d.DivuahNikuimMasAchnasaTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_Client_T_DivuachType2");

            entity.HasOne(d => d.ScharTirchaType).WithMany(p => p.AppClients)
                .HasForeignKey(d => d.ScharTirchaTypeId)
                .HasConstraintName("FK_App_Client_T_ScharTirchaType");

            entity.HasOne(d => d.SugTipulType).WithMany(p => p.AppClients)
                .HasForeignKey(d => d.SugTipulTypeId)
                .HasConstraintName("FK_App_Client_T_SugTipulType");
        });

        modelBuilder.Entity<AppClientAnnualReport>(entity =>
        {
            entity.HasKey(e => e.ClientAnnualReportId);

            entity.ToTable("App_ClientAnnualReport");

            entity.Property(e => e.Comment).HasMaxLength(200);
            entity.Property(e => e.ReportYear).HasMaxLength(4);

            entity.HasOne(d => d.Client).WithMany(p => p.AppClientAnnualReports)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientAnnualReport_App_Client");
        });

        modelBuilder.Entity<AppClientBank>(entity =>
        {
            entity.HasKey(e => e.ClientBankId);

            entity.ToTable("App_ClientBank");

            entity.Property(e => e.Link).HasMaxLength(200);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(100);
            entity.Property(e => e.PasswordSalt).HasMaxLength(128);
            entity.Property(e => e.UserName).HasMaxLength(100);
            entity.Property(e => e.UserNameEncrypt).HasMaxLength(128);

            entity.HasOne(d => d.Client).WithMany(p => p.AppClientBanks)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientBank_App_Client");
        });

        modelBuilder.Entity<AppClientComment>(entity =>
        {
            entity.HasKey(e => e.ClientCommentId).HasName("PK_App_Comment");

            entity.ToTable("App_ClientComment");

            entity.Property(e => e.Comment).HasMaxLength(1000);

            entity.HasOne(d => d.Client).WithMany(p => p.AppClientComments)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_Comment_App_Client");

            entity.HasOne(d => d.CommentType).WithMany(p => p.AppClientComments)
                .HasForeignKey(d => d.CommentTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_Comment_T_CommentType");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AppClientCommentCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_Comment_App_User");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK_App_Comment_App_Comment");

            entity.HasOne(d => d.UpdateByNavigation).WithMany(p => p.AppClientCommentUpdateByNavigations)
                .HasForeignKey(d => d.UpdateBy)
                .HasConstraintName("FK_App_Comment_App_User1");
        });

        modelBuilder.Entity<AppClientCommentFile>(entity =>
        {
            entity.HasKey(e => e.ClientCommentFileId).HasName("PK_App_ClientCommentFiles");

            entity.ToTable("App_ClientCommentFile");

            entity.Property(e => e.ClientCommentFileId).ValueGeneratedNever();
        });

        modelBuilder.Entity<AppClientContact>(entity =>
        {
            entity.HasKey(e => e.ClientContactId);

            entity.ToTable("App_ClientContact");

            entity.Property(e => e.Address).HasMaxLength(100);
            entity.Property(e => e.EmailAddress).HasMaxLength(50);
            entity.Property(e => e.IdentityNum).HasMaxLength(10);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.PhoneNumber).HasMaxLength(10);
            entity.Property(e => e.RoleDesc).HasMaxLength(200);

            entity.HasOne(d => d.Client).WithMany(p => p.AppClientContacts)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientContact_App_Client");
        });

        modelBuilder.Entity<AppClientFile>(entity =>
        {
            entity.HasKey(e => e.ClientFileId).HasName("PK_App_CLientFile");

            entity.ToTable("App_ClientFile");

            entity.Property(e => e.Comment).HasMaxLength(500);
            entity.Property(e => e.FileName).HasMaxLength(200);
            entity.Property(e => e.FileType).HasMaxLength(200);

            entity.HasOne(d => d.Client).WithMany(p => p.AppClientFiles)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_CLientFile_App_Client");
        });

        modelBuilder.Entity<AppClientMikdamotEmploye>(entity =>
        {
            entity.HasKey(e => e.ClientMikdamotEmployeId).HasName("PK_App_ClientMukdamotEmploye");

            entity.ToTable("App_ClientMikdamotEmploye");

            entity.Property(e => e.EmployeName).HasMaxLength(50);

            entity.HasOne(d => d.Client).WithMany(p => p.AppClientMikdamotEmployes)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientMukdamotEmploye_App_Client");
        });

        modelBuilder.Entity<AppClientMonthlyMaamReport>(entity =>
        {
            entity.HasKey(e => e.ClientMonthlyMaamReportId);

            entity.ToTable("App_ClientMonthlyMaamReport");

            entity.Property(e => e.Balance).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.InsertedDateTime).HasDefaultValueSql("(getdate())", "DF_App_ClientMonthlyMaamReport_InsertedDateTime");
            entity.Property(e => e.IskaotChayavot).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.IskaotMechushav).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.IskaotPturot).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Tsumot).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.TsumotLenechasim).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.VerCol)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.ClientMonthlyReport).WithMany(p => p.AppClientMonthlyMaamReports)
                .HasForeignKey(d => d.ClientMonthlyReportId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientMonthlyMaamReport_App_ClientMonthlyReport");

            entity.HasOne(d => d.InsertedByUser).WithMany(p => p.AppClientMonthlyMaamReports)
                .HasForeignKey(d => d.InsertedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientMonthlyMaamReport_App_User1");
        });

        modelBuilder.Entity<AppClientMonthlyReport>(entity =>
        {
            entity.HasKey(e => e.ClientMonthlyReportId);

            entity.ToTable("App_ClientMonthlyReport");

            entity.Property(e => e.BituhLeumiAmount).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Comment).HasMaxLength(1000);
            entity.Property(e => e.InsertedAtDateTime).HasDefaultValueSql("(getdate())", "DF_App_ClientMonthlyReport_InsertedAtDateTime");
            entity.Property(e => e.MaamAmount).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.MikdamotAmount).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.NikuimAmount).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.PensiaAmount).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.VerCol)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.BituachLeumiStatus).WithMany(p => p.AppClientMonthlyReports)
                .HasForeignKey(d => d.BituachLeumiStatusId)
                .HasConstraintName("FK_App_ClientMonthlyReport_T_BituachLeumiStatus");

            entity.HasOne(d => d.Client).WithMany(p => p.AppClientMonthlyReports)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientMonthlyReport_App_Client");

            entity.HasOne(d => d.HatamotBankStatus).WithMany(p => p.AppClientMonthlyReports)
                .HasForeignKey(d => d.HatamotBankStatusId)
                .HasConstraintName("FK_App_ClientMonthlyReport_T_HatamotBankStatus");

            entity.HasOne(d => d.HatamotCartisimStatus).WithMany(p => p.AppClientMonthlyReports)
                .HasForeignKey(d => d.HatamotCartisimStatusId)
                .HasConstraintName("FK_App_ClientMonthlyReport_T_HatamotCartisimStatus");

            entity.HasOne(d => d.KsafimStatus).WithMany(p => p.AppClientMonthlyReports)
                .HasForeignKey(d => d.KsafimStatusId)
                .HasConstraintName("FK_App_ClientMonthlyReport_T_KsafimStatus");

            entity.HasOne(d => d.MaamStatus).WithMany(p => p.AppClientMonthlyReports)
                .HasForeignKey(d => d.MaamStatusId)
                .HasConstraintName("FK_App_ClientMonthlyReport_T_MaamStatus");

            entity.HasOne(d => d.MikdamotStatus).WithMany(p => p.AppClientMonthlyReports)
                .HasForeignKey(d => d.MikdamotStatusId)
                .HasConstraintName("FK_App_ClientMonthlyReport_T_MikdamotStatus");

            entity.HasOne(d => d.NikuimStatus).WithMany(p => p.AppClientMonthlyReports)
                .HasForeignKey(d => d.NikuimStatusId)
                .HasConstraintName("FK_App_ClientMonthlyReport_T_NikuimStatus");

            entity.HasOne(d => d.PensiaStatus).WithMany(p => p.AppClientMonthlyReports)
                .HasForeignKey(d => d.PensiaStatusId)
                .HasConstraintName("FK_App_ClientMonthlyReport_T_PensiaStatus");

            entity.HasOne(d => d.SacharStatus).WithMany(p => p.AppClientMonthlyReports)
                .HasForeignKey(d => d.SacharStatusId)
                .HasConstraintName("FK_App_ClientMonthlyReport_T_SacharStatus");

            entity.HasOne(d => d.Tofes100Status).WithMany(p => p.AppClientMonthlyReports)
                .HasForeignKey(d => d.Tofes100StatusId)
                .HasConstraintName("FK_App_ClientMonthlyReport_T_Tofes100Status");

            entity.HasOne(d => d.UpdateByUser).WithMany(p => p.AppClientMonthlyReports)
                .HasForeignKey(d => d.UpdateByUserId)
                .HasConstraintName("FK_App_ClientMonthlyReport_App_User");
        });

        modelBuilder.Entity<AppClientMonthlyReportHistory>(entity =>
        {
            entity.HasKey(e => e.ClientMonthlyReportHistoryId).HasName("PK_App_ClientMonthlyReportHistory_1");

            entity.ToTable("App_ClientMonthlyReportHistory");

            entity.Property(e => e.ColumnName).HasMaxLength(256);
            entity.Property(e => e.ColumnValue).HasMaxLength(256);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())", "DF_App_ClientMonthlyReportHistory_CreatedAt");

            entity.HasOne(d => d.ClientMonthlyReport).WithMany(p => p.AppClientMonthlyReportHistories)
                .HasForeignKey(d => d.ClientMonthlyReportId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientMonthlyReportHistory_App_ClientMonthlyReport");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AppClientMonthlyReportHistories)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientMonthlyReportHistory_App_User");
        });

        modelBuilder.Entity<AppClientMontlyReportComment>(entity =>
        {
            entity.HasKey(e => e.ClientMontlyReportCommentId);

            entity.ToTable("App_ClientMontlyReportComment");

            entity.Property(e => e.Comment).HasMaxLength(1000);
            entity.Property(e => e.VerCol)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.ClientMonthlyReport).WithMany(p => p.AppClientMontlyReportComments)
                .HasForeignKey(d => d.ClientMonthlyReportId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientMontlyReportComment_App_ClientMonthlyReport");

            entity.HasOne(d => d.CommentType).WithMany(p => p.AppClientMontlyReportComments)
                .HasForeignKey(d => d.CommentTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientMontlyReportComment_T_MonthlyReportCommentType");

            entity.HasOne(d => d.InsertedByUser).WithMany(p => p.AppClientMontlyReportCommentInsertedByUsers)
                .HasForeignKey(d => d.InsertedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientMontlyReportComment_App_User");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK_App_ClientMontlyReportComment_App_ClientMontlyReportComment1");

            entity.HasOne(d => d.UpdateByUser).WithMany(p => p.AppClientMontlyReportCommentUpdateByUsers)
                .HasForeignKey(d => d.UpdateByUserId)
                .HasConstraintName("FK_App_ClientMontlyReportComment_App_User1");
        });

        modelBuilder.Entity<AppClientMontlyReportCommentFile>(entity =>
        {
            entity.HasKey(e => e.ClientMontlyReportCommentFileId);

            entity.ToTable("App_ClientMontlyReportCommentFile");

            entity.HasOne(d => d.ClientMontlyReportComment).WithMany(p => p.AppClientMontlyReportCommentFiles)
                .HasForeignKey(d => d.ClientMontlyReportCommentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientMontlyReportCommentFile_App_ClientMontlyReportComment");

            entity.HasOne(d => d.File).WithMany(p => p.AppClientMontlyReportCommentFiles)
                .HasForeignKey(d => d.FileId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientMontlyReportCommentFile_App_File");
        });

        modelBuilder.Entity<AppClientMontlyReportCommentForClient>(entity =>
        {
            entity.HasKey(e => e.ClientMontlyReportCommentForClientId).HasName("PK_s");

            entity.ToTable("App_ClientMontlyReportCommentForClient");

            entity.Property(e => e.ClientMontlyReportCommentForClientId).ValueGeneratedNever();
            entity.Property(e => e.Comment).HasMaxLength(1000);

            entity.HasOne(d => d.ClientMonthlyReport).WithMany(p => p.AppClientMontlyReportCommentForClients)
                .HasForeignKey(d => d.ClientMonthlyReportId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientMontlyReportCommentForClient_App_ClientMonthlyReport");

            entity.HasOne(d => d.InsertedByUser).WithMany(p => p.AppClientMontlyReportCommentForClients)
                .HasForeignKey(d => d.InsertedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientMontlyReportCommentForClient_App_User");
        });

        modelBuilder.Entity<AppClientMontlyReportFile>(entity =>
        {
            entity.HasKey(e => e.ClientMontlyReportFileId);

            entity.ToTable("App_ClientMontlyReportFile");

            entity.Property(e => e.Comment).HasMaxLength(1000);

            entity.HasOne(d => d.ClientMontlyReport).WithMany(p => p.AppClientMontlyReportFiles)
                .HasForeignKey(d => d.ClientMontlyReportId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientMontlyReportFile_App_ClientMonthlyReport");

            entity.HasOne(d => d.File).WithMany(p => p.AppClientMontlyReportFiles)
                .HasForeignKey(d => d.FileId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientMontlyReportFile_App_File");
        });

        modelBuilder.Entity<AppClientPassword>(entity =>
        {
            entity.HasKey(e => e.ClientSoftwarePasswordId).HasName("PK_App_ClientPasswords");

            entity.ToTable("App_ClientPassword");

            entity.Property(e => e.Comment).HasMaxLength(2000);
            entity.Property(e => e.Link).HasMaxLength(1000);
            entity.Property(e => e.Name)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Password).HasMaxLength(100);
            entity.Property(e => e.UserName).HasMaxLength(100);
        });

        modelBuilder.Entity<AppClientSoftwarePassword>(entity =>
        {
            entity.HasKey(e => e.ClientSoftwarePasswordId);

            entity.ToTable("App_ClientSoftwarePassword");

            entity.Property(e => e.Comment).HasMaxLength(2000);
            entity.Property(e => e.Link).HasMaxLength(1000);
            entity.Property(e => e.Password).HasMaxLength(100);
            entity.Property(e => e.SoftwareName).HasMaxLength(100);
            entity.Property(e => e.UserName).HasMaxLength(100);
            entity.Property(e => e.VerCol)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.ClientContact).WithMany(p => p.AppClientSoftwarePasswords)
                .HasForeignKey(d => d.ClientContactId)
                .HasConstraintName("FK_App_ClientSoftwarePassword_App_ClientContact");

            entity.HasOne(d => d.Client).WithMany(p => p.AppClientSoftwarePasswords)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientSoftwarePassword_App_Client");

            entity.HasOne(d => d.InsertedByUser).WithMany(p => p.AppClientSoftwarePasswordInsertedByUsers)
                .HasForeignKey(d => d.InsertedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientSoftwarePassword_App_User_Inserted");

            entity.HasOne(d => d.UpdateByUser).WithMany(p => p.AppClientSoftwarePasswordUpdateByUsers)
                .HasForeignKey(d => d.UpdateByUserId)
                .HasConstraintName("FK_App_ClientSoftwarePassword_App_User_Update");
        });

        modelBuilder.Entity<AppClientSupervisor>(entity =>
        {
            entity.HasKey(e => e.ClientSupervisorId);

            entity.ToTable("App_ClientSupervisor");

            entity.Property(e => e.Comment).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())", "DF_App_ClientSupervisor_InsertedDateTime");

            entity.HasOne(d => d.Client).WithMany(p => p.AppClientSupervisors)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientSupervisor_App_Client");

            entity.HasOne(d => d.CreateByNavigation).WithMany(p => p.AppClientSupervisorCreateByNavigations)
                .HasForeignKey(d => d.CreateBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientSupervisor_App_User1");

            entity.HasOne(d => d.SupervisorType).WithMany(p => p.AppClientSupervisors)
                .HasForeignKey(d => d.SupervisorTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientSupervisor_T_UserSupervisorType");

            entity.HasOne(d => d.UpdateByNavigation).WithMany(p => p.AppClientSupervisorUpdateByNavigations)
                .HasForeignKey(d => d.UpdateBy)
                .HasConstraintName("FK_App_ClientSupervisor_App_User2");

            entity.HasOne(d => d.UserSupervisor).WithMany(p => p.AppClientSupervisorUserSupervisors)
                .HasForeignKey(d => d.UserSupervisorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientSupervisor_App_User");
        });

        modelBuilder.Entity<AppClientSupport>(entity =>
        {
            entity.HasKey(e => e.ClientSupportId);

            entity.ToTable("App_ClientSupport");

            entity.Property(e => e.Comment).HasMaxLength(2000);
            entity.Property(e => e.Link).HasMaxLength(500);
            entity.Property(e => e.VerCol)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Client).WithMany(p => p.AppClientSupports)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientSupport_App_Client");

            entity.HasOne(d => d.InsertedByUser).WithMany(p => p.AppClientSupportInsertedByUsers)
                .HasForeignKey(d => d.InsertedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_ClientSupport_App_User");

            entity.HasOne(d => d.UpdateByUser).WithMany(p => p.AppClientSupportUpdateByUsers)
                .HasForeignKey(d => d.UpdateByUserId)
                .HasConstraintName("FK_App_ClientSupport_App_User1");
        });

        modelBuilder.Entity<AppDiscussionFile>(entity =>
        {
            entity.HasKey(e => e.DiscussionFileId);

            entity.ToTable("App_DiscussionFile");

            entity.Property(e => e.DiscussionFileId).ValueGeneratedOnAdd();
            entity.Property(e => e.FileName).HasMaxLength(200);
            entity.Property(e => e.FileType).HasMaxLength(100);

            entity.HasOne(d => d.DiscussionFile).WithOne(p => p.AppDiscussionFile)
                .HasForeignKey<AppDiscussionFile>(d => d.DiscussionFileId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_DiscussionFile_App_TaskDiscussion");
        });

        modelBuilder.Entity<AppFeedback>(entity =>
        {
            entity.HasKey(e => e.FeedbackId);

            entity.ToTable("App_Feedback");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())", "DF_App_Feedback_CreatedAt");
            entity.Property(e => e.FeedbackText).HasMaxLength(2000);

            entity.HasOne(d => d.FeedbackType).WithMany(p => p.AppFeedbacks)
                .HasForeignKey(d => d.FeedbackTypeId)
                .HasConstraintName("FK_App_Feedback_T_FeedbackType");

            entity.HasOne(d => d.ScreenType).WithMany(p => p.AppFeedbacks)
                .HasForeignKey(d => d.ScreenTypeId)
                .HasConstraintName("FK_App_Feedback_T_ScreenType");

            entity.HasOne(d => d.User).WithMany(p => p.AppFeedbacks)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_Feedback_App_User");
        });

        modelBuilder.Entity<AppFile>(entity =>
        {
            entity.HasKey(e => e.FileId);

            entity.ToTable("App_File");

            entity.Property(e => e.FileName).HasMaxLength(256);
            entity.Property(e => e.FilePath)
                .HasMaxLength(256)
                .HasComment("Uniq name for a file");
            entity.Property(e => e.FileTableId).HasComment("Wich table file connect to");
            entity.Property(e => e.FileType).HasMaxLength(256);

            entity.HasOne(d => d.InsertedByUser).WithMany(p => p.AppFileInsertedByUsers)
                .HasForeignKey(d => d.InsertedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_File_App_User");

            entity.HasOne(d => d.UpdateByUser).WithMany(p => p.AppFileUpdateByUsers)
                .HasForeignKey(d => d.UpdateByUserId)
                .HasConstraintName("FK_App_File_App_User1");
        });

        modelBuilder.Entity<AppMasterClient>(entity =>
        {
            entity.HasKey(e => e.MasterClientId);

            entity.ToTable("App_MasterClient");

            entity.Property(e => e.Addresss).HasMaxLength(500);
            entity.Property(e => e.Comment).HasMaxLength(4000);
            entity.Property(e => e.FirstName).HasMaxLength(256);
            entity.Property(e => e.LastName).HasMaxLength(256);
            entity.Property(e => e.OfficeName).HasMaxLength(256);
            entity.Property(e => e.S3bucketName)
                .HasMaxLength(256)
                .HasColumnName("S3BucketName");
        });

        modelBuilder.Entity<AppNote>(entity =>
        {
            entity.HasKey(e => e.NoteId).HasName("PK__App_Note__EACE355F5DE0D608");

            entity.ToTable("App_Note");

            entity.Property(e => e.BgColor).HasMaxLength(50);
            entity.Property(e => e.Body).HasMaxLength(3000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())", "DF__App_Note__Create__59BB32B5");
            entity.Property(e => e.Title).HasMaxLength(500);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(NULL)", "DF__App_Note__Update__5AAF56EE");

            entity.HasOne(d => d.Client).WithMany(p => p.AppNotes)
                .HasForeignKey(d => d.ClientId)
                .HasConstraintName("FK_App_Note_App_Client");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AppNoteCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK__App_Note__Create__5BA37B27");

            entity.HasOne(d => d.GeneralTask).WithMany(p => p.AppNotes)
                .HasForeignKey(d => d.GeneralTaskId)
                .HasConstraintName("FK_App_Note_T_GeneralTask");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.AppNoteUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK__App_Note__Update__5C979F60");

            entity.HasOne(d => d.User).WithMany(p => p.AppNoteUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_App_Note_App_User");
        });

        modelBuilder.Entity<AppNoteCheckbox>(entity =>
        {
            entity.HasKey(e => e.NoteCheckboxId).HasName("PK__App_Note__8E36151E8E64C370");

            entity.ToTable("App_NoteCheckbox");

            entity.Property(e => e.Body).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())", "DF__App_NoteT__Creat__67152DD3");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(NULL)", "DF__App_NoteT__Updat__6809520C");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AppNoteCheckboxCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__App_NoteT__Creat__69F19A7E");

            entity.HasOne(d => d.Note).WithMany(p => p.AppNoteCheckboxes)
                .HasForeignKey(d => d.NoteId)
                .HasConstraintName("FK__App_NoteT__NoteI__68FD7645");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.AppNoteCheckboxUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK__App_NoteT__Updat__6AE5BEB7");
        });

        modelBuilder.Entity<AppOffice>(entity =>
        {
            entity.HasKey(e => e.OfficeId).HasName("PK_App_GeneralOffice");

            entity.ToTable("App_Office");

            entity.Property(e => e.Address).HasMaxLength(256);
            entity.Property(e => e.Comment).HasMaxLength(2000);
            entity.Property(e => e.CpaLicence).HasMaxLength(50);
            entity.Property(e => e.MisparMeyatzeg).HasMaxLength(200);
            entity.Property(e => e.Name).HasMaxLength(256);
        });

        modelBuilder.Entity<AppOfficeContact>(entity =>
        {
            entity.HasKey(e => e.OfficeContactId);

            entity.ToTable("App_OfficeContact");

            entity.Property(e => e.Address).HasMaxLength(100);
            entity.Property(e => e.EmailAddress).HasMaxLength(50);
            entity.Property(e => e.IdentityNum).HasMaxLength(10);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.PhoneNumber).HasMaxLength(10);
            entity.Property(e => e.RoleDesc).HasMaxLength(200);
            entity.Property(e => e.VerCol)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.InsertedByUser).WithMany(p => p.AppOfficeContactInsertedByUsers)
                .HasForeignKey(d => d.InsertedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_OfficeContact_App_User");

            entity.HasOne(d => d.Office).WithMany(p => p.AppOfficeContacts)
                .HasForeignKey(d => d.OfficeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_OfficeContact_App_Office");

            entity.HasOne(d => d.UpdateByUser).WithMany(p => p.AppOfficeContactUpdateByUsers)
                .HasForeignKey(d => d.UpdateByUserId)
                .HasConstraintName("FK_App_OfficeContact_App_User1");
        });

        modelBuilder.Entity<AppOfficeFile>(entity =>
        {
            entity.HasKey(e => e.OfficeFileId);

            entity.ToTable("App_OfficeFile");

            entity.Property(e => e.FileName).HasMaxLength(200);
            entity.Property(e => e.FileType).HasMaxLength(200);
            entity.Property(e => e.VerCol)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.InsertedByUser).WithMany(p => p.AppOfficeFileInsertedByUsers)
                .HasForeignKey(d => d.InsertedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppOfficeFile_App_User");

            entity.HasOne(d => d.Office).WithMany(p => p.AppOfficeFiles)
                .HasForeignKey(d => d.OfficeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_OfficeFile_App_Office");

            entity.HasOne(d => d.UpdateByUser).WithMany(p => p.AppOfficeFileUpdateByUsers)
                .HasForeignKey(d => d.UpdateByUserId)
                .HasConstraintName("FK_AppOfficeFile_App_User1");
        });

        modelBuilder.Entity<AppOfficePassword>(entity =>
        {
            entity.HasKey(e => e.OfficeSoftwarePasswordId);

            entity.ToTable("App_OfficePassword");

            entity.Property(e => e.OfficeSoftwarePasswordId).ValueGeneratedNever();
            entity.Property(e => e.Comment).HasMaxLength(2000);
            entity.Property(e => e.Link).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Password).HasMaxLength(100);
            entity.Property(e => e.UserName).HasMaxLength(100);

            entity.HasOne(d => d.Office).WithMany(p => p.AppOfficePasswords)
                .HasForeignKey(d => d.OfficeId)
                .HasConstraintName("FK_App_OfficePassword_App_Office");

            entity.HasOne(d => d.OfficeUser).WithMany(p => p.AppOfficePasswords)
                .HasForeignKey(d => d.OfficeUserId)
                .HasConstraintName("FK_App_OfficePassword_App_User");
        });

        modelBuilder.Entity<AppTask>(entity =>
        {
            entity.HasKey(e => e.TaskId);

            entity.ToTable("App_Task");

            entity.Property(e => e.Body).HasMaxLength(1000);
            entity.Property(e => e.Subject).HasMaxLength(200);

            entity.HasOne(d => d.Client).WithMany(p => p.AppTasks)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_Task_App_Client");

            entity.HasOne(d => d.OpenByUser).WithMany(p => p.AppTasks)
                .HasForeignKey(d => d.OpenByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_Task_App_User");

            entity.HasOne(d => d.ParentTask).WithMany(p => p.InverseParentTask)
                .HasForeignKey(d => d.ParentTaskId)
                .HasConstraintName("FK_App_Task_App_Task");

            entity.HasOne(d => d.TaskStatus).WithMany(p => p.AppTasks)
                .HasForeignKey(d => d.TaskStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_Task_T_TaskStatus");
        });

        modelBuilder.Entity<AppTaskDiscussion>(entity =>
        {
            entity.HasKey(e => e.TaskDiscussionId).HasName("PK_AppTaskDiscussion");

            entity.ToTable("App_TaskDiscussion");

            entity.Property(e => e.Body).HasMaxLength(1000);

            entity.HasOne(d => d.Task).WithMany(p => p.AppTaskDiscussions)
                .HasForeignKey(d => d.TaskId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_TaskDiscussion_App_Task");

            entity.HasOne(d => d.User).WithMany(p => p.AppTaskDiscussions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_TaskDiscussion_App_User");
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.ToTable("App_User");

            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Comment).HasMaxLength(1000);
            entity.Property(e => e.EmailAddress).HasMaxLength(360);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.IdentityNum).HasMaxLength(9);
            entity.Property(e => e.IsSms).HasColumnName("IsSMS");
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.Password).HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(10);
        });

        modelBuilder.Entity<AppUserAttendance>(entity =>
        {
            entity.HasKey(e => e.UserAttendanceId);

            entity.Property(e => e.Comment).HasMaxLength(1000);

            entity.HasOne(d => d.Client).WithMany(p => p.AppUserAttendances)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppUserAttendances_App_Client");

            entity.HasOne(d => d.GeneralTask).WithMany(p => p.AppUserAttendances)
                .HasForeignKey(d => d.GeneralTaskId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppUserAttendances_T_GeneralTask");

            entity.HasOne(d => d.InsertedByUser).WithMany(p => p.AppUserAttendanceInsertedByUsers)
                .HasForeignKey(d => d.InsertedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppUserAttendances_App_User1");

            entity.HasOne(d => d.UpdateByUser).WithMany(p => p.AppUserAttendanceUpdateByUsers)
                .HasForeignKey(d => d.UpdateByUserId)
                .HasConstraintName("FK_AppUserAttendances_App_User2");

            entity.HasOne(d => d.User).WithMany(p => p.AppUserAttendanceUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppUserAttendances_App_User");
        });

        modelBuilder.Entity<ConfGloblaParamter>(entity =>
        {
            entity.HasKey(e => e.GlobalParameterId).HasName("PK_CONF.GloblaParamter");

            entity.ToTable("CONF_GloblaParamter");

            entity.Property(e => e.GlobalParameterId).ValueGeneratedNever();
            entity.Property(e => e.GlobalParameter).HasMaxLength(50);
            entity.Property(e => e.GlobalParameterDescr).HasMaxLength(500);
            entity.Property(e => e.GlobalParameterValue).HasMaxLength(500);
        });

        modelBuilder.Entity<Log>(entity =>
        {
            entity.HasKey(e => e.Id).HasFillFactor(90);

            entity.ToTable("Log");

            entity.Property(e => e.ClientIp)
                .HasMaxLength(100)
                .HasColumnName("ClientIP");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.LogLevel).HasMaxLength(128);
            entity.Property(e => e.UserName).HasMaxLength(200);
        });

        modelBuilder.Entity<TBituachLeumiStatus>(entity =>
        {
            entity.HasKey(e => e.BituachLeumiStatusId);

            entity.ToTable("T_BituachLeumiStatus");

            entity.Property(e => e.BituachLeumiStatusId).ValueGeneratedNever();
            entity.Property(e => e.BituachLeumiStatusDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<TClientStatus>(entity =>
        {
            entity.HasKey(e => e.ClientStatusId);

            entity.ToTable("T_ClientStatus");

            entity.Property(e => e.ClientStatusId).ValueGeneratedNever();
            entity.Property(e => e.ClientStatusDesc).HasMaxLength(100);
            entity.Property(e => e.Color).HasMaxLength(50);
        });

        modelBuilder.Entity<TClientType>(entity =>
        {
            entity.HasKey(e => e.ClientTypeId);

            entity.ToTable("T_ClientType");

            entity.Property(e => e.ClientTypeId).ValueGeneratedNever();
            entity.Property(e => e.ClientTypeDesc).HasMaxLength(100);
            entity.Property(e => e.Color).HasMaxLength(50);
        });

        modelBuilder.Entity<TCommentType>(entity =>
        {
            entity.HasKey(e => e.CommentTypeId);

            entity.ToTable("T_CommentType");

            entity.Property(e => e.CommentTypeId).ValueGeneratedNever();
            entity.Property(e => e.CommentTypeDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<TDivuachType>(entity =>
        {
            entity.HasKey(e => e.DivuachTypeId);

            entity.ToTable("T_DivuachType");

            entity.Property(e => e.DivuachTypeId).ValueGeneratedNever();
            entity.Property(e => e.DivuachTypeDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<TFeedbackType>(entity =>
        {
            entity.HasKey(e => e.FeedbackTypeId);

            entity.ToTable("T_FeedbackType");

            entity.Property(e => e.FeedbackTypeId).ValueGeneratedNever();
            entity.Property(e => e.FeedbackTypeDesc).HasMaxLength(500);
        });

        modelBuilder.Entity<TFileTable>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_FileTable");

            entity.Property(e => e.FileTableDesc).HasMaxLength(256);
        });

        modelBuilder.Entity<TGeneralTask>(entity =>
        {
            entity.HasKey(e => e.GeneralTaskId).HasName("PK_T_GenealTask");

            entity.ToTable("T_GeneralTask");

            entity.Property(e => e.GeneralTaskId).ValueGeneratedNever();
            entity.Property(e => e.GeneralTaskDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<THatamotBankStatus>(entity =>
        {
            entity.HasKey(e => e.HatamotBankStatusId);

            entity.ToTable("T_HatamotBankStatus");

            entity.Property(e => e.HatamotBankStatusId).ValueGeneratedNever();
            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.HatamotBankStatusDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<THatamotCartisimStatus>(entity =>
        {
            entity.HasKey(e => e.HatamotCartisimStatusId).HasName("PK_T_HatamotCartisim");

            entity.ToTable("T_HatamotCartisimStatus");

            entity.Property(e => e.HatamotCartisimStatusId).ValueGeneratedNever();
            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.HatamotCartisimStatusDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<TKsafimStatus>(entity =>
        {
            entity.HasKey(e => e.KsafimStatusId).HasName("PK_T_Ksafim");

            entity.ToTable("T_KsafimStatus");

            entity.Property(e => e.KsafimStatusId).ValueGeneratedNever();
            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.KsafimStatusDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<TMaamReportType>(entity =>
        {
            entity.HasKey(e => e.MaamReportTypeId);

            entity.ToTable("T_MaamReportType");

            entity.Property(e => e.MaamReportTypeId).ValueGeneratedNever();
            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.MaamReportTypeDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<TMaamStatus>(entity =>
        {
            entity.HasKey(e => e.MaamStatusId);

            entity.ToTable("T_MaamStatus");

            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.MaamStatusDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<TMikdamotStatus>(entity =>
        {
            entity.HasKey(e => e.MikdamotStatusId);

            entity.ToTable("T_MikdamotStatus");

            entity.Property(e => e.MikdamotStatusId).ValueGeneratedNever();
            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.MikdamotStatusDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<TMonthlyReportCommentType>(entity =>
        {
            entity.HasKey(e => e.MonthlyReportCommentTypeId);

            entity.ToTable("T_MonthlyReportCommentType");

            entity.Property(e => e.MonthlyReportCommentTypeId).ValueGeneratedNever();
            entity.Property(e => e.MonthlyReportCommentTypeDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<TNikuimStatus>(entity =>
        {
            entity.HasKey(e => e.NikuimStatusId);

            entity.ToTable("T_NikuimStatus");

            entity.Property(e => e.NikuimStatusId).ValueGeneratedNever();
            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.NikuimStatusDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<TNoteType>(entity =>
        {
            entity.HasKey(e => e.NoteTypeId);

            entity.ToTable("T_NoteType");

            entity.Property(e => e.NoteTypeId).ValueGeneratedNever();
            entity.Property(e => e.NoteTypeDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<TPensiaStatus>(entity =>
        {
            entity.HasKey(e => e.PensiaStatusId);

            entity.ToTable("T_PensiaStatus");

            entity.Property(e => e.PensiaStatusId).ValueGeneratedNever();
            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.PensiaStatusDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<TSacharStatus>(entity =>
        {
            entity.HasKey(e => e.SacharStatusId);

            entity.ToTable("T_SacharStatus");

            entity.Property(e => e.SacharStatusId).ValueGeneratedNever();
            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.SacharStatusDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<TScharTirchaType>(entity =>
        {
            entity.HasKey(e => e.ScharTirchaTypeId);

            entity.ToTable("T_ScharTirchaType");

            entity.Property(e => e.ScharTirchaTypeId).ValueGeneratedNever();
            entity.Property(e => e.ScharTirchaTypeDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<TScreenType>(entity =>
        {
            entity.HasKey(e => e.ScreenTypeId);

            entity.ToTable("T_ScreenType");

            entity.Property(e => e.ScreenTypeId).ValueGeneratedNever();
            entity.Property(e => e.ScreenTypeDesc).HasMaxLength(500);
        });

        modelBuilder.Entity<TSugTipulType>(entity =>
        {
            entity.HasKey(e => e.SugTipulTypeId).HasName("PK_T_SugTipul");

            entity.ToTable("T_SugTipulType");

            entity.Property(e => e.SugTipulTypeId).ValueGeneratedNever();
            entity.Property(e => e.SugTipulTypeDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<TTaskStatus>(entity =>
        {
            entity.HasKey(e => e.TaskStatusId);

            entity.ToTable("T_TaskStatus");

            entity.Property(e => e.TaskStatusId).ValueGeneratedNever();
            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.TaskStatusDesc).HasMaxLength(20);
        });

        modelBuilder.Entity<TTofes100Status>(entity =>
        {
            entity.HasKey(e => e.Tofes100StatusId);

            entity.ToTable("T_Tofes100Status");

            entity.Property(e => e.Tofes100StatusId).ValueGeneratedNever();
            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.Tofes100StatusDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<TUserRole>(entity =>
        {
            entity.HasKey(e => e.UserRoleId);

            entity.ToTable("T_UserRole");

            entity.Property(e => e.UserRoleId).ValueGeneratedNever();
            entity.Property(e => e.UserRoleDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<TUserSupervisorType>(entity =>
        {
            entity.HasKey(e => e.UserSupervisorTypeId).HasName("PK_T_ClientSupervisorId");

            entity.ToTable("T_UserSupervisorType");

            entity.Property(e => e.UserSupervisorTypeId).ValueGeneratedNever();
            entity.Property(e => e.UserSupervisorTypeDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<TempStarterTable>(entity =>
        {
            entity.HasKey(e => e.NamePk);

            entity.ToTable("TEMP_StarterTable");

            entity.Property(e => e.NamePk).HasColumnName("NamePK");
            entity.Property(e => e.InsertedDateTime).HasDefaultValueSql("(getdate())", "DF_TEMP_StarterTable_InsertedDateTime");
            entity.Property(e => e.VerCol)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.InsertedByUser).WithMany(p => p.TempStarterTableInsertedByUsers)
                .HasForeignKey(d => d.InsertedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TEMP_StarterTable_App_User");

            entity.HasOne(d => d.UpdateByUser).WithMany(p => p.TempStarterTableUpdateByUsers)
                .HasForeignKey(d => d.UpdateByUserId)
                .HasConstraintName("FK_TEMP_StarterTable_App_User1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
