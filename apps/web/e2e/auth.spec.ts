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

test("identity_login_uses_secure_session_cookie", async ({ request }) => {
  const response = await request.post(
    "http://127.0.0.1:8080/api/v1/auth/login?useCookies=true",
    {
      data: {
        email: process.env.PULSE_TEST_EMAIL ?? "owner@example.test",
        password: process.env.PULSE_TEST_PASSWORD ?? "pulse-test-password",
      },
    },
  );

  expect(response.ok()).toBeTruthy();
  const setCookie = response.headers()["set-cookie"];
  expect(setCookie).toMatch(/HttpOnly/i);
  expect(setCookie).toMatch(/SameSite=Lax/i);
  expect(setCookie).toMatch(/Secure/i);
});
