import { test, expect } from '@playwright/test';

const userId = '71111111-1111-1111-1111-111111111111';
const driverId = '72222222-2222-2222-2222-222222222222';
const deliveryId = '73333333-3333-3333-3333-333333333333';

test('driver registers, goes online, offers and completes a delivery', async ({ page, context }) => {
  await context.grantPermissions(['geolocation'], { origin: 'http://127.0.0.1:8091' });
  await context.setGeolocation({ latitude: -23.5505, longitude: -46.6333 });
  await page.addInitScript(({ userId }) => localStorage.setItem('buscaai.session', JSON.stringify({
    userId, name: 'Entregador Teste', email: 'driver@example.test', token: 'provider-fixture-token', expiresAt: '2099-01-01T00:00:00Z',
  })), { userId });

  let registered = false;
  let online = false;
  let accepted = false;
  let status = 'ProviderSelected';
  let lastPin: string | null = null;
  const statuses: Record<number, string> = { 5: 'GoingToPickup', 6: 'ArrivedAtPickup', 7: 'ItemPickedUp', 8: 'InTransit', 9: 'ArrivedAtDestination', 10: 'Delivered' };
  const dashboard = () => ({
    driver: registered ? { id: driverId, vehicleType: 'Bicicleta', isOnline: online, latitude: online ? -23.5505 : null, longitude: online ? -46.6333 : null } : null,
    opportunities: registered && online && !accepted ? [{ deliveryRequestId: deliveryId, itemDescription: 'Envelope', itemCategory: 'Documents', itemWeightGrams: null,
      pickupCity: 'São Paulo', deliveryCity: 'São Paulo', distanceToPickupKm: 0.8, suggestedPrice: 22, minSuggestedPrice: 18, maxSuggestedPrice: 28,
      currentOfferId: null, currentOfferPrice: null, currentOfferExpiresAt: null }] : [],
    activeDeliveries: accepted && status !== 'Delivered' ? [{ deliveryRequestId: deliveryId, itemDescription: 'Envelope', status,
      pickupAddress: 'Rua A, 10 - São Paulo/SP', deliveryAddress: 'Rua B, 20 - São Paulo/SP', pickupInstructions: 'Portaria', acceptedPrice: 21 }] : [],
  });
  await page.route('**/api/**', async route => {
    const request = route.request();
    const pathname = new URL(request.url()).pathname;
    expect(request.headers().authorization).toBe('Bearer provider-fixture-token');
    if (pathname === '/api/providers/me') return route.fulfill({ json: dashboard() });
    if (pathname === '/api/drivers' && request.method() === 'POST') {
      expect(request.postDataJSON()).toMatchObject({ userId, documentNumber: '123456789', vehicleType: 'Bicicleta' });
      registered = true; return route.fulfill({ status: 201, json: { id: driverId } });
    }
    if (pathname.endsWith('/location')) {
      expect(request.postDataJSON()).toMatchObject({ latitude: -23.5505, longitude: -46.6333 });
      return route.fulfill({ status: 204 });
    }
    if (pathname.endsWith('/availability')) {
      online = request.postDataJSON().isOnline; return route.fulfill({ status: 204 });
    }
    if (pathname.endsWith('/driver-offers')) {
      expect(request.postDataJSON()).toMatchObject({ driverId, proposedPrice: 21 });
      accepted = true; return route.fulfill({ status: 201, json: { id: '74444444-4444-4444-4444-444444444444' } });
    }
    if (pathname.endsWith('/status')) {
      const body = request.postDataJSON();
      if (body.status === 7 || body.status === 10) lastPin = body.pin;
      status = statuses[body.status];
      return route.fulfill({ status: 204 });
    }
    throw new Error(`Unexpected API call: ${request.method()} ${pathname}`);
  });

  await page.goto('/provider');
  await expect(page.getByText('Começar como entregador')).toBeVisible();
  await page.getByLabel('Documento').fill('123456789');
  await page.getByLabel('Veículo').fill('Bicicleta');
  await page.getByRole('button', { name: 'Cadastrar como entregador' }).click();
  await expect(page.getByText('Offline', { exact: true })).toBeVisible();
  await page.getByRole('button', { name: 'Atualizar localização e ficar online' }).click();
  await expect(page.getByText('Online e recebendo oportunidades')).toBeVisible();
  await expect(page.getByText('Envelope', { exact: true })).toBeVisible();
  await expect(page.getByText('São Paulo → São Paulo')).toBeVisible();
  await expect(page.getByText('Rua A, 10 - São Paulo/SP')).toHaveCount(0);
  await page.getByRole('button', { name: 'Fazer proposta' }).click();
  await page.getByLabel('Valor em reais').fill('21');
  await page.getByRole('button', { name: 'Enviar proposta' }).click();
  await expect(page.getByText('Rua A, 10 - São Paulo/SP')).toBeVisible();
  await page.getByRole('button', { name: 'Iniciar deslocamento' }).click();
  await page.getByRole('button', { name: 'Confirmar chegada à retirada' }).click();
  await page.getByLabel('PIN de retirada').fill('1234');
  await page.getByRole('button', { name: 'Confirmar retirada' }).click();
  expect(lastPin).toBe('1234');
  await page.getByRole('button', { name: 'Iniciar transporte' }).click();
  await page.getByRole('button', { name: 'Confirmar chegada ao destino' }).click();
  await page.getByLabel('PIN de entrega').fill('5678');
  await page.getByRole('button', { name: 'Concluir entrega' }).click();
  expect(lastPin).toBe('5678');
  await expect(page.getByText('Nenhuma entrega atribuída.')).toBeVisible();
  await page.screenshot({ path: 'test-results/provider-complete.png', fullPage: true });
});
