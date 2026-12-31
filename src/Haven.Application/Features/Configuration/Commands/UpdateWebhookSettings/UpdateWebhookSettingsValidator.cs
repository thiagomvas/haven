using FluentValidation;

namespace Haven.Application.Features.Configuration.Commands.UpdateWebhookSettings;

public sealed class UpdateWebhookSettingsValidator : AbstractValidator<UpdateWebhookSettingsCommand>
{
    public UpdateWebhookSettingsValidator()
    {
        RuleFor(x => x.WebhookBaseUrl)
            .Must(BeValidBaseUrl)
            .WithMessage("Webhook URL must be an http(s) URL without a query or fragment, e.g. https://deploy.example.com.")
            .When(x => !string.IsNullOrWhiteSpace(x.WebhookBaseUrl));
    }

    private static bool BeValidBaseUrl(string? value) =>
        Uri.TryCreate(value?.Trim(), UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
        && uri.Query.Length == 0
        && uri.Fragment.Length == 0;
}
