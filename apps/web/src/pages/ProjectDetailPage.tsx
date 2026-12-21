import { useParams } from "react-router-dom";

export function ProjectDetailPage() {
  const { projectId } = useParams();

  return (
    <div className="mx-auto max-w-6xl px-6 py-10 lg:px-10">
      <p className="text-sm text-muted-foreground">Project detail</p>
      <h1 className="mt-2 text-3xl font-semibold tracking-tight">Project dashboard</h1>
      <p className="mt-3 text-muted-foreground">Project ID: {projectId}</p>
    </div>
  );
}
