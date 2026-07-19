using System;
using System.Collections.Generic;

namespace Dal;

public partial class Trip
{
    public int Id { get; set; }

    public string Destination { get; set; } = null!;

    public int IdType { get; set; }

    public DateTime Date { get; set; }

    public TimeSpan HourExite { get; set; }

    public double LongOfTrip { get; set; }

    public int NumEmptyPlace { get; set; }

    public double Price { get; set; }

    public string? Picture { get; set; }

    public virtual TypeTrip IdTypeNavigation { get; set; } = null!;

    public virtual ICollection<Invention> Inventions { get; set; } = new List<Invention>();
}
