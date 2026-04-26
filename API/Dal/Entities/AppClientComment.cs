using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppClientComment
{
    public long ClientCommentId { get; set; }

    public Guid ExposedClientCommentId { get; set; }

    public long? ParentId { get; set; }

    public int ClientId { get; set; }

    public int CommentTypeId { get; set; }

    public string Comment { get; set; } = null!;

    public bool IsPinToTop { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public int CreatedBy { get; set; }

    public int? UpdateBy { get; set; }

    public virtual AppClient Client { get; set; } = null!;

    public virtual TCommentType CommentType { get; set; } = null!;

    public virtual AppUser CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<AppClientComment> InverseParent { get; set; } = new List<AppClientComment>();

    public virtual AppClientComment? Parent { get; set; }

    public virtual AppUser? UpdateByNavigation { get; set; }
}
