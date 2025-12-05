using FluentAssertions;
using Hkn.Application.Modules.Siren.Features;
using Hkn.Application.Modules.Siren.Models;
using Hkn.Presentation.WebApi.Controller;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Collections.Generic;

namespace Hkn.Presentation.WebApi.Tests.Controller;

[TestFixture]
public class SirenControllerAttributesTests
{
    [Test]
    public void SirenController_Should_Have_ApiController_Attribute()
    {
        typeof(SirenController)
            .GetCustomAttribute<ApiControllerAttribute>()
            .Should()
            .NotBeNull();
    }

    [Test]
    public void ObtenirInfosSociete_Should_Have_Correct_Route_HttpGet_And_Parameter_Binding()
    {
        var method = typeof(SirenController).GetMethod(nameof(SirenController.ObtenirInfosSociete))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{siren}");

        method.GetCustomAttribute<HttpGetAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(string));
        param.GetCustomAttribute<FromRouteAttribute>().Should().NotBeNull();
        param.GetCustomAttribute<RequiredAttribute>().Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(Societe));
    }

    [Test]
    public void ObtenirSiege_Should_Have_Correct_Route_HttpGet_And_Parameter_Binding()
    {
        var method = typeof(SirenController).GetMethod(nameof(SirenController.ObtenirSiege))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{siren}/siege");

        method.GetCustomAttribute<HttpGetAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(string));
        param.GetCustomAttribute<FromRouteAttribute>().Should().NotBeNull();
        param.GetCustomAttribute<RequiredAttribute>().Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(Siege));
    }

    [Test]
    public void ObtenirDirigeants_Should_Have_Correct_Route_HttpGet_And_Parameter_Binding()
    {
        var method = typeof(SirenController).GetMethod(nameof(SirenController.ObtenirDirigeants))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{siren}/dirigeants");

        method.GetCustomAttribute<HttpGetAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(string));
        param.GetCustomAttribute<FromRouteAttribute>().Should().NotBeNull();
        param.GetCustomAttribute<RequiredAttribute>().Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(List<Dirigeant>));
    }

    [Test]
    public void EntrepriseFermee_Should_Have_Correct_Route_HttpGet_And_Parameter_Binding()
    {
        var method = typeof(SirenController).GetMethod(nameof(SirenController.EntrepriseFermee))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{siren}/fermee");

        method.GetCustomAttribute<HttpGetAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(string));
        param.GetCustomAttribute<FromRouteAttribute>().Should().NotBeNull();
        param.GetCustomAttribute<RequiredAttribute>().Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(bool));
    }

    [Test]
    public void CoodonneesPostales_Should_Have_Correct_Route_HttpGet_And_Parameter_Binding()
    {
        var method = typeof(SirenController).GetMethod(nameof(SirenController.CoodonneesPostales))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{siren}/coordonnees");

        method.GetCustomAttribute<HttpGetAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(string));
        param.GetCustomAttribute<FromRouteAttribute>().Should().NotBeNull();
        param.GetCustomAttribute<RequiredAttribute>().Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(CoordonneesPostales));
    }

    [Test]
    public void ObtenirEtablissements_Should_Have_Correct_Route_HttpGet_And_Parameter_Binding()
    {
        var method = typeof(SirenController).GetMethod(nameof(SirenController.ObtenirEtablissements))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{siren}/etablissements");

        method.GetCustomAttribute<HttpGetAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(string));
        param.GetCustomAttribute<FromRouteAttribute>().Should().NotBeNull();
        param.GetCustomAttribute<RequiredAttribute>().Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(List<Etablissement>));
    }

    [Test]
    public void ObtenirDernierChiffreAffaires_Should_Have_Correct_Route_HttpGet_And_Route_Bindings()
    {
        var method = typeof(SirenController).GetMethod(nameof(SirenController.ObtenirDernierChiffreAffaires))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{siren}/chiffre-affaires/{annee}");

        method.GetCustomAttribute<HttpGetAttribute>()
              .Should().NotBeNull();

        var parameters = method.GetParameters();
        parameters.Length.Should().Be(2);

        // siren from route
        parameters[0].ParameterType.Should().Be(typeof(string));
        parameters[0].GetCustomAttribute<FromRouteAttribute>().Should().NotBeNull();
        parameters[0].GetCustomAttribute<RequiredAttribute>().Should().NotBeNull();

        // annee from route
        parameters[1].ParameterType.Should().Be(typeof(string));
        parameters[1].GetCustomAttribute<FromRouteAttribute>().Should().NotBeNull();
        parameters[1].GetCustomAttribute<RequiredAttribute>().Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(FinanceParAnnee));
    }

    [Test]
    public void ObtenirEffectif_Should_Have_Correct_Route_HttpGet_And_Parameter_Binding()
    {
        var method = typeof(SirenController).GetMethod(nameof(SirenController.ObtenirEffectif))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{siren}/effectif");

        method.GetCustomAttribute<HttpGetAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(string));
        param.GetCustomAttribute<FromRouteAttribute>().Should().NotBeNull();
        param.GetCustomAttribute<RequiredAttribute>().Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(EffectifSalarie));
    }
}
