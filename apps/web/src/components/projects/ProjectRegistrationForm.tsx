import { useState, type SubmitEvent } from "react";
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from "../../../components/ui/card";
import { Button } from "../../../components/ui/button";
import { Input } from "../../../components/ui/input";
import { Label } from "../../../components/ui/label";

type RegisteredProject = {
  name: string;
  ingestionKey: string;
};

export function ProjectRegistrationForm() {
  const [projectName, setProjectName] = useState("");
  const [projectSlug, setProjectSlug] = useState("");
  const [healthUrl, setHealthUrl] = useState("");
  const [registrationError, setRegistrationError] = useState("");
  const [registeredProject, setRegisteredProject] =
    useState<RegisteredProject | null>(null);

  async function registerProject(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    setRegistrationError("");

    try {
      const response = await fetch("http://127.0.0.1:8080/api/v1/projects", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        credentials: "include",
        body: JSON.stringify({
          name: projectName,
          slug: projectSlug || undefined,
          environment: "production",
          healthUrl,
        }),
      });

      if (response.ok) {
        const project = await response.json();
        setRegisteredProject(project);
        setProjectName("");
        setProjectSlug("");
        setHealthUrl("");
      } else if (response.status === 409) {
        setRegistrationError("A project with this slug already exists.");
      } else if (response.status >= 500) {
        setRegistrationError("Service is temporarily unavailable.");
      } else {
        setRegistrationError("Please check the project details.");
      }
    } catch {
      setRegistrationError("Service is temporarily unavailable.");
    }
  }

  return (
    <Card className="mt-10 max-w-xl">
      <CardHeader>
        <CardTitle>Register project</CardTitle>
        <CardDescription>Add a production project for monitoring.</CardDescription>
      </CardHeader>
      <form onSubmit={registerProject}>
        <CardContent className="grid gap-4">
          <div className="grid gap-2">
            <Label htmlFor="project-name">Project name</Label>
            <Input
              id="project-name"
              required
              value={projectName}
              onChange={(event) => setProjectName(event.target.value)}
            />
          </div>
          <div className="grid gap-2">
            <Label htmlFor="project-slug">Slug (optional)</Label>
            <Input
              id="project-slug"
              value={projectSlug}
              onChange={(event) => setProjectSlug(event.target.value)}
            />
          </div>
          <div className="grid gap-2">
            <Label htmlFor="health-url">Health URL</Label>
            <Input
              id="health-url"
              type="url"
              required
              value={healthUrl}
              onChange={(event) => setHealthUrl(event.target.value)}
            />
          </div>
          {registrationError && <p role="alert">{registrationError}</p>}
          {registeredProject && (
            <div>
              <p>{registeredProject.name}</p>
              <p>Ingestion key: {registeredProject.ingestionKey}</p>
            </div>
          )}
        </CardContent>
        <CardFooter>
          <Button type="submit">Register project</Button>
        </CardFooter>
      </form>
    </Card>
  );
}
