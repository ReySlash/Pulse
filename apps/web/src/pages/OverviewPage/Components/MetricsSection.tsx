import { useProjectMetrics } from "../../../features/projects/hooks";

interface MetricsSectionProps {
  metricsRange: string;
  projectId?: string;
  setMetricsRange: (range: string) => void;
  onUnauthorized: () => void;
}

function MetricsSection(props: MetricsSectionProps) {
  const { metricsRange, setMetricsRange, onUnauthorized, projectId } = props;

  const metricsQuery = useProjectMetrics(projectId, metricsRange, {
    onUnauthorized,
  });
  const metrics = metricsQuery.data ?? null;
  return (
    <section
      aria-label="Request metrics"
      className="mt-10 rounded-2xl border border-border bg-card p-6"
    >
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
      {metricsQuery.isError ? (
        <p role="alert" className="mt-6 text-destructive">
          Service is temporarily unavailable.
        </p>
      ) : metrics && metrics.requestVolume > 0 ? (
        <div className="mt-6 grid gap-4 sm:grid-cols-3">
          <div className="rounded-xl border border-border p-4">
            <p className="text-sm text-muted-foreground">Request volume</p>
            <p className="mt-2 text-2xl font-semibold">
              {metrics.requestVolume}
            </p>
          </div>
          <div className="rounded-xl border border-border p-4">
            <p className="text-sm text-muted-foreground">5xx error rate</p>
            <p className="mt-2 text-2xl font-semibold">{metrics.errorRate}</p>
          </div>
          <div className="rounded-xl border border-border p-4">
            <p className="text-sm text-muted-foreground">p95 duration</p>
            <p className="mt-2 text-2xl font-semibold">
              {metrics.p95Duration} ms
            </p>
          </div>
        </div>
      ) : (
        <p className="mt-6 text-muted-foreground">
          No telemetry for this time range.
        </p>
      )}
    </section>
  );
}

export default MetricsSection;
