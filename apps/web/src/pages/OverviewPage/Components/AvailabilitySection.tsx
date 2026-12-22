import { useProjectAvailability } from "../../../features/projects/hooks";

interface AvailabilitySectionProps {
  onUnauthorized: () => void;
  projectId?: string;
}

function AvailabilitySection(props: AvailabilitySectionProps) {
  const { onUnauthorized, projectId } = props;
  const availabilityQuery = useProjectAvailability(projectId, {
    onUnauthorized,
  });
  const availability = availabilityQuery.data ?? null;

  return (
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
          <p className="mt-4 font-medium capitalize">{availability.status}</p>
          <h3 className="mt-6 text-sm font-semibold">Incident history</h3>
          {availability.incidents.length > 0 ? (
            <ul className="mt-3 space-y-2 text-sm text-muted-foreground">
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
            <p className="mt-3 text-sm text-muted-foreground">
              No incidents recorded.
            </p>
          )}
        </>
      ) : null}
    </section>
  );
}

export default AvailabilitySection;
