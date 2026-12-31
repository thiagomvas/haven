using Haven.Application.Common;
using Haven.Application.Common.Messaging;
using Haven.Application.Features.Configuration.Dtos;

namespace Haven.Application.Features.Configuration.Queries.GetWebhookSettings;

[AdminOnly]
public sealed record GetWebhookSettingsQuery : IQuery<WebhookSettingsDto>;
