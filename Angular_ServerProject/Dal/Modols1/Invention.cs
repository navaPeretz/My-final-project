using System;
using System.Collections.Generic;

namespace Dal;

public partial class Invention
{
    public int Id { get; set; }

    public int IdUser { get; set; }

    public DateTime DateInvent { get; set; }

    public TimeSpan HourInvent { get; set; }

    public int IdTrip { get; set; }

    public int NumPlace { get; set; }

    public virtual User IdUserNavigation { get; set; } = null!;

    public virtual Trip IdTripNavigation { get; set; } = null!;



}
