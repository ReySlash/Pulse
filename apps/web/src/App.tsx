import { lazy, Suspense } from "react";
import { useQueryClient } from "@tanstack/react-query";
import {
  BrowserRouter,
  Navigate,
  Route,
  Routes,
} from "react-router-dom";
import { AppShell } from "./components/layout/AppShell";
import {
  SessionStatus,
  SessionUnavailable,
} from "./features/auth/components/SessionBoundary";
import { useSession } from "./features/auth/hooks";
import { queryKeys } from "./lib/queryKeys";

const LoginPage = lazy(() =>
  import("./pages/LoginPage").then(({ LoginPage }) => ({ default: LoginPage })),
);
const OverviewPage = lazy(() =>
  import("./pages/OverviewPage/OverviewPage").then(({ OverviewPage }) => ({
    default: OverviewPage,
  })),
);
const ProjectDetailPage = lazy(() =>
  import("./pages/ProjectDetailPage").then(({ ProjectDetailPage }) => ({
    default: ProjectDetailPage,
  })),
);
const ProjectsPage = lazy(() =>
  import("./pages/ProjectsPage").then(({ ProjectsPage }) => ({
    default: ProjectsPage,
  })),
);

function App() {
  const sessionQuery = useSession();
  const queryClient = useQueryClient();

  function retrySession() {
    void sessionQuery.refetch();
  }

  function handleSignedIn() {
    void queryClient.invalidateQueries({ queryKey: queryKeys.auth.session });
  }

  return (
    <Suspense
      fallback={
        <div className="grid min-h-svh place-items-center bg-background text-muted-foreground">
          Loading...
        </div>
      }
    >
      <BrowserRouter>
        {sessionQuery.isPending ? (
          <SessionStatus message="Checking your session..." />
        ) : sessionQuery.isError ? (
          <SessionUnavailable onRetry={retrySession} />
        ) : (
          <AppRoutes
            authenticated={Boolean(sessionQuery.data)}
            onSignedIn={handleSignedIn}
          />
        )}
      </BrowserRouter>
    </Suspense>
  );
}

type AppRoutesProps = {
  authenticated: boolean;
  onSignedIn: () => void;
};

function AppRoutes({ authenticated, onSignedIn }: AppRoutesProps) {
  return (
    <Routes>
      <Route
        path="/sign-in"
        element={
          authenticated ? (
            <Navigate to="/overview" replace />
          ) : (
            <LoginPage onSignedIn={onSignedIn} />
          )
        }
      />
      <Route
        element={
          authenticated ? <AppShell /> : <Navigate to="/sign-in" replace />
        }
      >
        <Route
          path="/"
          element={<OverviewPage />}
        />
        <Route
          path="/overview"
          element={<OverviewPage />}
        />
        <Route
          path="/projects"
          element={<ProjectsPage />}
        />
        <Route path="/projects/:projectId" element={<ProjectDetailPage />} />
        <Route path="*" element={<Navigate to="/overview" replace />} />
      </Route>
    </Routes>
  );
}

export default App;
