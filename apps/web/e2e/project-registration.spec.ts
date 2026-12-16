import { expect, test } from "@playwright/test";

test("owner_can_register_kinetiq_from_the_overview", async ({ page }) => {
  const slug = `kinetiq-e2e-${Date.now()}`;

  await page.goto("http://127.0.0.1:5173/");

  await page.getByLabel("Email").fill(process.env.PULSE_TEST_EMAIL ?? "owner@example.test");
  await page.getByLabel("Password").fill(process.env.PULSE_TEST_PASSWORD ?? "pulse-test-password");
  await page.getByRole("button", { name: "Sign in" }).click();

  await expect(page.getByText("Register project").first()).toBeVisible();

  await page.getByLabel("Project name").fill("Kinetiq");
  await page.getByLabel("Slug (optional)").fill(slug);
  await page.getByLabel("Health URL").fill("https://kinetiq.example/health");
  await page.getByRole("button", { name: "Register project" }).click();

  await expect(page.getByText("Kinetiq")).toBeVisible();
  await expect(page.getByText("Ingestion key")).toBeVisible();
});
