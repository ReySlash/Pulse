import { useProjectMetrics } from "../../../features/projects/hooks";
import { Alert, AlertAction, AlertDescription, AlertTitle } from "../../../../components/ui/alert";
import { Button } from "../../../../components/ui/button";
import {
  Empty,
  EmptyDescription,
  EmptyHeader,
  EmptyTitle,
} from "../../../../components/ui/empty";
import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "../../../../components/ui/select";
import { Skeleton } from "../../../../components/ui/skeleton";
import type { MetricsRange } from "../../../features/projects/types";

interface MetricsSectionProps {
  metricsRange: MetricsRange;
  projectId?: string;
  onRangeChange: (range: MetricsRange) => void;
}

function MetricsSection(props: MetricsSectionProps) {
  const { metricsRange, onRangeChange, projectId } = props;

  const metricsQuery = useProjectMetrics(projectId, metricsRange);
  const metrics = metricsQuery.data ?? null;
  return (
    <section
      aria-label="Request metrics"
      className="mt-10 rounded-2xl border border-border bg-card p-6"
    >
      <div className="flex items-center justify-between gap-4">
        <h2 className="text-lg font-semibold">Request metrics</h2>
        <div className="flex items-center gap-2 text-sm text-muted-foreground">
          <label htmlFor="metrics-time-range">Time range</label>
          <Select
            value={metricsRange}
            onValueChange={(value) => onRangeChange(value as MetricsRange)}
          >
            <SelectTrigger id="metrics-time-range" aria-label="Metrics time range">
              <SelectValue />
            </SelectTrigger>
            <SelectContent>
              <SelectGroup>
                <SelectItem value="24h">24 hours</SelectItem>
                <SelectItem value="7d">7 days</SelectItem>
                <SelectItem value="30d">30 days</SelectItem>
              </SelectGroup>
            </SelectContent>
          </Select>
        </div>
      </div>
      {metricsQuery.isPending ? (
        <div className="mt-6 grid gap-4 sm:grid-cols-3" role="status" aria-label="Loading request metrics">
          {Array.from({ length: 3 }, (_, index) => (
            <Skeleton className="h-24" key={index} />
          ))}
        </div>
      ) : metricsQuery.isError ? (
        <Alert className="mt-6" variant="destructive">
          <AlertTitle>Request metrics could not be loaded</AlertTitle>
          <AlertDescription>Service is temporarily unavailable.</AlertDescription>
          <AlertAction>
            <Button type="button" variant="outline" size="sm" onClick={() => void metricsQuery.refetch()}>
              Try again
            </Button>
          </AlertAction>
        </Alert>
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
        <Empty className="mt-6 min-h-32">
          <EmptyHeader>
            <EmptyTitle>No telemetry for this time range.</EmptyTitle>
            <EmptyDescription>Try another time range to inspect request activity.</EmptyDescription>
          </EmptyHeader>
        </Empty>
      )}
    </section>
  );
}

export default MetricsSection;
