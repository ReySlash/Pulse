import { expect, test } from "@playwright/test";
import { webBaseUrl } from "./config";

test("project_detail_displays_current_availability_and_incident_history", async ({
  page,
}) => {
  const projectId = "project-availability-e2e";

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

  await page.route(`**/api/v1/projects/${projectId}/metrics?range=24h`, async (route) => {
    await route.fulfill({
      status: 200,
      contentType: "application/json",
      body: JSON.stringify({ requestVolume: 0, errorRate: 0, p95Duration: 0 }),
    });
  });

  await page.route(`**/api/v1/projects/${projectId}/availability`, async (route) => {
    await route.fulfill({
      status: 200,
      contentType: "application/json",
      body: JSON.stringify({
        status: "available",
        incidents: [
          {
            startedAt: "2026-12-20T10:00:00Z",
            resolvedAt: "2026-12-20T10:15:00Z",
          },
        ],
      }),
    });
  });

  await page.route(`**/api/v1/projects/${projectId}/exceptions`, async (route) => {
    await route.fulfill({
      status: 200,
      contentType: "application/json",
      body: JSON.stringify({ groups: [] }),
    });
  });

  await page.goto(`${webBaseUrl}/sign-in`);
  await page.getByLabel("Email").fill(process.env.PULSE_TEST_EMAIL ?? "owner@example.test");
  await page.getByLabel("Password").fill(process.env.PULSE_TEST_PASSWORD ?? "pulse-test-password");
  await page.getByRole("button", { name: "Sign in" }).click();
  await expect(page.getByRole("heading", { name: "Pulse overview" })).toBeVisible();
  await page.goto(`${webBaseUrl}/`);

  await expect(page.getByRole("heading", { name: "Pulse overview" })).toBeVisible();
  await expect(page.getByText("Availability")).toBeVisible();
  await expect(page.getByText("Available")).toBeVisible();
  await expect(page.getByText("Incident history")).toBeVisible();
  await expect(page.getByText("Dec 20, 2026")).toHaveCount(2);
});
