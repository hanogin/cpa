namespace API.Dal.MnagmentEntities;

public partial class Client
{
    public Guid ClientId { get; set; }

    public string Name { get; set; } = null!;

    public string Dbname { get; set; } = null!;

    public virtual ICollection<ClientS3credential> ClientS3credentials { get; set; } = new List<ClientS3credential>();

    public virtual ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
}
