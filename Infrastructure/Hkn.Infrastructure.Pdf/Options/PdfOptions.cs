using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Pdf.Options;

public class PdfOptions
{
    public const string ConfigurationName = "Pdf";

    [Required]
    public required Certificate Certificate { get; set; }

    [Required]
    public required string Key { get; set; }

    [Required]
    public required string Secret { get; set; }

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