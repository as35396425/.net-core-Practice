using System;
using System.Collections.Generic;

namespace WebApplication2.Models;
public class Students
{

    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public DateTime Dob { get; set; }
    public string Email { get; set; } = null!;


}
