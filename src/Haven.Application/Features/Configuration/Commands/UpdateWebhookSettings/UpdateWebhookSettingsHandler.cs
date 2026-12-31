using System.Text.Json;

using Haven.Application.Common;
using Haven.Application.Common.Interfaces;
using Haven.Application.Common.Interfaces.Repositories;
using Haven.Application.Common.Messaging;
using Haven.Application.Configuration;
using Haven.Application.Features.Configuration.Dtos;
using Haven.Application.Features.Configuration.Events;

using Microsoft.Extensions.Options;

namespace Haven.Application.Features.Configuration.Commands.UpdateWebhookSettings;

public sealed class UpdateWebhookSettingsHandler(
    IOptionsMonitor<NetworkOptions> networkOptions,
    IHavenSettingRepository repository,
    IHavenConfigurationStore store,
    IUnitOfWork unitOfWork,
    Mediator.IMediator mediator)
    : ICommandHandler<UpdateWebhookSettingsCommand, WebhookSettingsDto>
{
    public async ValueTask<Result<WebhookSettingsDto>> Handle(UpdateWebhookSettingsCommand request, CancellationToken ct)
    {
        // Work on a copy so the cached options are untouched until the change is saved.
        var options = JsonSerializer.Deserialize<NetworkOptions>(JsonSerializer.Serialize(networkOptions.CurrentValue))!;
        options.WebhookBaseUrl = string.IsNullOrWhiteSpace(request.WebhookBaseUrl)
            ? null
            : request.WebhookBaseUrl.Trim().TrimEnd('/');

        await repository.UpsertAsync(NetworkOptions.SectionName, JsonSerializer.Serialize(options), ct);
        unitOfWork.OnAfterSave(() => store.Invalidate(NetworkOptions.SectionName));

        await mediator.Publish(new ConfigurationUpdatedNotification(), ct);

        return Result<WebhookSettingsDto>.Success(new WebhookSettingsDto(options.WebhookBaseUrl));
    }
}
