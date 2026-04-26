using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TCommentType
{
    public int CommentTypeId { get; set; }

    public string CommentTypeDesc { get; set; } = null!;

    public virtual ICollection<AppClientComment> AppClientComments { get; set; } = new List<AppClientComment>();
}
