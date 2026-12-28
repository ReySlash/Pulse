import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { ApiError, requestJson } from "../../lib/api";
import { queryKeys } from "../../lib/queryKeys";
import type {
  Project,
  ProjectAvailability,
  ProjectExceptionGroup,
  ProjectMetrics,
  RegisterProjectInput,
  RegisteredProject,
  MetricsRange,
} from "./types";

export function useProjects() {
  return useQuery({
    queryKey: queryKeys.projects.all,
    queryFn: async () => {
      const result = await requestJson<{ projects?: Project[] }>(
        "/api/v1/projects",
      );
      return result.projects ?? [];
    },
    retry: false,
  });
}

export function useProjectMetrics(
  projectId: string | undefined,
  range: MetricsRange,
) {
  return useQuery({
    queryKey: projectId
      ? queryKeys.projects.metrics(projectId, range)
      : ["projects", "metrics", "disabled"],
    queryFn: () =>
      requestJson<ProjectMetrics>(
        `/api/v1/projects/${projectId}/metrics?range=${range}`,
      ),
    enabled: Boolean(projectId),
    retry: false,
  });
}

export function useProjectAvailability(
  projectId: string | undefined,
) {
  return useQuery({
    queryKey: projectId
      ? queryKeys.projects.availability(projectId)
      : ["projects", "availability", "disabled"],
    queryFn: () =>
      requestJson<ProjectAvailability>(
        `/api/v1/projects/${projectId}/availability`,
      ),
    enabled: Boolean(projectId),
    retry: false,
  });
}

export function useProjectExceptionGroups(
  projectId: string | undefined,
) {
  return useQuery({
    queryKey: projectId
      ? queryKeys.projects.exceptions(projectId)
      : ["projects", "exceptions", "disabled"],
    queryFn: async () => {
      const result = await requestJson<{ groups?: ProjectExceptionGroup[] }>(
        `/api/v1/projects/${projectId}/exceptions`,
      );
      return result.groups ?? [];
    },
    enabled: Boolean(projectId),
    retry: false,
  });
}

type RegisterProjectOptions = {
  onRegistered?: (project: RegisteredProject) => void;
  onError?: (message: string) => void;
};

function registrationErrorMessage(error: unknown) {
  if (error instanceof ApiError && error.status === 409) {
    return "A project with this slug already exists.";
  }

  if (error instanceof ApiError && error.status < 500) {
    return "Please check the project details.";
  }

  return "Service is temporarily unavailable.";
}

export function useRegisterProject({
  onRegistered,
  onError,
}: RegisterProjectOptions) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (values: RegisterProjectInput) =>
      requestJson<RegisteredProject>("/api/v1/projects", {
        method: "POST",
        body: JSON.stringify({
          name: values.projectName,
          slug: values.projectSlug || undefined,
          environment: "production",
          healthUrl: values.healthUrl,
        }),
      }),
    onSuccess: (project) => {
      queryClient.setQueryData<Project[]>(
        queryKeys.projects.all,
        (currentProjects = []) => [project, ...currentProjects],
      );
      onRegistered?.(project);
    },
    onError: (error) => {
      onError?.(registrationErrorMessage(error));
    },
  });
}
