import { ProjectRegistrationForm } from "../components/projects/ProjectRegistrationForm";

export function OverviewPage() {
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
        <ProjectRegistrationForm />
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
