import { expect, test, type Page } from "@playwright/test";
import { apiBaseUrl, webBaseUrl } from "./config";

async function showOnlyProject(page: Page, projectId: string) {
  await page.route("**/api/v1/projects", async (route) => {
    const response = await route.fetch();
    const result = await response.json();

    await route.fulfill({
      response,
      json: {
        ...result,
        projects: result.projects.filter((project: { id: string }) => project.id === projectId),
      },
    });
  });
}

test("overview_displays_metrics_for_the_selected_time_range", async ({ page }) => {
  const suffix = `metrics-e2e-${Date.now()}`;
  const now = new Date();

  await page.goto(`${webBaseUrl}/`);
  await page.getByLabel("Email").fill(process.env.PULSE_TEST_EMAIL ?? "owner@example.test");
  await page.getByLabel("Password").fill(process.env.PULSE_TEST_PASSWORD ?? "pulse-test-password");
  await page.getByRole("button", { name: "Sign in" }).click();
  await expect(page.getByRole("heading", { name: "Pulse overview" })).toBeVisible();

  const registration = await page.request.post(`${apiBaseUrl}/api/v1/projects`, {
    data: {
      name: `000 Metrics ${suffix}`,
      slug: suffix,
      environment: "production",
      healthUrl: "https://kinetiq.example/health",
    },
  });
  expect(registration.status()).toBe(201);

  const project = await registration.json();
  for (const telemetry of [
    { timestamp: now.toISOString(), statusCode: 200, durationMs: 100 },
    {
      timestamp: new Date(now.getTime() - 2 * 24 * 60 * 60 * 1000).toISOString(),
      statusCode: 500,
      durationMs: 200,
    },
  ]) {
    const ingestion = await page.request.post(
      `${apiBaseUrl}/api/v1/ingestion/requests`,
      {
        headers: { "X-Ingestion-Key": project.ingestionKey },
        data: {
          ...telemetry,
          routeTemplate: "/orders/:id",
          environment: "production",
        },
      },
    );
    expect(ingestion.status()).toBe(202);
  }

  await showOnlyProject(page, project.id);
  await page.reload();
  await expect(page.getByText("Request volume")).toBeVisible();
  await expect(page.getByText("Request volume").locator("..")).toContainText("1");

  await page.getByLabel("Metrics time range").click();
  await page.getByRole("option", { name: "7 days" }).click();

  await expect(page.getByText("Request volume").locator("..")).toContainText("2");
  await expect(page.getByText("5xx error rate").locator("..")).toContainText("0.5");
});

test("overview_displays_no_data_for_an_empty_time_range", async ({ page }) => {
  const suffix = `empty-metrics-e2e-${Date.now()}`;

  await page.goto(`${webBaseUrl}/`);
  await page.getByLabel("Email").fill(process.env.PULSE_TEST_EMAIL ?? "owner@example.test");
  await page.getByLabel("Password").fill(process.env.PULSE_TEST_PASSWORD ?? "pulse-test-password");
  await page.getByRole("button", { name: "Sign in" }).click();
  await expect(page.getByRole("heading", { name: "Pulse overview" })).toBeVisible();

  const registration = await page.request.post(`${apiBaseUrl}/api/v1/projects`, {
    data: {
      name: `000 Empty ${suffix}`,
      slug: suffix,
      environment: "production",
      healthUrl: "https://kinetiq.example/health",
    },
  });
  expect(registration.status()).toBe(201);

  const project = await registration.json();
  const ingestion = await page.request.post(
    `${apiBaseUrl}/api/v1/ingestion/requests`,
    {
      headers: { "X-Ingestion-Key": project.ingestionKey },
      data: {
        timestamp: new Date(Date.now() - 2 * 24 * 60 * 60 * 1000).toISOString(),
        routeTemplate: "/orders/:id",
        statusCode: 200,
        durationMs: 100,
        environment: "production",
      },
    },
  );
  expect(ingestion.status()).toBe(202);

  await showOnlyProject(page, project.id);
  const metricsResponse = page.waitForResponse(
    (response) => response.url().includes("/metrics?range=24h"),
  );
  await page.reload();
  expect((await metricsResponse).status()).toBe(200);

  await expect(page.getByText("No telemetry for this time range.")).toBeVisible();
});
