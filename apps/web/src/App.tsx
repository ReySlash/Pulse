import { useState } from "react";
import { LoginPage } from "./pages/LoginPage";
import { OverviewPage } from "./pages/OverviewPage";

function App() {
  const [signedIn, setSignedIn] = useState(true);

  if (!signedIn) {
    return <LoginPage onSignedIn={() => setSignedIn(true)} />;
  }

  return <OverviewPage onUnauthorized={() => setSignedIn(false)} />;
}

export default App;
