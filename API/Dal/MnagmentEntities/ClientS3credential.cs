namespace API.Dal.MnagmentEntities;

public partial class ClientS3credential
{
    public int ClientS3credentialsId { get; set; }

    public Guid? ClientId { get; set; }

    public string AmazonS3bucketName { get; set; } = null!;

    public string AmazonS3accessKey { get; set; } = null!;

    public string AmazonS3secretAccessKey { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Client? Client { get; set; }
}
