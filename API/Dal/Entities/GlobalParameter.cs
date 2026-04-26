namespace API.Dal.Entities;

public partial class GlobalParameter
{
    public int ParameterId { get; set; }

    public string ParameterName { get; set; } = null!;

    public string ParameterValue { get; set; } = null!;

    public string ParameterDescription { get; set; } = null!;

    public DateTime? LastUpdateDate { get; set; }

    public DateTime? CreatedAt { get; set; }
}
