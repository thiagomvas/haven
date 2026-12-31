import { useTranslation } from 'react-i18next';

import { WebhookSettings } from '@/api/webhookSettings';
import { Row } from '@/components/layout';
import { Button } from '@/components/ui/Button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/Card';
import { ErrorAlert } from '@/components/ui/ErrorAlert';
import { Form, FormGroup, FormInput, FormLabel } from '@/components/ui/Form';
import { Label } from '@/components/ui/Label';
import { Spinner } from '@/components/ui/Spinner';
import { useForm } from '@/hooks/useForm';
import { useUpdateWebhookSettings, useWebhookSettings } from '@/hooks/useWebhookSettings';

function WebhookSettingsForm({ current }: { current: WebhookSettings }) {
  const { t } = useTranslation('settings');
  const { mutateAsync: updateSettings } = useUpdateWebhookSettings();

  const { values, fieldErrors, submitError, isLoading, handleSubmit, updateField } = useForm({
    initialValues: {
      webhookBaseUrl: current.webhookBaseUrl ?? '',
    },
    onSubmit: async values => {
      await updateSettings({ webhookBaseUrl: values.webhookBaseUrl.trim() || null });
    },
  });

  return (
    <Form onSubmit={handleSubmit} isLoading={isLoading}>
      <FormGroup>
        <FormLabel htmlFor="webhookBaseUrl">{t('webhooks.fields.baseUrl')}</FormLabel>
        <FormInput
          id="webhookBaseUrl"
          type="text"
          value={values.webhookBaseUrl}
          onChange={e => updateField('webhookBaseUrl', e.target.value)}
          placeholder="https://deploy.example.com"
          fieldName="webhookBaseUrl"
          fieldErrors={fieldErrors}
        />
        <Label variant="muted">{t('webhooks.fields.baseUrlHelp')}</Label>
      </FormGroup>
      {submitError && <ErrorAlert message={submitError} variant="block" />}
      <Row justify="flex-end">
        <Button type="submit" variant="primary" isLoading={isLoading}>
          {t('webhooks.save')}
        </Button>
      </Row>
    </Form>
  );
}

export function WebhookSettingsCard() {
  const { t } = useTranslation('settings');
  const { data: settings, isLoading } = useWebhookSettings();

  return (
    <Card>
      <CardHeader>
        <CardTitle>{t('webhooks.title')}</CardTitle>
        <Label variant="muted">{t('webhooks.description')}</Label>
      </CardHeader>
      <CardContent>
        {isLoading || !settings ? (
          <Row justify="center">
            <Spinner />
          </Row>
        ) : (
          <WebhookSettingsForm key={JSON.stringify(settings)} current={settings} />
        )}
      </CardContent>
    </Card>
  );
}
