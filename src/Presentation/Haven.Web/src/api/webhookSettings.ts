import { apiClient } from './client';

export interface WebhookSettings {
  webhookBaseUrl: string | null;
}

export const webhookSettingsApi = {
  get: () => apiClient.get<WebhookSettings>('/configuration/webhooks'),
  update: (settings: WebhookSettings) =>
    apiClient.put<WebhookSettings>('/configuration/webhooks', settings),
};
