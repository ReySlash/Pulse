import { expect, test } from "@playwright/test";

test("valid_owner_credentials_show_private_overview", async ({ page }) => {
  await page.goto("http://127.0.0.1:5173/");

  await page.getByLabel("Email").fill(process.env.PULSE_TEST_EMAIL ?? "owner@example.test");
  await page.getByLabel("Password").fill(process.env.PULSE_TEST_PASSWORD ?? "pulse-test-password");
  await page.getByRole("button", { name: "Sign in" }).click();

  await expect(page.getByRole("heading", { name: "Pulse overview" })).toBeVisible();
});

test("authenticated_session_is_restored_after_page_reload", async ({ page }) => {
  await page.goto("http://127.0.0.1:5173/");

  await page.getByLabel("Email").fill(process.env.PULSE_TEST_EMAIL ?? "owner@example.test");
  await page.getByLabel("Password").fill(process.env.PULSE_TEST_PASSWORD ?? "pulse-test-password");
  await page.getByRole("button", { name: "Sign in" }).click();
  await expect(page.getByRole("heading", { name: "Pulse overview" })).toBeVisible();

  await page.reload();

  await expect(page.getByRole("heading", { name: "Pulse overview" })).toBeVisible();
});

test("unauthenticated_access_shows_sign_in", async ({ page }) => {
  await page.goto("http://127.0.0.1:5173/");

  await expect(page.getByRole("button", { name: "Sign in" })).toBeVisible();
  await expect(page.getByRole("heading", { name: "Pulse overview" })).not.toBeVisible();
});

test("unauthenticated_request_to_projects_is_rejected", async ({ request }) => {
  const response = await request.get("http://127.0.0.1:8080/api/v1/projects");

  expect(response.status()).toBe(401);
});

test("authenticated_session_can_load_private_projects", async ({ request }) => {
  const login = await request.post(
    "http://127.0.0.1:8080/api/v1/auth/login?useCookies=true",
    {
      data: {
        email: process.env.PULSE_TEST_EMAIL ?? "owner@example.test",
        password: process.env.PULSE_TEST_PASSWORD ?? "pulse-test-password",
      },
    },
  );

  expect(login.ok()).toBeTruthy();

  const overview = await request.get("http://127.0.0.1:8080/api/v1/projects");

  expect(overview.status()).toBe(200);
});

test("overview_empty_state_links_to_projects", async ({ page }) => {
  await page.route("**/api/v1/projects", async (route) => {
    await route.fulfill({
      status: 200,
      contentType: "application/json",
      body: JSON.stringify({ projects: [] }),
    });
  });
  await page.goto("http://127.0.0.1:5173/");

  await page.getByLabel("Email").fill(process.env.PULSE_TEST_EMAIL ?? "owner@example.test");
  await page.getByLabel("Password").fill(process.env.PULSE_TEST_PASSWORD ?? "pulse-test-password");
  await page.getByRole("button", { name: "Sign in" }).click();
  await expect(page.getByRole("heading", { name: "Pulse overview" })).toBeVisible();

  await expect(page.getByText("No projects yet", { exact: true })).toBeVisible();
  await expect(
    page.getByRole("link", { name: "Go to projects" }),
  ).toHaveAttribute("href", "/projects");
});

test("invalid_credentials_remain_unauthenticated", async ({ page }) => {
  await page.goto("http://127.0.0.1:5173/");

  await page.getByLabel("Email").fill("invalid@example.test");
  await page.getByLabel("Password").fill("wrong-password");
  await page.getByRole("button", { name: "Sign in" }).click();

  await expect(page.getByRole("heading", { name: "Pulse overview" })).not.toBeVisible();
  await expect(page.getByRole("button", { name: "Sign in" })).toBeVisible();
});

test("invalid_credentials_show_login_error", async ({ page }) => {
  await page.goto("http://127.0.0.1:5173/");

  await page.getByLabel("Email").fill("invalid@example.test");
  await page.getByLabel("Password").fill("wrong-password");
  await page.getByRole("button", { name: "Sign in" }).click();

  await expect(page.getByText("Invalid email or password.")).toBeVisible();
});

test("server_error_shows_service_unavailable", async ({ page }) => {
  await page.route("**/api/v1/auth/login?useCookies=true", async (route) => {
    await route.fulfill({ status: 503 });
  });

  await page.goto("http://127.0.0.1:5173/");
  await page.getByLabel("Email").fill("owner@example.test");
  await page.getByLabel("Password").fill("pulse-test-password");
  await page.getByRole("button", { name: "Sign in" }).click();

  await expect(page.getByText("Service is temporarily unavailable.")).toBeVisible();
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
