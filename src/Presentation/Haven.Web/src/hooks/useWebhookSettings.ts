import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';

import { WebhookSettings, webhookSettingsApi } from '@/api/webhookSettings';

export function useWebhookSettings() {
  return useQuery({
    queryKey: ['webhookSettings'],
    queryFn: webhookSettingsApi.get,
  });
}

export function useUpdateWebhookSettings() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (settings: WebhookSettings) => webhookSettingsApi.update(settings),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['webhookSettings'] });
    },
  });
}
