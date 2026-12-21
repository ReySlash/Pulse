import { useState } from "react";
import { BrowserRouter, Navigate, Route, Routes } from "react-router-dom";
import { AppShell } from "./components/layout/AppShell";
import { LoginPage } from "./pages/LoginPage";
import { OverviewPage } from "./pages/OverviewPage";
import { ProjectDetailPage } from "./pages/ProjectDetailPage";
import { ProjectsPage } from "./pages/ProjectsPage";

function App() {
  const [signedIn, setSignedIn] = useState(true);

  if (!signedIn) {
    return <LoginPage onSignedIn={() => setSignedIn(true)} />;
  }

  return (
    <BrowserRouter>
      <Routes>
        <Route element={<AppShell />}>
          <Route
            path="/"
            element={<OverviewPage onUnauthorized={() => setSignedIn(false)} />}
          />
          <Route
            path="/projects"
            element={<ProjectsPage onUnauthorized={() => setSignedIn(false)} />}
          />
          <Route path="/projects/:projectId" element={<ProjectDetailPage />} />
          <Route path="*" element={<Navigate to="/" replace />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}

export default App;
