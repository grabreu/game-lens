using System.Net;
using Microsoft.AspNetCore.Http;
using Reqnroll;
using Shouldly;

namespace GameLens.Api.Tests.Acceptance.Steps.Common;

[Binding]
public sealed class ValidationSteps(ScenarioContext context)
{
    [Then("a validation error should occur for {string}")]
    public async Task ThenAValidationErrorShouldOccurFor(string field)
    {
        var response = context.Get<HttpResponseMessage>();

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();

        problem.ShouldNotBeNull();
        problem.Errors.ShouldContainKey(field);
    }
}
