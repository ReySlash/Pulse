import { z } from "zod";

export const projectRegistrationSchema = z.object({
  projectName: z.string().trim().min(3, "Project name must be at least 3 characters."),
  projectSlug: z.string().trim(),
  healthUrl: z.url("Enter a valid health URL.").refine(
    (value) => value.startsWith("https://"),
    "Health URL must use HTTPS.",
  ),
});

export type ProjectRegistrationValues = z.infer<
  typeof projectRegistrationSchema
>;
