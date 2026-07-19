using System;
using System.Collections.Generic;
using Dal;

namespace DTO.Classes;

public class InventionDTO
{
    public int Id { get; set; }

    public int IdUser { get; set; }

    public string? FullName { get; set; }

    public DateTime DateInvent { get; set; }

    public TimeSpan HourInvent { get; set; }

    public DateTime? DateTrip { get; set; }
    public string? DestinationTrip { get; set; }

    public int IdTrip { get; set; }

    public int NumPlace { get; set; }

}
