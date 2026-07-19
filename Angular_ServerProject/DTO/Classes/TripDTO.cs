using System;
using System.Collections.Generic;

namespace DTO.Classes;

public class TripDTO
{
    public int Id { get; set; }

    public string Destination { get; set; } = null!;

    public int IdType { get; set; }

    public string? NameType { get; set; }

    public DateTime Date { get; set; }

    public TimeSpan HourExite { get; set; }

    public double LongOfTrip { get; set; }

    public int NumEmptyPlace { get; set; }

    public double Price { get; set; }

    public string? Picture { get; set; }

    public bool? IsNeedFirstHelp { get; set; }

    


}
