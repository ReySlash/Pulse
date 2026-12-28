import { useProjectExceptionGroups } from "../../../features/projects/hooks";
import { Alert, AlertAction, AlertDescription, AlertTitle } from "../../../../components/ui/alert";
import { Button } from "../../../../components/ui/button";
import { Empty, EmptyDescription, EmptyHeader, EmptyTitle } from "../../../../components/ui/empty";
import { Skeleton } from "../../../../components/ui/skeleton";

interface ExceptionGroupsSectionProps {
  projectId?: string;
}

function ExceptionGroupsSection(props: ExceptionGroupsSectionProps) {
  const { projectId } = props;
  const exceptionGroupsQuery = useProjectExceptionGroups(projectId);
  const exceptionGroups = exceptionGroupsQuery.data ?? [];
  return (
    <section
      aria-label="Exception groups"
      className="mt-10 rounded-2xl border border-border bg-card p-6"
    >
      <h2 className="text-lg font-semibold">Exception groups</h2>
      {exceptionGroupsQuery.isPending ? (
        <div className="mt-6 flex flex-col gap-3" role="status" aria-label="Loading exception groups">
          {Array.from({ length: 2 }, (_, index) => (
            <Skeleton className="h-24" key={index} />
          ))}
        </div>
      ) : exceptionGroupsQuery.isError ? (
        <Alert className="mt-6" variant="destructive">
          <AlertTitle>Exception groups could not be loaded</AlertTitle>
          <AlertDescription>Service is temporarily unavailable.</AlertDescription>
          <AlertAction>
            <Button type="button" variant="outline" size="sm" onClick={() => void exceptionGroupsQuery.refetch()}>
              Try again
            </Button>
          </AlertAction>
        </Alert>
      ) : exceptionGroups.length > 0 ? (
        <ul className="mt-6 flex flex-col gap-4">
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
        <Empty className="mt-6 min-h-32">
          <EmptyHeader>
            <EmptyTitle>No exception groups recorded.</EmptyTitle>
            <EmptyDescription>Exceptions will appear here when the project reports them.</EmptyDescription>
          </EmptyHeader>
        </Empty>
      )}
    </section>
  );
}

export default ExceptionGroupsSection;
