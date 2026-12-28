import { expect, test } from "@playwright/test";
import { webBaseUrl } from "./config";

test("overview_displays_exception_groups_and_counts", async ({ page }) => {
  const projectId = "project-exceptions-e2e";

  await page.route("**/api/v1/projects", async (route) => {
    await route.fulfill({
      status: 200,
      contentType: "application/json",
      body: JSON.stringify({
        projects: [
          {
            id: projectId,
            name: "Kinetiq",
            slug: "kinetiq",
            environment: "production",
            healthUrl: "https://kinetiq.example/health",
          },
        ],
      }),
    });
  });

  await page.route(
    `**/api/v1/projects/${projectId}/metrics?range=24h`,
    async (route) => {
      await route.fulfill({
        status: 200,
        contentType: "application/json",
        body: JSON.stringify({
          requestVolume: 0,
          errorRate: 0,
          p95Duration: 0,
        }),
      });
    },
  );

  await page.route(
    `**/api/v1/projects/${projectId}/availability`,
    async (route) => {
      await route.fulfill({
        status: 200,
        contentType: "application/json",
        body: JSON.stringify({ status: "available", incidents: [] }),
      });
    },
  );

  await page.route(
    `**/api/v1/projects/${projectId}/exceptions`,
    async (route) => {
      await route.fulfill({
        status: 200,
        contentType: "application/json",
        body: JSON.stringify({
          groups: [
            {
              id: "order-not-found",
              type: "OrderNotFoundError",
              message: "Order was not found.",
              route: "/orders/:id",
              count: 3,
            },
          ],
        }),
      });
    },
  );

  await page.goto(`${webBaseUrl}/sign-in`);
  await page.getByLabel("Email").fill(process.env.PULSE_TEST_EMAIL ?? "owner@example.test");
  await page.getByLabel("Password").fill(process.env.PULSE_TEST_PASSWORD ?? "pulse-test-password");
  await page.getByRole("button", { name: "Sign in" }).click();
  await expect(page.getByRole("heading", { name: "Pulse overview" })).toBeVisible();
  await page.goto(`${webBaseUrl}/`);

  await expect(
    page.getByRole("heading", { name: "Pulse overview" }),
  ).toBeVisible();
  await expect(
    page.getByRole("heading", { name: "Exception groups" }),
  ).toBeVisible();
  await expect(page.getByText("OrderNotFoundError")).toBeVisible();
  await expect(page.getByText("Order was not found.")).toBeVisible();
  await expect(page.getByText("/orders/:id")).toBeVisible();
  await expect(page.getByText("3", { exact: true })).toBeVisible();
});
