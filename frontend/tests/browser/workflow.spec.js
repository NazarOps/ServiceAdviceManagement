import { test, expect } from '@playwright/test';
import { mkdir } from 'node:fs/promises';
import { join } from 'node:path';

const screenshotDirectory =
  process.env.SAM_SCREENSHOT_DIR || '../obj/screenshots';

async function login(page, name) {
  await page.goto('/');
  await page.getByLabel('Användarnamn').fill(name);
  await page.getByLabel('Lösenord').fill('Demo-Service-2026!');
  await page.getByRole('button', { name: 'Logga in →', exact: true }).click();
  await expect(page.getByRole('navigation')).toBeVisible();
}
async function screenshot(page, name) {
  await mkdir(screenshotDirectory, { recursive: true });
  await page.screenshot({
    path: join(screenshotDirectory, `${name}.png`),
    fullPage: true,
  });
}

test('all three roles complete a real API workflow and text is safely rendered', async ({
  page,
}) => {
  const errors = [];
  page.on('pageerror', (error) => errors.push(error.message));
  await page.goto('/');
  await screenshot(page, '01-inloggning');
  await login(page, 'analyst.demo');
  await page
    .getByRole('navigation')
    .getByRole('button', { name: /Nytt serviceråd/ })
    .click();
  const title = '<img src=x onerror="window.xss=true"> Demokontroll';
  await page
    .locator('[name=engineId]')
    .selectOption({ label: 'DEMO-ENGINE-001 · Demo D4' });
  await page.locator('[name=title]').fill(title);
  await page.locator('[name=priority]').selectOption('High');
  const date = page.locator('[name=dueDate]');
  await date.fill(await date.getAttribute('min'));
  await page
    .locator('[name=instruction]')
    .fill('Kontrollera den påhittade motorns kylning. Ingen riktig motordata.');
  await screenshot(page, '02-nytt-servicerad');
  await page
    .getByRole('button', { name: 'Skicka serviceråd →', exact: true })
    .click();
  await expect(
    page.getByRole('heading', { name: title, exact: true }),
  ).toBeVisible();
  await expect(page.locator('img')).toHaveCount(0);
  expect(await page.evaluate(() => window.xss)).toBeUndefined();
  await login(page, 'manager.north');
  await page.getByRole('button', { name: title, exact: true }).click();
  await page
    .locator('[name=technicianId]')
    .selectOption({ label: 'tech.north' });
  await page.getByRole('button', { name: 'Tilldela råd', exact: true }).click();
  await expect(page.locator('.page-heading .Assigned')).toBeVisible();
  await screenshot(page, '03-chefens-tilldelning');
  await login(page, 'tech.north');
  await page.getByRole('button', { name: title, exact: true }).click();
  await page
    .getByRole('button', { name: 'Påbörja uppdrag →', exact: true })
    .click();
  await expect(
    page.getByRole('heading', { name: 'Lämna återrapport' }),
  ).toBeVisible();
  await page.locator('[name=inspectionOutcome]').selectOption('Confirmed');
  await page
    .locator('[name=resolutionOutcome]')
    .selectOption('UnableToResolve');
  await page
    .locator('[name=findings]')
    .fill('Påhittad avvikelse <script>window.xss=true</script>');
  await page.locator('[name=actionsTaken]').fill('Demokontroll genomförd.');
  await page.locator('[name=workDurationMinutes]').fill('37');
  await page.locator('[name=explanation]').fill('Påhittad reservdel saknas.');
  await screenshot(page, '04-teknikerns-aterrapport');
  await page
    .getByRole('button', { name: 'Spara återrapport →', exact: true })
    .click();
  await expect(page.locator('.page-heading .Reported')).toBeVisible();
  await login(page, 'analyst2.demo');
  await page.getByRole('button', { name: title, exact: true }).click();
  await expect(page.getByText('37 minuter', { exact: true })).toBeVisible();
  await page.getByRole('checkbox').check();
  await page.getByRole('button', { name: 'Avsluta råd', exact: true }).click();
  await expect(page.locator('.page-heading .Closed')).toBeVisible();
  await screenshot(page, '05-avslutat-rad');
  await page
    .getByRole('navigation')
    .getByRole('button', { name: /Uppföljning/ })
    .click();
  await expect(page.getByText('100 %', { exact: true })).toHaveCount(2);
  await screenshot(page, '06-uppfoljning');
  expect(errors).toEqual([]);
});

test('mobile layout fits and network failures can be retried', async ({
  page,
}) => {
  await page.setViewportSize({ width: 390, height: 844 });
  await page.route(
    '**/api/advice?*',
    (route) =>
      route.fulfill({
        status: 503,
        contentType: 'application/problem+json',
        body: JSON.stringify({ title: 'Tillfälligt testfel.' }),
      }),
    { times: 1 },
  );
  await login(page, 'manager.north');
  await expect(page.getByRole('alert')).toContainText('Tillfälligt testfel.');
  await page.getByRole('button', { name: 'Försök igen' }).click();
  await expect(page.getByRole('table')).toBeVisible();
  expect(
    await page.evaluate(
      () => document.documentElement.scrollWidth <= window.innerWidth,
    ),
  ).toBe(true);
  await screenshot(page, '07-mobil-inkorg');
});
