import { test, expect, type Page } from '@playwright/test';

const userId = '11111111-1111-1111-1111-111111111111';
const deliveryId = '22222222-2222-2222-2222-222222222222';
const pickup = { id: '33333333-3333-3333-3333-333333333333', street: 'Rua A', number: '10', complement: null, city: 'São Paulo', state: 'SP', zipCode: '01000000', latitude: -23.55, longitude: -46.63 };
const destination = { ...pickup, id: '44444444-4444-4444-4444-444444444444', street: 'Rua B' };

async function signIn(page: Page) {
  await page.addInitScript(({ userId }) => localStorage.setItem('buscaai.session', JSON.stringify({
    userId, name: 'Cliente Teste', email: 'cliente@example.test', token: 'browser-fixture-token', expiresAt: '2099-01-01T00:00:00Z',
  })), { userId });
}

test('customer creates a request, sees PINs and accepts an offer', async ({ page }) => {
  await signIn(page);
  let created = false;
  let accepted = false;
  let submissions = 0;
  const offer = { id: '55555555-5555-5555-5555-555555555555', providerId: '66666666-6666-6666-6666-666666666666', proposedPrice: 24, status: 0, expiresAt: new Date(Date.now() + 120000).toISOString() };
  const detail = () => ({ id: deliveryId, itemDescription: 'Notebook preto', deliveryMode: 'Driver', status: accepted ? 'ProviderSelected' : 'ReceivingOffers', suggestedPrice: 25,
    minSuggestedPrice: 20, maxSuggestedPrice: 30, selectedOfferId: accepted ? offer.id : null, acceptedPrice: accepted ? 24 : null,
    createdAt: new Date().toISOString(), pickupAddress: pickup, deliveryAddress: destination, pickupInstructions: 'Portaria' });
  await page.route('**/api/**', async route => {
    const request = route.request();
    const pathname = new URL(request.url()).pathname;
    expect(request.headers().authorization).toBe('Bearer browser-fixture-token');
    let body: unknown;
    if (pathname === '/api/addresses') body = [pickup, destination];
    else if (pathname === '/api/delivery-requests' && request.method() === 'POST') {
      expect(request.postDataJSON()).toMatchObject({ customerId: userId, pickupAddressId: pickup.id, deliveryAddressId: destination.id, itemDescription: 'Notebook preto', deliveryMode: 0 });
      submissions++; created = true;
      body = { id: deliveryId, pickupPin: '1234', deliveryPin: '5678' };
    } else if (pathname.endsWith('/accept')) { accepted = true; await route.fulfill({ status: 204 }); return; }
    else if (pathname.endsWith('/offers')) body = [{ ...offer, status: accepted ? 1 : 0 }];
    else if (pathname.endsWith('/mine')) body = { items: created ? [detail()] : [], page: 1, hasMore: false };
    else if (pathname.endsWith(deliveryId)) body = detail();
    else throw new Error(`Unexpected API call: ${pathname}`);
    await route.fulfill({ status: 200, json: body });
  });
  await page.goto('/');
  await page.getByText('+  Nova busca', { exact: true }).click();
  await expect(page.getByText('Nova busca', { exact: true })).toBeVisible();
  const choices = page.getByRole('radio');
  await choices.nth(0).click();
  await choices.nth(3).click();
  await page.getByLabel('O que vamos buscar?').fill('Notebook preto');
  await page.getByLabel('Instruções de retirada (opcional)').fill('Portaria');
  await page.getByRole('button', { name: 'Revisar busca' }).click();
  await expect(page.getByText('Revise sua busca')).toBeVisible();
  await page.getByRole('button', { name: 'Enviar busca', exact: true }).click();
  await expect(page.getByText('Retirada: 1234')).toBeVisible();
  await expect(page.getByText('Entrega: 5678')).toBeVisible();
  expect(submissions).toBe(1);
  await page.getByRole('button', { name: 'Ver preço e acompanhar propostas' }).click();
  await expect(page.getByText('Recebendo propostas', { exact: true })).toBeVisible();
  await expect(page.getByText('Retirada: 1234')).toBeVisible();
  await page.getByRole('button', { name: 'Escolher proposta' }).click();
  await page.getByRole('button', { name: 'Confirmar aceite' }).click();
  await expect(page.getByText('Prestador selecionado', { exact: true })).toBeVisible();
  await expect(page.getByText(/Valor aceito:/)).toBeVisible();
  await page.reload();
  await expect(page.getByText('Retirada: 1234')).toBeVisible();
  await page.screenshot({ path: 'test-results/customer-delivery.png', fullPage: true });
  await page.goto('/history');
  await expect(page.getByText('Notebook preto', { exact: true })).toBeVisible();
  await expect(page.getByRole('button', { name: 'Próxima', exact: true })).toBeDisabled();
});

test('customer saves an address and recovers from a list failure', async ({ page }) => {
  await signIn(page);
  let failed = true;
  let saved = false;
  await page.route('**/api/addresses', async route => {
    if (route.request().method() === 'POST') {
      expect(route.request().postDataJSON()).toMatchObject({ street: 'Rua C', latitude: -23.5, longitude: -46.6 });
      saved = true;
      await route.fulfill({ status: 201, json: { id: pickup.id } });
    } else if (failed) {
      failed = false;
      await route.fulfill({ status: 503, json: { title: 'Temporariamente indisponível' } });
    } else await route.fulfill({ json: saved ? [{ ...pickup, street: 'Rua C' }] : [] });
  });
  await page.goto('/addresses');
  await expect(page.getByText('Temporariamente indisponível')).toBeVisible();
  await page.getByRole('button', { name: 'Tentar carregar novamente' }).click();
  await expect(page.getByText('Salve os locais de retirada e entrega para criar sua primeira busca.')).toBeVisible();
  for (const [label, value] of Object.entries({ Rua: 'Rua C', Número: '10', Cidade: 'São Paulo', UF: 'SP', CEP: '01000000', Latitude: '-23.5', Longitude: '-46.6' }))
    await page.getByLabel(label, { exact: true }).fill(value);
  await page.getByRole('button', { name: 'Salvar endereço', exact: true }).click();
  await expect(page.getByText('Endereço salvo. Ele já pode ser selecionado em uma nova busca.')).toBeVisible();
  await expect(page.getByText('Rua C, 10 — São Paulo/SP', { exact: true })).toBeVisible();
});
