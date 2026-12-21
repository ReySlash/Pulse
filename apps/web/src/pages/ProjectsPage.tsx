import { Link } from "react-router-dom";
import { Card, CardContent, CardHeader, CardTitle } from "../../components/ui/card";
import { useProjects } from "../features/projects/hooks";

type ProjectsPageProps = {
  onUnauthorized: () => void;
};

export function ProjectsPage({ onUnauthorized }: ProjectsPageProps) {
  const projectsQuery = useProjects({ onUnauthorized });
  const projects = projectsQuery.data ?? [];

  return (
    <div className="mx-auto max-w-6xl px-6 py-10 lg:px-10">
      <header>
        <p className="text-sm text-muted-foreground">Workspace</p>
        <h1 className="mt-2 text-3xl font-semibold tracking-tight">Projects</h1>
        <p className="mt-3 max-w-xl text-muted-foreground">
          Choose a production application to inspect its health and request performance.
        </p>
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
      )}
    </div>
  );
}
