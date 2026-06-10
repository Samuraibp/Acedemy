using System;
using System.Collections.Generic;

namespace Academy;

public partial class GroupsCurator
{
    public int Id { get; set; }

    public int CuratorId { get; set; }

    public int GroepId { get; set; }

    public virtual Curator Curator { get; set; } = null!;

    public virtual Group Groep { get; set; } = null!;
}
