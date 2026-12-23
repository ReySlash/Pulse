import { expect, test } from "@playwright/test";

test("owner_can_register_kinetiq_from_projects", async ({ page }) => {
  const slug = `kinetiq-e2e-${Date.now()}`;

  await page.goto("http://127.0.0.1:5173/projects");

  await page.getByLabel("Email").fill(process.env.PULSE_TEST_EMAIL ?? "owner@example.test");
  await page.getByLabel("Password").fill(process.env.PULSE_TEST_PASSWORD ?? "pulse-test-password");
  await page.getByRole("button", { name: "Sign in" }).click();
  await expect(page.getByRole("heading", { name: "Pulse overview" })).toBeVisible();
  await page.goto("http://127.0.0.1:5173/projects");

  await page.getByRole("button", { name: "Add new project" }).click();
  await expect(page.getByRole("dialog")).toBeVisible();

  await page.getByLabel("Project name").fill("Kinetiq");
  await page.getByLabel("Slug (optional)").fill(slug);
  await page.getByLabel("Health URL").fill("https://kinetiq.example/health");
  await page.getByRole("button", { name: "Register project" }).click();

  await expect(
    page.getByRole("dialog", { name: "Add new project" }),
  ).not.toBeVisible();
  await expect(
    page.getByRole("dialog", { name: "Project registered" }),
  ).toBeVisible();
  await expect(page.getByText("Kinetiq", { exact: true }).first()).toBeVisible();
  await expect(page.getByText("Ingestion Key", { exact: true })).toBeVisible();

  await page.getByRole("button", { name: "OK" }).click();
  await expect(
    page.getByRole("dialog", { name: "Project registered" }),
  ).not.toBeVisible();

  await page.reload();

  await expect(page.getByText("Kinetiq", { exact: true }).first()).toBeVisible();
});

test("cancel_closes_project_registration_modal", async ({ page }) => {
  await page.goto("http://127.0.0.1:5173/projects");

  await page.getByLabel("Email").fill(process.env.PULSE_TEST_EMAIL ?? "owner@example.test");
  await page.getByLabel("Password").fill(process.env.PULSE_TEST_PASSWORD ?? "pulse-test-password");
  await page.getByRole("button", { name: "Sign in" }).click();
  await expect(page.getByRole("heading", { name: "Pulse overview" })).toBeVisible();
  await page.goto("http://127.0.0.1:5173/projects");

  await page.getByRole("button", { name: "Add new project" }).click();
  await expect(page.getByRole("dialog")).toBeVisible();

  await page.getByRole("button", { name: "Cancel" }).click();

  await expect(page.getByRole("dialog")).not.toBeVisible();
});

test("close_icon_closes_project_registration_modal", async ({ page }) => {
  await page.goto("http://127.0.0.1:5173/projects");

  await page.getByLabel("Email").fill(process.env.PULSE_TEST_EMAIL ?? "owner@example.test");
  await page.getByLabel("Password").fill(process.env.PULSE_TEST_PASSWORD ?? "pulse-test-password");
  await page.getByRole("button", { name: "Sign in" }).click();
  await expect(page.getByRole("heading", { name: "Pulse overview" })).toBeVisible();
  await page.goto("http://127.0.0.1:5173/projects");

  await page.getByRole("button", { name: "Add new project" }).click();
  await expect(page.getByRole("dialog", { name: "Add new project" })).toBeVisible();

  await page.getByRole("button", { name: "Close" }).click();

  await expect(page.getByRole("dialog", { name: "Add new project" })).not.toBeVisible();
});

test("cancel_clears_project_registration_form_when_reopened", async ({ page }) => {
  await page.goto("http://127.0.0.1:5173/projects");

  await page.getByLabel("Email").fill(process.env.PULSE_TEST_EMAIL ?? "owner@example.test");
  await page.getByLabel("Password").fill(process.env.PULSE_TEST_PASSWORD ?? "pulse-test-password");
  await page.getByRole("button", { name: "Sign in" }).click();
  await expect(page.getByRole("heading", { name: "Pulse overview" })).toBeVisible();
  await page.goto("http://127.0.0.1:5173/projects");

  await page.getByRole("button", { name: "Add new project" }).click();
  await page.getByLabel("Project name").fill("Temporary project");
  await page.getByLabel("Slug (optional)").fill("temporary-project");
  await page.getByLabel("Health URL").fill("https://temporary.example/health");

  await page.getByRole("button", { name: "Cancel" }).click();
  await page.getByRole("button", { name: "Add new project" }).click();

  await expect(page.getByLabel("Project name")).toHaveValue("");
  await expect(page.getByLabel("Slug (optional)")).toHaveValue("");
  await expect(page.getByLabel("Health URL")).toHaveValue("");
});

test("duplicate_slug_shows_registration_error", async ({ page }) => {
  await page.goto("http://127.0.0.1:5173/projects");

  await page.getByLabel("Email").fill(process.env.PULSE_TEST_EMAIL ?? "owner@example.test");
  await page.getByLabel("Password").fill(process.env.PULSE_TEST_PASSWORD ?? "pulse-test-password");
  await page.getByRole("button", { name: "Sign in" }).click();
  await expect(page.getByRole("heading", { name: "Pulse overview" })).toBeVisible();
  await page.goto("http://127.0.0.1:5173/projects");
  await page.getByRole("button", { name: "Add new project" }).click();

  await page.getByLabel("Project name").fill("Another project");
  await page.getByLabel("Slug (optional)").fill("kinetiq");
  await page.getByLabel("Health URL").fill("https://another.example/health");
  await page.getByRole("button", { name: "Register project" }).click();

  await expect(page.getByRole("alert")).toHaveText(
    "A project with this slug already exists.",
  );
  await expect(page.getByRole("dialog", { name: "Add new project" })).toBeVisible();
});

test("invalid_slug_shows_registration_error", async ({ page }) => {
  await page.goto("http://127.0.0.1:5173/projects");

  await page.getByLabel("Email").fill(process.env.PULSE_TEST_EMAIL ?? "owner@example.test");
  await page.getByLabel("Password").fill(process.env.PULSE_TEST_PASSWORD ?? "pulse-test-password");
  await page.getByRole("button", { name: "Sign in" }).click();
  await expect(page.getByRole("heading", { name: "Pulse overview" })).toBeVisible();
  await page.goto("http://127.0.0.1:5173/projects");
  await page.getByRole("button", { name: "Add new project" }).click();

  await page.getByLabel("Project name").fill("Another project");
  await page.getByLabel("Slug (optional)").fill("Invalid Slug");
  await page.getByLabel("Health URL").fill("https://another.example/health");
  await page.getByRole("button", { name: "Register project" }).click();

  await expect(page.getByRole("alert")).toHaveText(
    "Please check the project details.",
  );
  await expect(page.getByRole("dialog", { name: "Add new project" })).toBeVisible();
});
