import { useState } from "react";
import { Link } from "react-router-dom";
import { Button } from "../../../components/ui/button";
import {
  Card,
  CardContent,
  CardHeader,
  CardTitle,
} from "../../../components/ui/card";
import { useProjects } from "../../features/projects/hooks";
import { Alert, AlertAction, AlertDescription, AlertTitle } from "../../../components/ui/alert";
import { Skeleton } from "../../../components/ui/skeleton";
import type { MetricsRange } from "../../features/projects/types";
import MetricsSection from "./Components/MetricsSection";
import AvailabilitySection from "./Components/AvailabilitySection";
import ExceptionGroupsSection from "./Components/ExceptionGroupsSection";

export function OverviewPage() {
  const [metricsRange, setMetricsRange] = useState<MetricsRange>("24h");

  const projectsQuery = useProjects();
  const projects = projectsQuery.data ?? [];
  const project = projects[0];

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
      {projectsQuery.isPending && (
        <div className="mt-10 flex flex-col gap-3" role="status" aria-label="Loading projects">
          <Skeleton className="h-5 w-32" />
          <Skeleton className="h-24 w-full max-w-2xl" />
        </div>
      )}
      {projectsQuery.isError && (
        <Alert className="mt-10 max-w-2xl" variant="destructive">
          <AlertTitle>Projects could not be loaded</AlertTitle>
          <AlertDescription>Service is temporarily unavailable.</AlertDescription>
          <AlertAction>
            <Button
              type="button"
              variant="outline"
              size="sm"
              onClick={() => void projectsQuery.refetch()}
            >
              Try again
            </Button>
          </AlertAction>
        </Alert>
      )}
      {!projectsQuery.isPending && !projectsQuery.isError && !project && (
        <Card className="mt-10 max-w-2xl">
          <CardHeader>
            <CardTitle>No projects yet</CardTitle>
          </CardHeader>
          <CardContent className="flex flex-col items-start gap-4 text-muted-foreground">
            <p>
              Register a production application to start monitoring its health,
              performance, and exceptions.
            </p>
            <Button render={<Link to="/projects" />}>Go to projects</Button>
          </CardContent>
        </Card>
      )}
      {project && (
        <>
          <MetricsSection
            metricsRange={metricsRange}
            onRangeChange={setMetricsRange}
            projectId={project.id}
          />
          <AvailabilitySection projectId={project.id} />
          <ExceptionGroupsSection projectId={project.id} />
        </>
      )}
    </main>
  );
}
