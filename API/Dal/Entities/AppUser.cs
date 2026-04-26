using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppUser
{
    public int UserId { get; set; }

    public int UserRoleId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string EmailAddress { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public DateOnly? BirthDate { get; set; }

    public string? IdentityNum { get; set; }

    public string? Comment { get; set; }

    public bool IsSms { get; set; }

    public bool IsActive { get; set; }

    public DateTime PasswordModifyDateTime { get; set; }

    public DateTime InsertedDateTime { get; set; }

    public DateTime? UpdateDateTime { get; set; }

    public int InsertedByUserId { get; set; }

    public int? UpdateByUserId { get; set; }

    public DateTime? DeletedDateTime { get; set; }

    public virtual ICollection<AppClientComment> AppClientCommentCreatedByNavigations { get; set; } = new List<AppClientComment>();

    public virtual ICollection<AppClientComment> AppClientCommentUpdateByNavigations { get; set; } = new List<AppClientComment>();

    public virtual ICollection<AppClientMonthlyMaamReport> AppClientMonthlyMaamReports { get; set; } = new List<AppClientMonthlyMaamReport>();

    public virtual ICollection<AppClientMonthlyReportHistory> AppClientMonthlyReportHistories { get; set; } = new List<AppClientMonthlyReportHistory>();

    public virtual ICollection<AppClientMonthlyReport> AppClientMonthlyReports { get; set; } = new List<AppClientMonthlyReport>();

    public virtual ICollection<AppClientMontlyReportCommentForClient> AppClientMontlyReportCommentForClients { get; set; } = new List<AppClientMontlyReportCommentForClient>();

    public virtual ICollection<AppClientMontlyReportComment> AppClientMontlyReportCommentInsertedByUsers { get; set; } = new List<AppClientMontlyReportComment>();

    public virtual ICollection<AppClientMontlyReportComment> AppClientMontlyReportCommentUpdateByUsers { get; set; } = new List<AppClientMontlyReportComment>();

    public virtual ICollection<AppClientSoftwarePassword> AppClientSoftwarePasswordInsertedByUsers { get; set; } = new List<AppClientSoftwarePassword>();

    public virtual ICollection<AppClientSoftwarePassword> AppClientSoftwarePasswordUpdateByUsers { get; set; } = new List<AppClientSoftwarePassword>();

    public virtual ICollection<AppClientSupervisor> AppClientSupervisorCreateByNavigations { get; set; } = new List<AppClientSupervisor>();

    public virtual ICollection<AppClientSupervisor> AppClientSupervisorUpdateByNavigations { get; set; } = new List<AppClientSupervisor>();

    public virtual ICollection<AppClientSupervisor> AppClientSupervisorUserSupervisors { get; set; } = new List<AppClientSupervisor>();

    public virtual ICollection<AppClientSupport> AppClientSupportInsertedByUsers { get; set; } = new List<AppClientSupport>();

    public virtual ICollection<AppClientSupport> AppClientSupportUpdateByUsers { get; set; } = new List<AppClientSupport>();

    public virtual ICollection<AppFeedback> AppFeedbacks { get; set; } = new List<AppFeedback>();

    public virtual ICollection<AppFile> AppFileInsertedByUsers { get; set; } = new List<AppFile>();

    public virtual ICollection<AppFile> AppFileUpdateByUsers { get; set; } = new List<AppFile>();

    public virtual ICollection<AppNoteCheckbox> AppNoteCheckboxCreatedByNavigations { get; set; } = new List<AppNoteCheckbox>();

    public virtual ICollection<AppNoteCheckbox> AppNoteCheckboxUpdatedByNavigations { get; set; } = new List<AppNoteCheckbox>();

    public virtual ICollection<AppNote> AppNoteCreatedByNavigations { get; set; } = new List<AppNote>();

    public virtual ICollection<AppNote> AppNoteUpdatedByNavigations { get; set; } = new List<AppNote>();

    public virtual ICollection<AppNote> AppNoteUsers { get; set; } = new List<AppNote>();

    public virtual ICollection<AppOfficeContact> AppOfficeContactInsertedByUsers { get; set; } = new List<AppOfficeContact>();

    public virtual ICollection<AppOfficeContact> AppOfficeContactUpdateByUsers { get; set; } = new List<AppOfficeContact>();

    public virtual ICollection<AppOfficeFile> AppOfficeFileInsertedByUsers { get; set; } = new List<AppOfficeFile>();

    public virtual ICollection<AppOfficeFile> AppOfficeFileUpdateByUsers { get; set; } = new List<AppOfficeFile>();

    public virtual ICollection<AppOfficePassword> AppOfficePasswords { get; set; } = new List<AppOfficePassword>();

    public virtual ICollection<AppTaskDiscussion> AppTaskDiscussions { get; set; } = new List<AppTaskDiscussion>();

    public virtual ICollection<AppTask> AppTasks { get; set; } = new List<AppTask>();

    public virtual ICollection<AppUserAttendance> AppUserAttendanceInsertedByUsers { get; set; } = new List<AppUserAttendance>();

    public virtual ICollection<AppUserAttendance> AppUserAttendanceUpdateByUsers { get; set; } = new List<AppUserAttendance>();

    public virtual ICollection<AppUserAttendance> AppUserAttendanceUsers { get; set; } = new List<AppUserAttendance>();

    public virtual ICollection<TempStarterTable> TempStarterTableInsertedByUsers { get; set; } = new List<TempStarterTable>();

    public virtual ICollection<TempStarterTable> TempStarterTableUpdateByUsers { get; set; } = new List<TempStarterTable>();
}
