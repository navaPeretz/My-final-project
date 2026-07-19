using System;
using System.Collections.Generic;

namespace DTO.Classes;

public class UserDTO
{
    public int Id { get; set; }

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string FirstHelp { get; set; } = null!;

}
