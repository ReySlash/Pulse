import { useEffect, useState } from "react";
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

export function OverviewPage() {
  const [projects, setProjects] = useState<Project[]>([]);
  const [registrationOpen, setRegistrationOpen] = useState(false);
  const [registeredProject, setRegisteredProject] =
    useState<RegisteredProject | null>(null);
  const [successOpen, setSuccessOpen] = useState(false);
  const [metricsRange, setMetricsRange] = useState("24h");
  const [metrics, setMetrics] = useState<ProjectMetrics | null>(null);

  useEffect(() => {
    fetch("http://127.0.0.1:8080/api/v1/projects", {
      credentials: "include",
    })
      .then(async (response) => {
        if (!response.ok) {
          return;
        }

        const result = await response.json();
        setProjects(result.projects ?? []);
      })
      .catch(() => setProjects([]));
  }, []);

  useEffect(() => {
    const project = projects[0];

    if (!project) {
      return;
    }

    fetch(
      `http://127.0.0.1:8080/api/v1/projects/${project.id}/metrics?range=${metricsRange}`,
      { credentials: "include" },
    )
      .then(async (response) => {
        if (!response.ok) {
          setMetrics(null);
          return;
        }

        setMetrics(await response.json());
      })
      .catch(() => setMetrics(null));
  }, [metricsRange, projects]);

  function handleRegistered(project: RegisteredProject) {
    setRegisteredProject(project);
    setProjects((currentProjects) => [project, ...currentProjects]);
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
            <ProjectRegistrationForm onRegistered={handleRegistered} />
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
        <section aria-label="Request metrics" className="mt-10 rounded-2xl border border-border bg-card p-6">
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
          {metrics && metrics.requestVolume > 0 ? (
            <div className="mt-6 grid gap-4 sm:grid-cols-3">
              <div className="rounded-xl border border-border p-4">
                <p className="text-sm text-muted-foreground">Request volume</p>
                <p className="mt-2 text-2xl font-semibold">{metrics.requestVolume}</p>
              </div>
              <div className="rounded-xl border border-border p-4">
                <p className="text-sm text-muted-foreground">5xx error rate</p>
                <p className="mt-2 text-2xl font-semibold">{metrics.errorRate}</p>
              </div>
              <div className="rounded-xl border border-border p-4">
                <p className="text-sm text-muted-foreground">p95 duration</p>
                <p className="mt-2 text-2xl font-semibold">{metrics.p95Duration} ms</p>
              </div>
            </div>
          ) : (
            <p className="mt-6 text-muted-foreground">No telemetry for this time range.</p>
          )}
        </section>
        <section className="mt-10 grid gap-4">
          {projects.map((project) => (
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
