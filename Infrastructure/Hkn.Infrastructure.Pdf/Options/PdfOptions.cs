using System.ComponentModel.DataAnnotations;

namespace Hkn.Infrastructure.Pdf.Options;

public class PdfOptions
{
    public const string ConfigurationName = "Pdf";

    [Required]
    public required Certificate Certificate { get; set; }

    [Required]
    public required Signature Signature { get; set; }
}

public class Signature
{
    [Required]
    public required string ContactInfo { get; set; }
}

public class Certificate
{
    [Required]
    public required string Path { get; set; }

    [Required]
    public required string Password { get; set; }
}