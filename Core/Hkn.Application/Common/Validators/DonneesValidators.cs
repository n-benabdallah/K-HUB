using System;
using System.Text.RegularExpressions;

namespace Hkn.Application.Common.Validators;

public static class DonneesValidators
{
    /// <summary>
    /// Vérification de la longueur max des données "Code"
    /// </summary>
    /// <param name="code"></param>
    /// <returns></returns>
    public static bool CodeEstValide(this string code)
    {
        return (!string.IsNullOrWhiteSpace(code) && code.Length <= 20);
    }

    /// <summary>
    /// Vérification de la conformité d'un identifiant
    /// </summary>
    /// <param name="identifiant"></param>
    /// <returns></returns>
    public static bool IdentifiantEstValide(this string identifiant)
    {
        return !string.IsNullOrWhiteSpace(identifiant) && Guid.TryParse(identifiant, out Guid guid);
    }

    /// <summary>
    /// Vérification de la longueur max des données "Libelle"
    /// </summary>
    /// <param name="libelle"></param>
    /// <returns></returns>
    public static bool LibelleEstValide(this string libelle)
    {
        return (!string.IsNullOrWhiteSpace(libelle) && libelle.Length <= 100);
    }

    /// <summary>
    /// Vérification de la longueur max des données "Nom" et "Prenom"
    /// </summary>
    /// <param name="prenomOuNom"></param>
    /// <returns></returns>
    public static bool PrenomOuNomEstValide(this string prenomOuNom)
    {
        return (!string.IsNullOrWhiteSpace(prenomOuNom) && prenomOuNom.Length <= 50);
    }

    /// <summary>
    /// Vérification de la longueur max des données "Commentaire" ou "Memo"
    /// </summary>
    /// <param name="commentaireOuMemo"></param>
    /// <returns></returns>
    public static bool CommentaireOuMemoEstValide(this string commentaireOuMemo)
    {
        return (!string.IsNullOrWhiteSpace(commentaireOuMemo) && commentaireOuMemo.Length <= 4000);
    }

    /// <summary>
    /// Vérification de la validité d'un numéro de téléphone
    /// (FR + International + Tolérer les espaces, +, ...)
    /// </summary>
    /// <param name="telephoneFax"></param>
    /// <returns></returns>
    public static bool TelephoneFaxEstValide(this string telephoneFax)
    {
        return (
            !string.IsNullOrWhiteSpace(telephoneFax)
            && telephoneFax.Length == 10
            && Regex.IsMatch(telephoneFax, @"^0[1;2;3;4;5;8;9]{1}(([0-9]{2}){4})|((\s[0-9]{2}){4})|((-[0-9]{2}){4})$")
        );
    }

    /// <summary>
    /// Vérification stricte de la validité d'un numéro de téléphone fixe
    /// Numéros de téléphone mobile exclus
    /// </summary>
    /// <param name="telephoneFixe"></param>
    /// <returns></returns>
    public static bool TelephoneFixeEstValide(this string telephoneFixe)
    {
        return (
            !string.IsNullOrWhiteSpace(telephoneFixe)
            && telephoneFixe.Length == 10
            && Regex.IsMatch(telephoneFixe, @"^0[1;2;3;4;5;8;9]{1}(([0-9]{2}){4})|((\s[0-9]{2}){4})|((-[0-9]{2}){4})$")
        );
    }

    /// <summary>
    /// Vérification stricte de la validité d'un numéro de téléphone fixe ou portable
    /// Numéros de téléphone mobile exclus
    /// </summary>
    /// <param name="telephone"></param>
    /// <returns></returns>
    public static bool TelephoneEstValide(this string telephone)
    {
        return (
            !string.IsNullOrWhiteSpace(telephone)
            && telephone.Length == 10
            && Regex.IsMatch(telephone, @"^0[1;2;3;4;5;6;7;8;9]{1}(([0-9]{2}){4})|((\s[0-9]{2}){4})|((-[0-9]{2}){4})$")
        );
    }

    /// <summary>
    /// Vérification stricte de la validité d'un numéro de mobile
    /// Numéros de téléphone fixe et fax exclus
    /// </summary>
    /// <param name="telephoneFixe"></param>
    /// <returns></returns>
    public static bool TelephoneMobileEstValide(this string mobile)
    {
        return (
            !string.IsNullOrWhiteSpace(mobile)
            && mobile.Length == 10
            && Regex.IsMatch(mobile, @"^0[6-7]{1}(([0-9]{2}){4})|((\s[0-9]{2}){4})|((-[0-9]{2}){4})$")
        );
    }

    /// <summary>
    /// Vérification de la validité d'une adresse email
    /// </summary>
    /// <param name="email"></param>
    /// <returns></returns>
    public static bool EmailEstValide(this string email)
    {
        // Source : http://stackoverflow.com/questions/16167983/best-regular-expression-for-email-validation-in-c-sharp
        return (
            !string.IsNullOrWhiteSpace(email)
            && Regex.IsMatch(email, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase)
        );
    }

    /// <summary>
    /// Vérification de la validité d'une date
    /// </summary>
    /// <param name="date"></param>
    /// <returns></returns>
    public static bool DateEstValide(this DateTime? date)
    {
        return (
            date != null
            && date >= new DateTime(1900, 1, 1)
        );
    }
}