using FluentAssertions;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Relances.Models;
using Hkn.Presentation.WebApi.Controller;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Hkn.Presentation.WebApi.Tests.Controller;

[TestFixture]
public class RelancesControllerAttributesTests
{
    [Test]
    public void RelancesController_Should_Have_ApiController_Attribute()
    {
        typeof(RelancesController)
            .GetCustomAttribute<ApiControllerAttribute>()
            .Should()
            .NotBeNull();
    }

    [Test]
    public void CreerRelance_Should_Have_Correct_Route_HttpPost_And_Parameter_Binding()
    {
        var method = typeof(RelancesController).GetMethod(nameof(RelancesController.CreerRelance))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]");

        method.GetCustomAttribute<HttpPostAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(CreerRelanceCommand));

        param.GetCustomAttribute<FromBodyAttribute>()
             .Should().NotBeNull();

        param.GetCustomAttribute<RequiredAttribute>()
             .Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(Relance));
    }

    [Test]
    public void RecupererRelanceId_Should_Have_Correct_Route_HttpGet_And_Parameter_Binding()
    {
        var method = typeof(RelancesController).GetMethod(nameof(RelancesController.RecupererRelanceId))!;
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
            a.Type == typeof(Relance));
    }

    [Test]
    public void FiltrerLiensRelances_Should_Have_Correct_Route_HttpGet_And_Query_Binding()
    {
        var method = typeof(RelancesController).GetMethod(nameof(RelancesController.FiltrerLiensRelances))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/filtrer-liens");

        method.GetCustomAttribute<HttpGetAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(LienRelanceFiltre));

        param.GetCustomAttribute<FromQueryAttribute>()
             .Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(List<LienRelance>));
    }

    [Test]
    public void FiltrerRelances_Should_Have_Correct_Route_HttpGet_And_Query_Binding()
    {
        var method = typeof(RelancesController).GetMethod(nameof(RelancesController.FiltrerRelances))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/filtrer");

        method.GetCustomAttribute<HttpGetAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(RelanceFiltre));

        param.GetCustomAttribute<FromQueryAttribute>()
             .Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(List<Relance>));
    }

    [Test]
    public void ReprogrammerRelance_Should_Have_Correct_Route_HttpPost_And_Body_Binding()
    {
        var method = typeof(RelancesController).GetMethod(nameof(RelancesController.ReprogrammerRelance))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{id}/reprogrammer");

        method.GetCustomAttribute<HttpPostAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(ReprogrammerRelanceCommand));

        param.GetCustomAttribute<FromBodyAttribute>()
             .Should().NotBeNull();
        param.GetCustomAttribute<RequiredAttribute>()
             .Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(Relance));
    }

    [Test]
    public void LancerRelance_Should_Have_Correct_Route_HttpPost_And_Query_Binding()
    {
        var method = typeof(RelancesController).GetMethod(nameof(RelancesController.LancerRelance))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{id}/envoyer");

        method.GetCustomAttribute<HttpPostAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(Guid));

        param.GetCustomAttribute<FromQueryAttribute>()
             .Should().NotBeNull();
        param.GetCustomAttribute<RequiredAttribute>()
             .Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(Relance));
    }

    [Test]
    public void TerminerRelance_Should_Have_Correct_Route_HttpPost_And_Query_Binding()
    {
        var method = typeof(RelancesController).GetMethod(nameof(RelancesController.TerminerRelance))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{id}/terminer");

        method.GetCustomAttribute<HttpPostAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(Guid));

        param.GetCustomAttribute<FromQueryAttribute>()
             .Should().NotBeNull();
        param.GetCustomAttribute<RequiredAttribute>()
             .Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(Relance));
    }

    [Test]
    public void AnnulerRelance_Should_Have_Correct_Route_HttpPost_And_Query_Binding()
    {
        var method = typeof(RelancesController).GetMethod(nameof(RelancesController.AnnulerRelance))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{id}/annuler");

        method.GetCustomAttribute<HttpPostAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(Guid));

        param.GetCustomAttribute<FromQueryAttribute>()
             .Should().NotBeNull();
        param.GetCustomAttribute<RequiredAttribute>()
             .Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(Relance));
    }

    [Test]
    public void SupprimerRelance_Should_Have_Correct_Route_HttpDelete_And_Query_Binding()
    {
        var method = typeof(RelancesController).GetMethod(nameof(RelancesController.SupprimerRelance))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{id}");

        method.GetCustomAttribute<HttpDeleteAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(Guid));

        param.GetCustomAttribute<FromQueryAttribute>()
             .Should().NotBeNull();
        param.GetCustomAttribute<RequiredAttribute>()
             .Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a =>
            a.StatusCode == StatusCodes.Status200OK &&
            a.Type == typeof(Relance));
    }
}
