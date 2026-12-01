function App() {
  return (
    <main className="min-h-screen bg-slate-950 px-6 py-16 text-slate-100">
      <section className="mx-auto max-w-5xl">
        <p className="text-sm font-medium uppercase tracking-[0.3em] text-cyan-300">
          Pulse foundation
        </p>
        <h1 className="mt-4 text-4xl font-semibold tracking-tight sm:text-6xl">
          Operational visibility for your production apps.
        </h1>
        <p className="mt-6 max-w-2xl text-lg leading-8 text-slate-300">
          The dashboard foundation is ready. Authentication, projects, and telemetry will be added in the next milestones.
        </p>
        <div className="mt-12 grid gap-4 sm:grid-cols-3">
          {[
            ["API", "Foundation ready"],
            ["Database", "PostgreSQL integrated"],
            ["Frontend", "Build pipeline ready"],
          ].map(([label, value]) => (
            <div className="rounded-2xl border border-slate-800 bg-slate-900 p-6" key={label}>
              <p className="text-sm text-slate-400">{label}</p>
              <p className="mt-3 font-medium text-emerald-300">{value}</p>
            </div>
          ))}
        </div>
      </section>
    </main>
  );
}

export default App;
