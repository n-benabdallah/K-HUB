using FluentAssertions;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Presentation.WebApi.Controller;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Hkn.Presentation.WebApi.Tests.Controller;

[TestFixture]
public class NotesControllerAttributesTests
{
    [Test]
    public void NotesController_Should_Have_ApiController_Attribute()
    {
        typeof(NotesController)
            .GetCustomAttribute<ApiControllerAttribute>()
            .Should()
            .NotBeNull();
    }

    [Test]
    public void CreerNote_Should_Have_Correct_Route_HttpPost_And_Parameter_Binding()
    {
        var method = typeof(NotesController).GetMethod(nameof(NotesController.CreerNote))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]");

        method.GetCustomAttribute<HttpPostAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(CreerNoteCommand));

        param.GetCustomAttribute<FromBodyAttribute>()
             .Should().NotBeNull();

        param.GetCustomAttribute<RequiredAttribute>()
             .Should().NotBeNull();

        // Produces 200 (même si le code renvoie CreatedAtAction = 201 en pratique)
        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a => a.StatusCode == StatusCodes.Status200OK &&
                                       a.Type == typeof(Note));
    }

    [Test]
    public void RecupererNoteId_Should_Have_Correct_Route_HttpGet_And_Parameter_Binding()
    {
        var method = typeof(NotesController).GetMethod(nameof(NotesController.RecupererNoteId))!;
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
        produces.Should().Contain(a => a.StatusCode == StatusCodes.Status200OK &&
                                       a.Type == typeof(LienNote));
    }

    [Test]
    public void ModifierNote_Should_Have_Correct_Route_HttpPut_And_Body_Binding()
    {
        var method = typeof(NotesController).GetMethod(nameof(NotesController.ModifierNote))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{id}");

        method.GetCustomAttribute<HttpPutAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(ModifierNoteCommand));

        param.GetCustomAttribute<FromBodyAttribute>()
             .Should().NotBeNull();

        param.GetCustomAttribute<RequiredAttribute>()
             .Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a => a.StatusCode == StatusCodes.Status200OK &&
                                       a.Type == typeof(Note));
    }

    [Test]
    public void SupprimerNote_Should_Have_Correct_Route_HttpDelete_And_Route_Binding()
    {
        var method = typeof(NotesController).GetMethod(nameof(NotesController.SupprimerNote))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{id}");

        method.GetCustomAttribute<HttpDeleteAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(Guid));

        param.GetCustomAttribute<FromRouteAttribute>()
             .Should().NotBeNull();

        param.GetCustomAttribute<RequiredAttribute>()
             .Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a => a.StatusCode == StatusCodes.Status200OK &&
                                       a.Type == typeof(Note));
    }

    [Test]
    public void FiltrerLiensNotes_Should_Have_Correct_Route_HttpGet_And_Query_Bindings()
    {
        var method = typeof(NotesController).GetMethod(nameof(NotesController.FiltrerLiensNotes))!;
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

        // LienNoteCoucheMetier? coucheMetier
        parameters[1].ParameterType.Should().Be(typeof(LienNoteCoucheMetier?));
        parameters[1].GetCustomAttribute<FromQueryAttribute>().Should().NotBeNull();

        // Guid? utilisateurId
        parameters[2].ParameterType.Should().Be(typeof(Guid?));
        parameters[2].GetCustomAttribute<FromQueryAttribute>().Should().NotBeNull();

        // NoteFiltre? noteFiltre
        parameters[3].ParameterType.Should().Be(typeof(NoteFiltre));
        parameters[3].GetCustomAttribute<FromQueryAttribute>().Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a => a.StatusCode == StatusCodes.Status200OK &&
                                       a.Type == typeof(List<LienNote>));
    }

    [Test]
    public void FiltrerNotes_Should_Have_Correct_Route_HttpGet_And_Query_Binding()
    {
        var method = typeof(NotesController).GetMethod(nameof(NotesController.FiltrerNotes))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/filtrer");

        method.GetCustomAttribute<HttpGetAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(NoteFiltre));
        param.GetCustomAttribute<FromQueryAttribute>()
             .Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a => a.StatusCode == StatusCodes.Status200OK &&
                                       a.Type == typeof(List<Note>));
    }

    [Test]
    public void PublierNote_Should_Have_Correct_Route_HttpPost_And_Route_Binding()
    {
        var method = typeof(NotesController).GetMethod(nameof(NotesController.PublierNote))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{id}/publier");

        method.GetCustomAttribute<HttpPostAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(Guid));
        param.GetCustomAttribute<FromRouteAttribute>()
             .Should().NotBeNull();
        param.GetCustomAttribute<RequiredAttribute>()
             .Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a => a.StatusCode == StatusCodes.Status200OK &&
                                       a.Type == typeof(Note));
    }

    [Test]
    public void RestaurerNoteId_Should_Have_Correct_Route_HttpPost_And_Route_Binding()
    {
        var method = typeof(NotesController).GetMethod(nameof(NotesController.RestaurerNoteId))!;
        var route = method.GetCustomAttribute<RouteAttribute>();
        route.Should().NotBeNull();
        route!.Template.Should().Be("api/[controller]/{id}/restaurer");

        method.GetCustomAttribute<HttpPostAttribute>()
              .Should().NotBeNull();

        var param = method.GetParameters().Single();
        param.ParameterType.Should().Be(typeof(Guid));
        param.GetCustomAttribute<FromRouteAttribute>()
             .Should().NotBeNull();
        param.GetCustomAttribute<RequiredAttribute>()
             .Should().NotBeNull();

        var produces = method.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList();
        produces.Should().Contain(a => a.StatusCode == StatusCodes.Status200OK &&
                                       a.Type == typeof(Note));
    }
}
