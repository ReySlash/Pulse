import { useProjectExceptionGroups } from "../../../features/projects/hooks";

interface ExceptionGroupsSectionProps {
  projectId?: string;
  onUnauthorized: () => void;
}

function ExceptionGroupsSection(props: ExceptionGroupsSectionProps) {
  const { projectId, onUnauthorized } = props;
  const exceptionGroupsQuery = useProjectExceptionGroups(projectId, {
    onUnauthorized,
  });
  const exceptionGroups = exceptionGroupsQuery.data ?? [];
  return (
    <section
      aria-label="Exception groups"
      className="mt-10 rounded-2xl border border-border bg-card p-6"
    >
      <h2 className="text-lg font-semibold">Exception groups</h2>
      {exceptionGroupsQuery.isError ? (
        <p role="alert" className="mt-6 text-destructive">
          Service is temporarily unavailable.
        </p>
      ) : exceptionGroups.length > 0 ? (
        <ul className="mt-6 space-y-4">
          {exceptionGroups.map((group) => (
            <li className="rounded-xl border border-border p-4" key={group.id}>
              <div className="flex items-start justify-between gap-4">
                <div>
                  <p className="font-medium">{group.type}</p>
                  <p className="mt-1 text-sm text-muted-foreground">
                    {group.message}
                  </p>
                  <p className="mt-2 font-mono text-xs text-muted-foreground">
                    {group.route}
                  </p>
                </div>
                <span className="text-sm text-muted-foreground">
                  {group.count}
                </span>
              </div>
            </li>
          ))}
        </ul>
      ) : (
        <p className="mt-6 text-muted-foreground">
          No exception groups recorded.
        </p>
      )}
    </section>
  );
}

export default ExceptionGroupsSection;
