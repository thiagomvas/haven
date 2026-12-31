using FastEndpoints;

using Haven.Application.Common.Responses;
using Haven.Application.Features.Configuration.Queries.GetWebhookSettings;
using Haven.Application.Features.Configuration.Dtos;
using Haven.Presentation.Api.Extensions;

using Mediator;

namespace Haven.Presentation.Api.Endpoints.Configuration;

public sealed class GetWebhookSettingsEndpoint(IMediator mediator)
    : EndpointWithoutRequest<ApiResponse<WebhookSettingsDto>>
{
    public override void Configure()
    {
        Get("/configuration/webhooks");
        Options(x => x.WithTags("Configuration"));
        Summary(s =>
        {
            s.Summary = "Get webhook settings";
            s.Description = "Returns the public base URL used in generated webhook URLs.";
            s[200] = "Success";
            s[403] = "Forbidden";
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var result = await mediator.Send(new GetWebhookSettingsQuery(), ct);
        await this.SendResultAsync(result, ct);
    }
}
