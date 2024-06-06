using System.Text;
using System.Text.RegularExpressions;

namespace Hkn.Application.Common.Validators;

public static class BanquesValidators
{
    /// <summary>
    /// Vérification de la validité d'un IBAN
    /// </summary>
    /// <param name="iban"></param>
    /// <returns></returns>
    public static bool IbanEstValide(this string iban)
    {
        if (!string.IsNullOrWhiteSpace(iban))
        {
            iban = iban.ToUpper(); //IN ORDER TO COPE WITH THE REGEX BELOW
            if (string.IsNullOrEmpty(iban))
                return false;
            else if (System.Text.RegularExpressions.Regex.IsMatch(iban, "^[A-Z0-9]"))
            {
                iban = iban.Replace(" ", string.Empty);
                string bank =
                iban.Substring(4, iban.Length - 4) + iban.Substring(0, 4);
                int asciiShift = 55;
                StringBuilder sb = new StringBuilder();
                foreach (char c in bank)
                {
                    int v;
                    if (char.IsLetter(c)) 
                        v = c - asciiShift;
                    else 
                        v = int.Parse(c.ToString());
                    sb.Append(v);
                }

                string checkSumString = sb.ToString();
                int checksum = int.Parse(checkSumString.Substring(0, 1));
                for (int i = 1; i < checkSumString.Length; i++)
                {
                    int v = int.Parse(checkSumString.Substring(i, 1));
                    checksum *= 10;
                    checksum += v;
                    checksum %= 97;
                }

                return checksum == 1;
            }
            else
                return false;
        }

        return false;
    }

    /// <summary>
    /// Vérification de la validité d'un BIC
    /// </summary>
    /// <param name="bic"></param>
    /// <returns></returns>
    public static bool BicEstValide(this string bic)
    {
        if (!string.IsNullOrWhiteSpace(bic))
        {
            bic = bic.Replace(" ", string.Empty);

            // Source : http://www.catswhocode.com/blog/10-regular-expressions-for-efficient-web-development
            return ((bic.Length == 8 || bic.Length == 11) && Regex.IsMatch(bic, @"([a-zA-Z]{4}[a-zA-Z]{2}[a-zA-Z0-9]{2}([a-zA-Z0-9]{3})?)"));
        }

        return false;
    }
}