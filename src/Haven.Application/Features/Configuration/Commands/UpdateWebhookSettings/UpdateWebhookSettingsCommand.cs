using Haven.Application.Common;
using Haven.Application.Common.Messaging;
using Haven.Application.Features.Configuration.Dtos;

namespace Haven.Application.Features.Configuration.Commands.UpdateWebhookSettings;

[AdminOnly]
public sealed record UpdateWebhookSettingsCommand(string? WebhookBaseUrl) : ICommand<WebhookSettingsDto>;
