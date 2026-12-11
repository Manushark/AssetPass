import { test, expect } from '@playwright/test';

test.describe('AssetPass Core E2E Flows', () => {
  test('unauthenticated user is redirected to login', async ({ page }) => {
    await page.goto('/dashboard');
    await expect(page).toHaveURL(/\/auth\/login/);
    await expect(page.locator('form')).toBeVisible();
  });

  test('public passport route renders mobile-first shell without auth', async ({ page }) => {
    await page.goto('/p/nonexistent-public-id');
    await expect(page.locator('.passport-card')).toBeVisible();
  });
});
