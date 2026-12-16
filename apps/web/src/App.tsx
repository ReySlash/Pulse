import { useEffect, useState, type SubmitEvent } from "react";
import { Button } from "../components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from "../components/ui/card";
import { Input } from "../components/ui/input";
import { Label } from "../components/ui/label";
import { Eye, EyeOff } from "lucide-react";

function App() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [signedIn, setSignedIn] = useState(false);
  const [loginError, setLoginError] = useState("");
  const [viewPassword, setViewPassword] = useState(false);

  useEffect(() => {
    fetch("http://127.0.0.1:8080/api/v1/overview", {
      credentials: "include",
    })
      .then((response) => setSignedIn(response.ok))
      .catch(() => setSignedIn(false));
  }, []);

  async function signIn(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    setLoginError("");

    try {
      const response = await fetch(
        "http://127.0.0.1:8080/api/v1/auth/login?useCookies=true",
        {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          credentials: "include",
          body: JSON.stringify({ email, password }),
        },
      );
      if (response.ok) {
        setSignedIn(true);
      } else if (response.status >= 500) {
        setLoginError("Service is temporarily unavailable.");
      } else {
        setLoginError("Invalid email or password.");
      }
    } catch {
      setLoginError("Service is temporarily unavailable.");
    }
  }

  if (!signedIn) {
    return (
      <main className="min-h-screen bg-background px-6 py-16 text-foreground">
        <Card className="mx-auto w-full max-w-sm">
          <CardHeader>
            <CardTitle>Login to your account</CardTitle>
            <CardDescription>
              Enter your email below to login to your account
            </CardDescription>
          </CardHeader>
          <form onSubmit={signIn}>
            <CardContent>
              <div className="flex flex-col gap-4 p-2">
                <div className="grid gap-2">
                  <Label htmlFor="email">Email</Label>
                  <Input
                    id="email"
                    type="email"
                    placeholder="m@example.com"
                    required
                    value={email}
                    onChange={(event) => setEmail(event.target.value)}
                    className="w-9/10"
                  />
                </div>
                <div className="grid gap-2">
                  <Label htmlFor="password">Password</Label>
                  <div className="flex gap-1/2">
                    <Input
                      id="password"
                      type={viewPassword ? "text" : "password"}
                      required
                      value={password}
                      onChange={(event) => setPassword(event.target.value)}
                      className="w-9/10"
                    />
                    <Button
                      variant="link"
                      type="button"
                      onClick={() => setViewPassword(!viewPassword)}
                    >
                      {viewPassword ? <EyeOff /> : <Eye />}
                    </Button>
                  </div>
                </div>
                <div className="h-4">
                  {loginError && (
                    <p
                      role="alert"
                      className="text-lg text-destructive w-full text-center"
                    >
                      {loginError}
                    </p>
                  )}
                </div>
              </div>
            </CardContent>
            <CardFooter>
              <Button type="submit" className="w-full">
                Sign in
              </Button>
            </CardFooter>
          </form>
        </Card>
      </main>
    );
  }

  return (
    <main className="min-h-screen bg-background px-6 py-16 text-foreground">
      <section className="mx-auto max-w-5xl">
        <p className="text-sm font-medium uppercase tracking-[0.3em] text-muted-foreground">
          Pulse
        </p>
        <h1 className="mt-4 text-4xl font-semibold tracking-tight sm:text-6xl">
          Pulse overview
        </h1>
        <p className="mt-6 max-w-2xl text-lg leading-8 text-muted-foreground">
          Your private operational workspace is ready. Projects and telemetry
          will appear here in the next milestones.
        </p>
        <div className="mt-12 grid gap-4 sm:grid-cols-3">
          {[
            ["API", "Foundation ready"],
            ["Database", "PostgreSQL integrated"],
            ["Frontend", "Build pipeline ready"],
          ].map(([label, value]) => (
            <div
              className="rounded-2xl border border-border bg-card p-6"
              key={label}
            >
              <p className="text-sm text-muted-foreground">{label}</p>
              <p className="mt-3 font-medium text-foreground">{value}</p>
            </div>
          ))}
        </div>
      </section>
    </main>
  );
}

export default App;
