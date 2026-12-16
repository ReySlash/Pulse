import { useState, type SubmitEvent } from "react";
import { Eye, EyeOff } from "lucide-react";
import { Button } from "../../components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from "../../components/ui/card";
import { Input } from "../../components/ui/input";
import { Label } from "../../components/ui/label";

type LoginPageProps = {
  onSignedIn: () => void;
};

export function LoginPage({ onSignedIn }: LoginPageProps) {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [loginError, setLoginError] = useState("");
  const [viewPassword, setViewPassword] = useState(false);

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
        onSignedIn();
      } else if (response.status >= 500) {
        setLoginError("Service is temporarily unavailable.");
      } else {
        setLoginError("Invalid email or password.");
      }
    } catch {
      setLoginError("Service is temporarily unavailable.");
    }
  }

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
                    className="w-full text-center text-lg text-destructive"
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
