import { useState } from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import { Button } from "../../../components/ui/button";
import {
  Dialog,
  DialogClose,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from "../../../components/ui/dialog";
import { Field, FieldError, FieldGroup } from "../../../components/ui/field";
import { Input } from "../../../components/ui/input";
import { Label } from "../../../components/ui/label";
import type { RegisteredProject } from "../../features/projects/types";
import { useRegisterProject } from "../../features/projects/hooks";
import {
  projectRegistrationSchema,
  type ProjectRegistrationValues,
} from "./projectRegistrationSchema";

export type { RegisteredProject } from "../../features/projects/types";

type ProjectRegistrationFormProps = {
  onRegistered?: (project: RegisteredProject) => void;
  onUnauthorized?: () => void;
};

export function ProjectRegistrationForm({
  onRegistered,
  onUnauthorized,
}: ProjectRegistrationFormProps) {
  const [open, setOpen] = useState(false);
  const form = useForm<ProjectRegistrationValues>({
    resolver: zodResolver(projectRegistrationSchema),
    defaultValues: {
      projectName: "",
      projectSlug: "",
      healthUrl: "",
    },
  });
  const {
    formState: { errors },
    clearErrors,
    register,
    reset,
    setError,
  } = form;
  const registrationMutation = useRegisterProject({
    onUnauthorized: () => onUnauthorized?.(),
    onRegistered: (project) => {
      setOpen(false);
      reset();
      onRegistered?.(project);
    },
    onError: (message) => setError("root.server", { message }),
  });

  function handleOpenChange(nextOpen: boolean) {
    setOpen(nextOpen);
    if (!nextOpen) {
      reset();
    }
  }

  function registerProject(values: ProjectRegistrationValues) {
    clearErrors("root.server");
    registrationMutation.mutate(values);
  }

  return (
    <Dialog open={open} onOpenChange={handleOpenChange}>
      <DialogTrigger render={<Button type="button" />}>Add new project</DialogTrigger>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Add new project</DialogTitle>
          <DialogDescription>
            Add a production project for monitoring.
          </DialogDescription>
        </DialogHeader>
        <form onSubmit={form.handleSubmit(registerProject)} noValidate>
          <FieldGroup>
            <Field data-invalid={errors.projectName ? true : undefined}>
              <Label htmlFor="project-name">Project name</Label>
              <Input
                id="project-name"
                aria-invalid={errors.projectName ? true : undefined}
                {...register("projectName")}
              />
              <FieldError errors={errors.projectName ? [errors.projectName] : undefined} />
            </Field>
            <Field data-invalid={errors.projectSlug ? true : undefined}>
              <Label htmlFor="project-slug">Slug (optional)</Label>
              <Input
                id="project-slug"
                aria-invalid={errors.projectSlug ? true : undefined}
                {...register("projectSlug")}
              />
              <FieldError errors={errors.projectSlug ? [errors.projectSlug] : undefined} />
            </Field>
            <Field data-invalid={errors.healthUrl ? true : undefined}>
              <Label htmlFor="health-url">Health URL</Label>
              <Input
                id="health-url"
                type="url"
                aria-invalid={errors.healthUrl ? true : undefined}
                {...register("healthUrl")}
              />
              <FieldError errors={errors.healthUrl ? [errors.healthUrl] : undefined} />
            </Field>
            <FieldError errors={errors.root?.server ? [errors.root.server] : undefined} />
          </FieldGroup>
          <DialogFooter className="mt-6">
            <DialogClose render={<Button type="button" variant="outline" />}>
              Cancel
            </DialogClose>
        <Button type="submit" disabled={registrationMutation.isPending}>
          {registrationMutation.isPending ? "Registering..." : "Register project"}
        </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}
