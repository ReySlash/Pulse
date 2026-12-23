import { useQuery } from "@tanstack/react-query";
import { ApiError, requestJson } from "../../lib/api";
import { queryKeys } from "../../lib/queryKeys";

type SessionResponse = {
  authenticated: true;
};

export function useSession() {
  return useQuery({
    queryKey: queryKeys.auth.session,
    queryFn: async (): Promise<SessionResponse | null> => {
      try {
        return await requestJson<SessionResponse>("/api/v1/auth/session");
      } catch (error) {
        if (error instanceof ApiError && error.status === 401) {
          return null;
        }

        throw error;
      }
    },
    retry: false,
  });
}
