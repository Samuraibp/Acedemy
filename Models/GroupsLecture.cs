using System;
using System.Collections.Generic;

namespace Academy;

public partial class GroupsLecture
{
    public int Id { get; set; }

    public int GroepId { get; set; }

    public int LectureId { get; set; }

    public virtual Group Groep { get; set; } = null!;

    public virtual Lecture Lecture { get; set; } = null!;
}
