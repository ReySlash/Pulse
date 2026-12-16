import { useState, type SubmitEvent } from "react";
import {
  CardContent,
  CardFooter,
} from "../../../components/ui/card";
import { Button } from "../../../components/ui/button";
import { DialogClose } from "../../../components/ui/dialog";
import { Input } from "../../../components/ui/input";
import { Label } from "../../../components/ui/label";

export type RegisteredProject = {
  id: string;
  name: string;
  slug: string;
  environment: string;
  healthUrl: string;
  ingestionKey: string;
};

type ProjectRegistrationFormProps = {
  onRegistered?: (project: RegisteredProject) => void;
};

export function ProjectRegistrationForm({
  onRegistered,
}: ProjectRegistrationFormProps) {
  const [projectName, setProjectName] = useState("");
  const [projectSlug, setProjectSlug] = useState("");
  const [healthUrl, setHealthUrl] = useState("");
  const [registrationError, setRegistrationError] = useState("");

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
        onRegistered?.(project);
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
    <form onSubmit={registerProject}>
      <CardContent className="grid gap-4 pb-6">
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
      </CardContent>
      <CardFooter className="m-0 justify-end gap-3 border-0 bg-transparent p-0 pt-4">
        <DialogClose render={<Button type="button" variant="outline" />}>
          Cancel
        </DialogClose>
        <Button type="submit">Register project</Button>
      </CardFooter>
    </form>
  );
}
