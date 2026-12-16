import { useEffect, useState } from "react";
import { LoginPage } from "./pages/LoginPage";
import { OverviewPage } from "./pages/OverviewPage";

function App() {
  const [signedIn, setSignedIn] = useState(false);

  useEffect(() => {
    fetch("http://127.0.0.1:8080/api/v1/projects", {
      credentials: "include",
    })
      .then((response) => setSignedIn(response.ok))
      .catch(() => setSignedIn(false));
  }, []);

  if (!signedIn) {
    return <LoginPage onSignedIn={() => setSignedIn(true)} />;
  }

  return <OverviewPage />;
}

export default App;
