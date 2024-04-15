namespace Hkn.Application.Common.Validators;

public static class EntreprisesValidators
{
    /// <summary>
    /// Vérification du numéro d'Orias
    /// </summary>
    /// <param name="orias"></param>
    /// <returns></returns>
    public static bool OriasEstValide(this string orias)
    {
        if (!string.IsNullOrWhiteSpace(orias))
        {
            orias = orias.Replace(" ", string.Empty);

            if (orias.Length != 8)
                return false;

            return true;
        }

        return false;
    }

    /// <summary>
    /// Vérification du numéro de SIREN avec la formule de Luhn
    /// </summary>
    /// <param name="siren"></param>
    /// <returns></returns>
    public static bool SirenEstValide(this string siren)
    {
        if (!string.IsNullOrWhiteSpace(siren))
        {
            siren = siren.Replace(" ", string.Empty);

            if (siren.Length != 9)
                return false;

            return siren.FormuleLuhnValide();
        }

        return false;
    }

    /// <summary>
    /// Vérification du numéro de SIRET avec la formule de Luhn
    /// Attention : Les SIRET de La Poste ont un algorithme spécifique
    /// </summary>
    /// <param name="siret"></param>
    /// <returns></returns>
    public static bool SiretEstValide(this string siret)
    {
        if (!string.IsNullOrWhiteSpace(siret))
        {
            siret = siret.Replace(" ", string.Empty);

            if (siret.Length != 14)
                return false;

            if (siret.EstSiretLaPoste())
                return siret.SiretLaPosteEstValide();

            return siret.FormuleLuhnValide();
        }

        return false;
    }

    /// <summary>
    /// Vérification si le numéro de SIRET est un numéro de SIRET de La Poste
    /// </summary>
    /// <param name="siret"></param>
    /// <returns></returns>
    private static bool EstSiretLaPoste(this string siret)
    {
        if (!string.IsNullOrWhiteSpace(siret))
        {
            siret = siret.Replace(" ", string.Empty);

            if (siret.Length != 14)
                return false;

            return siret.Substring(0, 9) == "356000000";
        }

        return false;
    }

    /// <summary>
    /// Vérification du numéro de SIRET spécifiques à La Poste
    /// La somme simple des chiffres du SIRET doit être un multiple de 5
    /// </summary>
    /// <param name="siret"></param>
    /// <returns></returns>
    private static bool SiretLaPosteEstValide(this string siret)
    {
        if (!string.IsNullOrWhiteSpace(siret))
        {
            siret = siret.Replace(" ", string.Empty);

            if (siret.Length != 14)
                return false;

            int somme = 0;

            for (int cpt = 0; cpt < siret.Length; cpt++)
            {
                somme += siret[cpt];
            }

            return somme % 5 == 0;
        }

        return false;
    }

    /// <summary>
    /// Vérification du code d'activité (code NAF)
    /// </summary>
    /// <param name="codeNaf"></param>
    /// <returns></returns>
    public static bool CodeNafEstValide(this string codeNaf)
    {
        if (string.IsNullOrWhiteSpace(codeNaf))
            return false;

        codeNaf = codeNaf.Replace(" ", string.Empty);

        if (codeNaf.Length != 5)
            return false;
        return TryParseCodeActivite(codeNaf, out _, out _);
    }

    /// <summary>
    /// Vérification du code convention (code IDCC)
    /// </summary>
    /// <param name="codeIdcc"></param>
    /// <returns></returns>
    public static bool CodeIdccEstValide(this string codeIdcc)
    {
        if (string.IsNullOrWhiteSpace(codeIdcc))
            return false;

        codeIdcc = codeIdcc.Replace(" ", string.Empty);

        if (codeIdcc.Length != 5)
            return false;

        return int.TryParse(codeIdcc, out int codeCheck);
    }

    /// <summary>
    /// Parse un SIRET en SIREN et NIC
    /// </summary>
    /// <param name="siret"></param>
    /// <param name="siren"></param>
    /// <param name="nic"></param>
    /// <returns></returns>
    public static bool TryParseSiret(string siret, out string? siren, out string? nic)
    {
        if (string.IsNullOrWhiteSpace(siret) || siret.Length != 14)
        {
            siren = null;
            nic = null;

            return false;
        }

        siren = siret.Substring(0, 9);
        nic = siret.Substring(9);

        if (!siret.SiretEstValide() || !siren.SirenEstValide())
            return false;
        return true;
    }

    /// <summary>
    /// Parse un code activité en classe et sous-classe
    /// </summary>
    /// <param name="codeActivite"></param>
    /// <param name="classe"></param>
    /// <param name="sousClasse"></param>
    /// <returns></returns>
    public static bool TryParseCodeActivite(string codeActivite, out string? classe, out string? sousClasse)
    {
        if (string.IsNullOrWhiteSpace(codeActivite) || codeActivite.Length != 5)
        {
            classe = null;
            sousClasse = null;

            return false;
        }

        classe = codeActivite.Substring(0, 4);
        sousClasse = codeActivite.Substring(4);

        return int.TryParse(classe, out int classeCheck) && char.TryParse(sousClasse, out char sousClasseCheck);
    }
}