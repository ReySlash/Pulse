import { Link } from "react-router-dom";
import { useState } from "react";
import {
  ProjectRegistrationForm,
  type RegisteredProject,
} from "../components/projects/ProjectRegistrationForm";
import { Button } from "../../components/ui/button";
import {
  Card,
  CardContent,
  CardHeader,
  CardTitle,
} from "../../components/ui/card";
import {
  Dialog,
  DialogClose,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from "../../components/ui/dialog";
import { useProjects } from "../features/projects/hooks";

export function ProjectsPage() {
  const [registeredProject, setRegisteredProject] =
    useState<RegisteredProject | null>(null);
  const [successOpen, setSuccessOpen] = useState(false);
  const projectsQuery = useProjects();
  const projects = projectsQuery.data ?? [];

  function handleRegistered(project: RegisteredProject) {
    setRegisteredProject(project);
    setSuccessOpen(true);
  }

  return (
    <div className="mx-auto max-w-6xl px-6 py-10 lg:px-10">
      <header className="flex flex-col gap-4 sm:flex-row sm:items-end sm:justify-between">
        <div>
        <p className="text-sm text-muted-foreground">Workspace</p>
        <h1 className="mt-2 text-3xl font-semibold tracking-tight">Projects</h1>
        <p className="mt-3 max-w-xl text-muted-foreground">
          Choose a production application to inspect its health and request performance.
        </p>
        </div>
        <ProjectRegistrationForm onRegistered={handleRegistered} />
      </header>
      {projectsQuery.isPending && (
        <p role="status" className="mt-10 text-muted-foreground">
          Loading projects...
        </p>
      )}
      {projectsQuery.isError && (
        <p role="alert" className="mt-10 text-destructive">
          Service is temporarily unavailable.
        </p>
      )}
      {!projectsQuery.isPending && !projectsQuery.isError && (
        projects.length > 0 ? (
          <div className="mt-10 grid gap-4 md:grid-cols-2">
            {projects.map((project) => (
              <Link key={project.id} to={`/projects/${project.id}`}>
                <Card className="h-full transition-colors hover:bg-muted/40">
                  <CardHeader>
                    <CardTitle>{project.name}</CardTitle>
                  </CardHeader>
                  <CardContent className="text-sm text-muted-foreground">
                    {project.slug} · {project.environment}
                  </CardContent>
                </Card>
              </Link>
            ))}
          </div>
        ) : (
          <Card className="mt-10 max-w-2xl">
            <CardHeader>
              <CardTitle>No projects yet</CardTitle>
            </CardHeader>
            <CardContent className="text-muted-foreground">
              Register a production application to start monitoring it in Pulse.
            </CardContent>
          </Card>
        )
      )}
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
    </div>
  );
}
