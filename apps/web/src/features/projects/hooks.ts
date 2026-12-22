import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { ApiError, requestJson } from "../../lib/api";
import type {
  Project,
  ProjectAvailability,
  ProjectExceptionGroup,
  ProjectMetrics,
  RegisterProjectInput,
  RegisteredProject,
} from "./types";

type QueryOptions = {
  onUnauthorized: () => void;
};

function handleUnauthorized(error: unknown, onUnauthorized: () => void) {
  if (error instanceof ApiError && error.status === 401) {
    onUnauthorized();
  }
}

export function useProjects({ onUnauthorized }: QueryOptions) {
  return useQuery({
    queryKey: ["projects"],
    queryFn: async () => {
      try {
        const result = await requestJson<{ projects?: Project[] }>(
          "/api/v1/projects",
        );
        return result.projects ?? [];
      } catch (error) {
        handleUnauthorized(error, onUnauthorized);
        throw error;
      }
    },
    retry: false,
  });
}

export function useProjectMetrics(
  projectId: string | undefined,
  range: string,
  { onUnauthorized }: QueryOptions,
) {
  return useQuery({
    queryKey: ["project-metrics", projectId, range],
    queryFn: async () => {
      try {
        return await requestJson<ProjectMetrics>(
          `/api/v1/projects/${projectId}/metrics?range=${range}`,
        );
      } catch (error) {
        handleUnauthorized(error, onUnauthorized);
        throw error;
      }
    },
    enabled: Boolean(projectId),
    retry: false,
  });
}

export function useProjectAvailability(
  projectId: string | undefined,
  { onUnauthorized }: QueryOptions,
) {
  return useQuery({
    queryKey: ["project-availability", projectId],
    queryFn: async () => {
      try {
        return await requestJson<ProjectAvailability>(
          `/api/v1/projects/${projectId}/availability`,
        );
      } catch (error) {
        handleUnauthorized(error, onUnauthorized);
        throw error;
      }
    },
    enabled: Boolean(projectId),
    retry: false,
  });
}

export function useProjectExceptionGroups(
  projectId: string | undefined,
  { onUnauthorized }: QueryOptions,
) {
  return useQuery({
    queryKey: ["project-exceptions", projectId],
    queryFn: async () => {
      try {
        const result = await requestJson<{ groups?: ProjectExceptionGroup[] }>(
          `/api/v1/projects/${projectId}/exceptions`,
        );
        return result.groups ?? [];
      } catch (error) {
        handleUnauthorized(error, onUnauthorized);
        throw error;
      }
    },
    enabled: Boolean(projectId),
    retry: false,
  });
}

type RegisterProjectOptions = {
  onUnauthorized: () => void;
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
  onUnauthorized,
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
        ["projects"],
        (currentProjects = []) => [project, ...currentProjects],
      );
      onRegistered?.(project);
    },
    onError: (error) => {
      if (error instanceof ApiError && error.status === 401) {
        onUnauthorized();
        return;
      }

      onError?.(registrationErrorMessage(error));
    },
  });
}
