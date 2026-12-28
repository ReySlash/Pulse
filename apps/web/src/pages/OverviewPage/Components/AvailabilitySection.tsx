import { useProjectAvailability } from "../../../features/projects/hooks";
import { Alert, AlertAction, AlertDescription, AlertTitle } from "../../../../components/ui/alert";
import { Button } from "../../../../components/ui/button";
import { Empty, EmptyDescription, EmptyHeader, EmptyTitle } from "../../../../components/ui/empty";
import { Skeleton } from "../../../../components/ui/skeleton";

interface AvailabilitySectionProps {
  projectId?: string;
}

function AvailabilitySection(props: AvailabilitySectionProps) {
  const { projectId } = props;
  const availabilityQuery = useProjectAvailability(projectId);
  const availability = availabilityQuery.data ?? null;

  return (
    <section
      aria-label="Availability"
      className="mt-10 rounded-2xl border border-border bg-card p-6"
    >
      <h2 className="text-lg font-semibold">Availability</h2>
      {availabilityQuery.isPending ? (
        <div className="mt-6 flex flex-col gap-3" role="status" aria-label="Loading availability">
          <Skeleton className="h-7 w-28" />
          <Skeleton className="h-4 w-40" />
          <Skeleton className="h-16 w-full" />
        </div>
      ) : availabilityQuery.isError ? (
        <Alert className="mt-6" variant="destructive">
          <AlertTitle>Availability could not be loaded</AlertTitle>
          <AlertDescription>Service is temporarily unavailable.</AlertDescription>
          <AlertAction>
            <Button type="button" variant="outline" size="sm" onClick={() => void availabilityQuery.refetch()}>
              Try again
            </Button>
          </AlertAction>
        </Alert>
      ) : availability ? (
        <>
          <p className="mt-4 font-medium capitalize">{availability.status}</p>
          <h3 className="mt-6 text-sm font-semibold">Incident history</h3>
          {availability.incidents.length > 0 ? (
            <ul className="mt-3 flex flex-col gap-2 text-sm text-muted-foreground">
              {availability.incidents.map((incident) => (
                <li key={`${incident.startedAt}-${incident.resolvedAt}`}>
                  <span>
                    {new Date(incident.startedAt).toLocaleDateString("en-US", {
                      month: "short",
                      day: "numeric",
                      year: "numeric",
                    })}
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
            <Empty className="mt-3 min-h-24">
              <EmptyHeader>
                <EmptyTitle>No incidents recorded.</EmptyTitle>
                <EmptyDescription>Availability has no recorded incidents for this project.</EmptyDescription>
              </EmptyHeader>
            </Empty>
          )}
        </>
      ) : null}
    </section>
  );
}

export default AvailabilitySection;
