export const queryKeys = {
  auth: {
    session: ["auth", "session"] as const,
  },
  projects: {
    all: ["projects"] as const,
    metrics: (projectId: string, range: string) =>
      ["projects", projectId, "metrics", range] as const,
    availability: (projectId: string) =>
      ["projects", projectId, "availability"] as const,
    exceptions: (projectId: string) =>
      ["projects", projectId, "exceptions"] as const,
  },
} as const;
