using System;
using System.Collections.Generic;

namespace Academy;

public partial class Group
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int Year { get; set; }

    public int DepartmentId { get; set; }

    public virtual Department Department { get; set; } = null!;

    public virtual ICollection<GroupsCurator> GroupsCurators { get; set; } = new List<GroupsCurator>();

    public virtual ICollection<GroupsLecture> GroupsLectures { get; set; } = new List<GroupsLecture>();
}
