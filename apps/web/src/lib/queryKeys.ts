export const queryKeys = {
  auth: {
    session: ["auth", "session"] as const,
  },
  projects: {
    all: ["projects"] as const,
    metrics: (projectId: string, range: "24h" | "7d" | "30d") =>
      ["projects", projectId, "metrics", range] as const,
    availability: (projectId: string) =>
      ["projects", projectId, "availability"] as const,
    exceptions: (projectId: string) =>
      ["projects", projectId, "exceptions"] as const,
  },
} as const;
