import { lazy, Suspense, useState } from "react";
import { BrowserRouter, Navigate, Route, Routes } from "react-router-dom";
import { AppShell } from "./components/layout/AppShell";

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
  const [signedIn, setSignedIn] = useState(true);

  return (
    <Suspense
      fallback={
        <div className="grid min-h-svh place-items-center bg-background text-muted-foreground">
          Loading...
        </div>
      }
    >
      {!signedIn ? (
        <LoginPage onSignedIn={() => setSignedIn(true)} />
      ) : (
        <BrowserRouter>
          <Routes>
            <Route element={<AppShell />}>
              <Route
                path="/"
                element={<OverviewPage onUnauthorized={() => setSignedIn(false)} />}
              />
              <Route
                path="/projects"
                element={
                  <ProjectsPage onUnauthorized={() => setSignedIn(false)} />
                }
              />
              <Route
                path="/projects/:projectId"
                element={<ProjectDetailPage />}
              />
              <Route path="*" element={<Navigate to="/" replace />} />
            </Route>
          </Routes>
        </BrowserRouter>
      )}
    </Suspense>
  );
}

export default App;
