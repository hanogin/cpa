using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppMasterClient
{
    public int MasterClientId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Addresss { get; set; }

    public string? OfficeName { get; set; }

    public string? Comment { get; set; }

    public string? S3bucketName { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public int? UpdateBy { get; set; }

    public int CreatedBy { get; set; }
}
