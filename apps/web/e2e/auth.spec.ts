import { expect, test } from "@playwright/test";

test("valid_owner_credentials_show_private_overview", async ({ page }) => {
  await page.goto("http://127.0.0.1:5173/");

  await page.getByLabel("Email").fill(process.env.PULSE_TEST_EMAIL ?? "owner@example.test");
  await page.getByLabel("Password").fill(process.env.PULSE_TEST_PASSWORD ?? "pulse-test-password");
  await page.getByRole("button", { name: "Sign in" }).click();

  await expect(page.getByRole("heading", { name: "Pulse overview" })).toBeVisible();
});

test("unauthenticated_access_shows_sign_in", async ({ page }) => {
  await page.goto("http://127.0.0.1:5173/");

  await expect(page.getByRole("button", { name: "Sign in" })).toBeVisible();
  await expect(page.getByRole("heading", { name: "Pulse overview" })).not.toBeVisible();
});

test("invalid_credentials_remain_unauthenticated", async ({ page }) => {
  await page.goto("http://127.0.0.1:5173/");

  await page.getByLabel("Email").fill("invalid@example.test");
  await page.getByLabel("Password").fill("wrong-password");
  await page.getByRole("button", { name: "Sign in" }).click();

  await expect(page.getByRole("heading", { name: "Pulse overview" })).not.toBeVisible();
  await expect(page.getByRole("button", { name: "Sign in" })).toBeVisible();
});
