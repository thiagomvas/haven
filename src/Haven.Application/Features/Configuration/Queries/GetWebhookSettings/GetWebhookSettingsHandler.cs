using Haven.Application.Common;
using Haven.Application.Common.Messaging;
using Haven.Application.Configuration;
using Haven.Application.Features.Configuration.Dtos;

using Microsoft.Extensions.Options;

namespace Haven.Application.Features.Configuration.Queries.GetWebhookSettings;

public sealed class GetWebhookSettingsHandler(IOptionsMonitor<NetworkOptions> options)
    : IQueryHandler<GetWebhookSettingsQuery, WebhookSettingsDto>
{
    public ValueTask<Result<WebhookSettingsDto>> Handle(GetWebhookSettingsQuery request, CancellationToken ct)
        => ValueTask.FromResult(Result<WebhookSettingsDto>.Success(new WebhookSettingsDto(options.CurrentValue.WebhookBaseUrl)));
}
