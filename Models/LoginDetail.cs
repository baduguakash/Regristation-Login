using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sessions_login.Models;

public partial class LoginDetail
{
    public int Id { get; set; }
    [Required]
    public string? Name { get; set; }
    [Required]
    public string? Gender { get; set; }
    [Required]
    public int? Age { get; set; }
    [Required]
    public string? Email { get; set; }
    [Required]
    [DataType(DataType.Password)]
    public string? Password { get; set; }
}
