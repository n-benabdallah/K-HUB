namespace Hkn.Infrasctructure.Systempay.Models;

public class Customer
{
    public string? Reference { get; set; } // Identifiant de l’acheteur chez le marchand.
    public string? Email { get; set; } // Adresse e-mail de l'acheteur.
    public BillingDetails? BillingDetails { get; set; }
    public string? IpAddress { get; set; } // Adresse IP de l'acheteur.
}
