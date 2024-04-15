namespace Hkn.Application.Common.Validators;

public static class FormulesValidators
{
    /// <summary>
    /// Vérification d'une chaine de chiffres avec la formule de Luhn
    /// Formule de Luhn : https://fr.wikipedia.org/wiki/Formule_de_Luhn
    /// </summary>
    /// <param name="chaine"></param>
    public static bool FormuleLuhnValide(this string chaine)
    {
        if (!string.IsNullOrWhiteSpace(chaine) && long.TryParse(chaine, out _))
        {
            chaine = chaine.Replace(" ", string.Empty);

            int total = 0;
            bool pair = false;
            for (int cpt = chaine.Length - 1; cpt >= 0; cpt--)
            {
                int chiffre = (int)char.GetNumericValue(chaine[cpt]);
                if (pair)
                {
                    chiffre *= 2;
                    if (chiffre > 9)
                        chiffre -= 9;
                }

                total += chiffre;
                pair = !pair;
            }

            return total % 10 == 0;
        }

        return false;
    }
}