using FastEndpoints;

using Haven.Application.Common.Responses;
using Haven.Application.Features.Configuration.Commands.UpdateWebhookSettings;
using Haven.Application.Features.Configuration.Dtos;
using Haven.Presentation.Api.Extensions;

using Mediator;

namespace Haven.Presentation.Api.Endpoints.Configuration;

public sealed class UpdateWebhookSettingsEndpoint(IMediator mediator)
    : Endpoint<UpdateWebhookSettingsCommand, ApiResponse<WebhookSettingsDto>>
{
    public override void Configure()
    {
        Put("/configuration/webhooks");
        Options(x => x.WithTags("Configuration"));
        Summary(s =>
        {
            s.Summary = "Update webhook settings";
            s.Description = "Sets the public base URL used in generated webhook URLs.";
            s[200] = "Success";
            s[400] = "Validation error";
            s[403] = "Forbidden";
        });
    }

    public override async Task HandleAsync(UpdateWebhookSettingsCommand req, CancellationToken ct)
    {
        var result = await mediator.Send(req, ct);
        await this.SendResultAsync(result, ct);
    }
}
