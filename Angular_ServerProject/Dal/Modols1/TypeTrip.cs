using System;
using System.Collections.Generic;

namespace Dal;

public partial class TypeTrip
{
    public int Id { get; set; }

    public string NameType { get; set; } = null!;

    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
