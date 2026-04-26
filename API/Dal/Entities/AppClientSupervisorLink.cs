namespace API.Dal.Entities;

public partial class AppClientSupervisorLink
{
    public int ClientSupervisorLinkId { get; set; }

    public int ClientId { get; set; }

    public int EmployeeSupervisorId { get; set; }

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreateBy { get; set; }

    public DateTime? UpdateAt { get; set; }

    public int? UpdateBy { get; set; }

    public virtual AppUser CreateByNavigation { get; set; } = null!;

    public virtual AppUser EmployeeSupervisor { get; set; } = null!;

    public virtual AppUser? UpdateByNavigation { get; set; }
}
