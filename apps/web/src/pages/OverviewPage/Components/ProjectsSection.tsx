import type { UseQueryResult } from "@tanstack/react-query";
import type { Project } from "../../../features/projects/types";

interface ProjectsSectionProps {
  projectsQuery: UseQueryResult<Project[], Error>;
}

function ProjectsSection({ projectsQuery }: ProjectsSectionProps) {
  const { isPending, isError } = projectsQuery;
  const projects = projectsQuery.data ?? [];
  return (
    <section className="mt-10 grid gap-4">
      {isPending && (
        <p role="status" className="text-muted-foreground">
          Loading projects...
        </p>
      )}
      {isError && (
        <p role="alert" className="text-destructive">
          Service is temporarily unavailable.
        </p>
      )}
      {!isPending &&
        !isError &&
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
  );
}

export default ProjectsSection;
