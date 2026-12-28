export type Project = {
  id: string;
  name: string;
  slug: string;
  environment: string;
  healthUrl: string;
};

export type RegisteredProject = Project & {
  ingestionKey: string;
};

export type RegisterProjectInput = {
  projectName: string;
  projectSlug: string;
  healthUrl: string;
};

export type MetricsRange = "24h" | "7d" | "30d";

export type ProjectMetrics = {
  requestVolume: number;
  errorRate: number;
  p95Duration: number;
};

export type ProjectAvailability = {
  status: "unknown" | "available" | "unavailable";
  incidents: Array<{
    startedAt: string;
    resolvedAt: string | null;
  }>;
};

export type ProjectExceptionGroup = {
  id: string;
  type: string;
  message: string;
  route: string;
  count: number;
};
