import { useState } from "react";
import {
  ProjectRegistrationForm,
  type RegisteredProject,
} from "../../components/projects/ProjectRegistrationForm";
import { Button } from "../../../components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogClose,
  DialogHeader,
  DialogTitle,
} from "../../../components/ui/dialog";
import { useProjects } from "../../features/projects/hooks";
import MetricsSection from "./Components/MetricsSection";
import AvailabilitySection from "./Components/AvailabilitySection";
import ExceptionGroupsSection from "./Components/ExceptionGroupsSection";
import ProjectsSection from "./Components/ProjectsSection";

type OverviewPageProps = {
  onUnauthorized: () => void;
};

export function OverviewPage({ onUnauthorized }: OverviewPageProps) {
  const [registeredProject, setRegisteredProject] =
    useState<RegisteredProject | null>(null);
  const [successOpen, setSuccessOpen] = useState(false);
  const [metricsRange, setMetricsRange] = useState("24h");

  const projectsQuery = useProjects({ onUnauthorized });
  const projects = projectsQuery.data ?? [];
  const project = projects[0];

  function handleRegistered(project: RegisteredProject) {
    setRegisteredProject(project);
    setSuccessOpen(true);
  }

  return (
    <main className="mx-auto min-h-screen bg-background px-6 py-16 text-foreground">
      <p className="text-sm font-medium uppercase tracking-[0.3em] text-muted-foreground">
        Pulse
      </p>
      <h1 className="mt-4 text-4xl font-semibold tracking-tight sm:text-6xl">
        Pulse overview
      </h1>
      <p className="mt-6 max-w-2xl text-lg leading-8 text-muted-foreground">
        Your private operational workspace is ready. Projects and telemetry will
        appear here in the next milestones.
      </p>
      <ProjectRegistrationForm
        onRegistered={handleRegistered}
        onUnauthorized={onUnauthorized}
      />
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
                <dt className="text-sm text-muted-foreground">Ingestion Key</dt>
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
      <MetricsSection
        metricsRange={metricsRange}
        setMetricsRange={setMetricsRange}
        projectId={project?.id}
        onUnauthorized={onUnauthorized}
      />
      <AvailabilitySection
        projectId={project?.id}
        onUnauthorized={onUnauthorized}
      />
      <ExceptionGroupsSection
        projectId={project?.id}
        onUnauthorized={onUnauthorized}
      />
      <ProjectsSection projectsQuery={projectsQuery} />
    </main>
  );
}
