import { useState } from "react";
import { useQuery, useQueryClient } from "@tanstack/react-query";
import {
  ProjectRegistrationForm,
  type RegisteredProject,
} from "../components/projects/ProjectRegistrationForm";
import { Button } from "../../components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogClose,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from "../../components/ui/dialog";
import { ApiError, requestJson } from "../lib/api";

type Project = {
  id: string;
  name: string;
  slug: string;
  environment: string;
  healthUrl: string;
};

type ProjectMetrics = {
  requestVolume: number;
  errorRate: number;
  p95Duration: number;
};

type ProjectAvailability = {
  status: "unknown" | "available" | "unavailable";
  incidents: Array<{
    startedAt: string;
    resolvedAt: string | null;
  }>;
};

type OverviewPageProps = {
  onUnauthorized: () => void;
};

export function OverviewPage({ onUnauthorized }: OverviewPageProps) {
  const [registrationOpen, setRegistrationOpen] = useState(false);
  const [registeredProject, setRegisteredProject] =
    useState<RegisteredProject | null>(null);
  const [successOpen, setSuccessOpen] = useState(false);
  const [metricsRange, setMetricsRange] = useState("24h");

  // Query client for cache invalidation
  const queryClient = useQueryClient();

  // Query for projects
  const projectsQuery = useQuery({
    queryKey: ["projects"],
    queryFn: async () => {
      try {
        const result = await requestJson<{ projects?: Project[] }>(
          "/api/v1/projects",
        );
        return result.projects ?? [];
      } catch (error) {
        if (error instanceof ApiError && error.status === 401) {
          onUnauthorized();
        }
        throw error;
      }
    },
    retry: false,
  });
  const projects = projectsQuery.data ?? [];
  const project = projects[0];

  // Query for project metrics
  const metricsQuery = useQuery({
    queryKey: ["project-metrics", project?.id, metricsRange],
    queryFn: async () => {
      try {
        return await requestJson<ProjectMetrics>(
          `/api/v1/projects/${project!.id}/metrics?range=${metricsRange}`,
        );
      } catch (error) {
        if (error instanceof ApiError && error.status === 401) {
          onUnauthorized();
        }
        throw error;
      }
    },
    enabled: Boolean(project),
    retry: false,
  });
  const metrics = metricsQuery.data ?? null;

  const availabilityQuery = useQuery({
    queryKey: ["project-availability", project?.id],
    queryFn: async () => {
      try {
        return await requestJson<ProjectAvailability>(
          `/api/v1/projects/${project!.id}/availability`,
        );
      } catch (error) {
        if (error instanceof ApiError && error.status === 401) {
          onUnauthorized();
        }
        throw error;
      }
    },
    enabled: Boolean(project),
    retry: false,
  });
  const availability = availabilityQuery.data ?? null;

  function handleRegistered(project: RegisteredProject) {
    setRegisteredProject(project);
    queryClient.setQueryData<Project[]>(
      ["projects"],
      (currentProjects = []) => [project, ...currentProjects],
    );
    setRegistrationOpen(false);
    setSuccessOpen(true);
  }

  return (
    <main className="min-h-screen bg-background px-6 py-16 text-foreground">
      <section className="mx-auto max-w-5xl">
        <p className="text-sm font-medium uppercase tracking-[0.3em] text-muted-foreground">
          Pulse
        </p>
        <h1 className="mt-4 text-4xl font-semibold tracking-tight sm:text-6xl">
          Pulse overview
        </h1>
        <p className="mt-6 max-w-2xl text-lg leading-8 text-muted-foreground">
          Your private operational workspace is ready. Projects and telemetry
          will appear here in the next milestones.
        </p>
        <Dialog open={registrationOpen} onOpenChange={setRegistrationOpen}>
          <DialogTrigger
            render={<Button type="button">Add new project</Button>}
          />
          <DialogContent>
            <DialogHeader>
              <DialogTitle>Add new project</DialogTitle>
              <DialogDescription>
                Add a production project for monitoring.
              </DialogDescription>
            </DialogHeader>
            <ProjectRegistrationForm
              onRegistered={handleRegistered}
              onUnauthorized={onUnauthorized}
            />
          </DialogContent>
        </Dialog>
        <Dialog open={successOpen} onOpenChange={setSuccessOpen}>
          <DialogContent className="gap-2">
            <DialogHeader>
              <DialogTitle>Project registered</DialogTitle>
              <DialogDescription>
                Save this ingestion key before closing this message.
              </DialogDescription>
            </DialogHeader>
            {registeredProject && (
              <dl className="space-y-3 rounded-lg border border-border bg-muted/30 p-4">
                <div>
                  <dt className="text-sm text-muted-foreground">Name</dt>
                  <dd className="mt-1 font-medium text-foreground">
                    {registeredProject.name}
                  </dd>
                </div>
                <div>
                  <dt className="text-sm text-muted-foreground">Slug</dt>
                  <dd className="mt-1 font-mono text-sm text-foreground">
                    {registeredProject.slug}
                  </dd>
                </div>
                <div>
                  <dt className="text-sm text-muted-foreground">
                    Ingestion Key
                  </dt>
                  <dd>
                    <code className="mt-1 block break-all font-mono text-xs text-foreground">
                      {registeredProject.ingestionKey}
                    </code>
                  </dd>
                </div>
              </dl>
            )}
            <div className="flex justify-center pt-0">
              <DialogClose render={<Button type="button" />}>OK</DialogClose>
            </div>
          </DialogContent>
        </Dialog>
        <section
          aria-label="Request metrics"
          className="mt-10 rounded-2xl border border-border bg-card p-6"
        >
          <div className="flex items-center justify-between gap-4">
            <h2 className="text-lg font-semibold">Request metrics</h2>
            <label className="flex items-center gap-2 text-sm text-muted-foreground">
              <span>Time range</span>
              <select
                aria-label="Metrics time range"
                className="rounded-md border border-border bg-background px-3 py-2 text-foreground"
                value={metricsRange}
                onChange={(event) => setMetricsRange(event.target.value)}
              >
                <option value="24h">24 hours</option>
                <option value="7d">7 days</option>
                <option value="30d">30 days</option>
              </select>
            </label>
          </div>
          {metricsQuery.isError ? (
            <p role="alert" className="mt-6 text-destructive">
              Service is temporarily unavailable.
            </p>
          ) : metrics && metrics.requestVolume > 0 ? (
            <div className="mt-6 grid gap-4 sm:grid-cols-3">
              <div className="rounded-xl border border-border p-4">
                <p className="text-sm text-muted-foreground">Request volume</p>
                <p className="mt-2 text-2xl font-semibold">
                  {metrics.requestVolume}
                </p>
              </div>
              <div className="rounded-xl border border-border p-4">
                <p className="text-sm text-muted-foreground">5xx error rate</p>
                <p className="mt-2 text-2xl font-semibold">
                  {metrics.errorRate}
                </p>
              </div>
              <div className="rounded-xl border border-border p-4">
                <p className="text-sm text-muted-foreground">p95 duration</p>
                <p className="mt-2 text-2xl font-semibold">
                  {metrics.p95Duration} ms
                </p>
              </div>
            </div>
          ) : (
            <p className="mt-6 text-muted-foreground">
              No telemetry for this time range.
            </p>
          )}
        </section>
        <section
          aria-label="Availability"
          className="mt-10 rounded-2xl border border-border bg-card p-6"
        >
          <h2 className="text-lg font-semibold">Availability</h2>
          {availabilityQuery.isError ? (
            <p role="alert" className="mt-6 text-destructive">
              Service is temporarily unavailable.
            </p>
          ) : availability ? (
            <>
              <p className="mt-4 font-medium capitalize">
                {availability.status}
              </p>
              <h3 className="mt-6 text-sm font-semibold">Incident history</h3>
              {availability.incidents.length > 0 ? (
                <ul className="mt-3 space-y-2 text-sm text-muted-foreground">
                  {availability.incidents.map((incident) => (
                    <li key={`${incident.startedAt}-${incident.resolvedAt}`}>
                      <span>
                        {new Date(incident.startedAt).toLocaleDateString(
                          "en-US",
                          { month: "short", day: "numeric", year: "numeric" },
                        )}
                      </span>
                      {incident.resolvedAt && (
                        <span className="ml-4">
                          {new Date(incident.resolvedAt).toLocaleDateString(
                            "en-US",
                            {
                              month: "short",
                              day: "numeric",
                              year: "numeric",
                            },
                          )}
                        </span>
                      )}
                    </li>
                  ))}
                </ul>
              ) : (
                <p className="mt-3 text-sm text-muted-foreground">
                  No incidents recorded.
                </p>
              )}
            </>
          ) : null}
        </section>
        <section className="mt-10 grid gap-4">
          {projectsQuery.isPending && (
            <p role="status" className="text-muted-foreground">
              Loading projects...
            </p>
          )}
          {projectsQuery.isError && (
            <p role="alert" className="text-destructive">
              Service is temporarily unavailable.
            </p>
          )}
          {!projectsQuery.isPending &&
            !projectsQuery.isError &&
            projects.map((project) => (
              <div
                className="rounded-2xl border border-border bg-card p-6"
                key={project.id}
              >
                <p className="font-medium text-foreground">{project.name}</p>
                <p className="mt-2 text-sm text-muted-foreground">
                  {project.slug} · {project.environment}
                </p>
              </div>
            ))}
        </section>
        <div className="mt-12 grid gap-4 sm:grid-cols-3">
          {[
            ["API", "Foundation ready"],
            ["Database", "PostgreSQL integrated"],
            ["Frontend", "Build pipeline ready"],
          ].map(([label, value]) => (
            <div
              className="rounded-2xl border border-border bg-card p-6"
              key={label}
            >
              <p className="text-sm text-muted-foreground">{label}</p>
              <p className="mt-3 font-medium text-foreground">{value}</p>
            </div>
          ))}
        </div>
      </section>
    </main>
  );
}
