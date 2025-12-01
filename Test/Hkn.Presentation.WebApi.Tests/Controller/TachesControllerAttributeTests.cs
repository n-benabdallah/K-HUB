using FluentAssertions;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Presentation.WebApi.Controller;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Hkn.Presentation.WebApi.Tests.Controller;

[TestFixture]
public class TachesControllerAttributesTests
{
    [Test]
    public void TachesController_Should_Have_ApiController_Attribute()
    {
        typeof(TachesController)
            .GetCustomAttribute<ApiControllerAttribute>()
            .Should()
            .NotBeNull();
    }

    [Test]
    public void CreerTache_Should_Have_Correct_Route_HttpPost_And_Parameter_Binding()
    {
        var method = typeof(TachesController).GetMethod(nameof(TachesController.CreerTache))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]");

        method.GetCustomAttribute<HttpPostAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(CreerTacheCommand));

        param.GetCustomAttribute<FromBodyAttribute>()
             .Should().NotBeNull();

        param.GetCustomAttribute<RequiredAttribute>()
             .Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(Tache));
    }

    [Test]
    public void RecupererLienTacheId_Should_Have_Correct_Route_HttpGet_And_Parameter_Binding()
    {
        var method = typeof(TachesController).GetMethod(nameof(TachesController.RecupererLienTacheId))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{id}");

        method.GetCustomAttribute<HttpGetAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(Guid));

        param.GetCustomAttribute<FromRouteAttribute>()
             .Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(LienTache));
    }

    [Test]
    public void FiltrerLienTaches_Should_Have_Correct_Route_HttpGet_And_Query_Bindings()
    {
        var method = typeof(TachesController).GetMethod(nameof(TachesController.FiltrerLienTaches))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/filtrer-liens");

        method.GetCustomAttribute<HttpGetAttribute>()
              .Should().NotBeNull();

        var parameters = method.GetParameters();
        parameters.Length.Should().Be(4);

        // Guid? coucheMetierId
        parameters[0].ParameterType.Should().Be(typeof(Guid?));
        parameters[0].GetCustomAttribute<FromQueryAttribute>().Should().NotBeNull();

        // LienTacheCoucheMetier? coucheMetier
        parameters[1].ParameterType.Should().Be(typeof(LienTacheCoucheMetier?));
        parameters[1].GetCustomAttribute<FromQueryAttribute>().Should().NotBeNull();

        // Guid? createurId
        parameters[2].ParameterType.Should().Be(typeof(Guid?));
        parameters[2].GetCustomAttribute<FromQueryAttribute>().Should().NotBeNull();

        // TacheFiltre? tacheFiltre
        parameters[3].ParameterType.Should().Be(typeof(TacheFiltre));
        parameters[3].GetCustomAttribute<FromQueryAttribute>().Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(List<LienTache>));
    }

    [Test]
    public void FiltrerTaches_Should_Have_Correct_Route_HttpGet_And_Query_Binding()
    {
        var method = typeof(TachesController).GetMethod(nameof(TachesController.FiltrerTaches))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/filtrer");

        method.GetCustomAttribute<HttpGetAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(TacheFiltre));
        param.GetCustomAttribute<FromQueryAttribute>()
             .Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(List<Tache>));
    }

    [Test]
    public void ModifierTache_Should_Have_Correct_Route_HttpPut_And_Bindings()
    {
        var method = typeof(TachesController).GetMethod(nameof(TachesController.ModifierTache))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{id}");

        method.GetCustomAttribute<HttpPutAttribute>()
              .Should().NotBeNull();

        var parameters = method.GetParameters();
        parameters.Length.Should().Be(2);

        // id from route
        parameters[0].ParameterType.Should().Be(typeof(Guid));
        parameters[0].GetCustomAttribute<FromRouteAttribute>().Should().NotBeNull();
        parameters[0].GetCustomAttribute<RequiredAttribute>().Should().NotBeNull();

        // command from body
        parameters[1].ParameterType.Should().Be(typeof(ModifierTacheCommand));
        parameters[1].GetCustomAttribute<FromBodyAttribute>().Should().NotBeNull();
        parameters[1].GetCustomAttribute<RequiredAttribute>().Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(Tache));
    }

    [Test]
    public void AffecterTache_Should_Have_Correct_Route_HttpPost_And_Bindings()
    {
        var method = typeof(TachesController).GetMethod(nameof(TachesController.AffecterTache))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{id}/affecter");

        method.GetCustomAttribute<HttpPostAttribute>()
              .Should().NotBeNull();

        var parameters = method.GetParameters();
        parameters.Length.Should().Be(2);

        // id from route
        parameters[0].ParameterType.Should().Be(typeof(Guid));
        parameters[0].GetCustomAttribute<FromRouteAttribute>().Should().NotBeNull();
        parameters[0].GetCustomAttribute<RequiredAttribute>().Should().NotBeNull();

        // command from query
        parameters[1].ParameterType.Should().Be(typeof(AffecterTacheCommand));
        parameters[1].GetCustomAttribute<FromQueryAttribute>().Should().NotBeNull();
        parameters[1].GetCustomAttribute<RequiredAttribute>().Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(Tache));
    }

    [Test]
    public void TraiterTache_Should_Have_Correct_Route_HttpPost_And_Route_Binding()
    {
        var method = typeof(TachesController).GetMethod(nameof(TachesController.TraiterTache))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{id}/traiter");

        method.GetCustomAttribute<HttpPostAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(Guid));
        param.GetCustomAttribute<FromRouteAttribute>().Should().NotBeNull();
        param.GetCustomAttribute<RequiredAttribute>().Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(Tache));
    }

    [Test]
    public void SuspendreTache_Should_Have_Correct_Route_HttpPost_And_Route_Binding()
    {
        var method = typeof(TachesController).GetMethod(nameof(TachesController.SuspendreTache))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{id}/suspendre");

        method.GetCustomAttribute<HttpPostAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(Guid));
        param.GetCustomAttribute<FromRouteAttribute>().Should().NotBeNull();
        param.GetCustomAttribute<RequiredAttribute>().Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(Tache));
    }

    [Test]
    public void RestaurerTache_Should_Have_Correct_Route_HttpPost_And_Route_Binding()
    {
        var method = typeof(TachesController).GetMethod(nameof(TachesController.RestaurerTache))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{id}/restaurer");

        method.GetCustomAttribute<HttpPostAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(Guid));
        param.GetCustomAttribute<FromRouteAttribute>().Should().NotBeNull();
        param.GetCustomAttribute<RequiredAttribute>().Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(Tache));
    }

    [Test]
    public void SupprimerTache_Should_Have_Correct_Route_HttpDelete_And_Route_Binding()
    {
        var method = typeof(TachesController).GetMethod(nameof(TachesController.SupprimerTache))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{id}");

        method.GetCustomAttribute<HttpDeleteAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(Guid));
        param.GetCustomAttribute<FromRouteAttribute>().Should().NotBeNull();
        param.GetCustomAttribute<RequiredAttribute>().Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(Tache));
    }
}
