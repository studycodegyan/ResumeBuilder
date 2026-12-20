using System.ComponentModel.DataAnnotations;

namespace ResumeBuilder.Models;

public class ResumeViewModel
{
    [Required, StringLength(80)]
    public string FullName { get; set; } = "";

    [Required, StringLength(100)]
    public string JobTitle { get; set; } = "";

    [Required, EmailAddress, StringLength(120)]
    public string Email { get; set; } = "";

    [Phone, StringLength(30)]
    public string Phone { get; set; } = "";

    [StringLength(100)]
    public string Location { get; set; } = "";

    [Url, StringLength(200)]
    public string? Website { get; set; }

    [Url, StringLength(200)]
    public string? LinkedIn { get; set; }

    [Required, StringLength(1200)]
    public string Summary { get; set; } = "";

    [Required, StringLength(300)]
    public string Skills { get; set; } = "";

    [StringLength(1600)]
    public string Experience { get; set; } = "";

    [StringLength(1200)]
    public string Education { get; set; } = "";

    [Required]
    public string Template { get; set; } = "modern";
}
