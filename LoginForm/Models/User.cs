using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LoginForm.Models;

public partial class User
{
    [Required]
    public string? Name { get; set; }
    [Required]
    public int? Age { get; set; }
    [Required]
    public string? Email { get; set; }
    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; }
    public int Id { get; set; }
}
