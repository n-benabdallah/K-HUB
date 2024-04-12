namespace Hkn.Application.Modules.Siren.Models;
public class Dirigeant//<T>
{
    public string? TypeDirigeant { get; set; }
    public string? Qualite { get; set; }

    //Personne Morale
    public string? Siren { get; set; }
    public string? Denomination { get; set; }

    //Personne Physique
    public string? Nom { get; set; }
    public string? Prenoms { get; set; }
    public string? AnneeNaissance { get; set; }
    public string? DateNaissance { get; set; }
    public string? Nationalite { get; set; }

    //public T? Personne { get; set; }
}
