import { Button } from "../../../../components/ui/button";

export function SessionStatus({ message }: { message: string }) {
  return (
    <div className="grid min-h-svh place-items-center bg-background text-muted-foreground">
      {message}
    </div>
  );
}

export function SessionUnavailable({ onRetry }: { onRetry: () => void }) {
  return (
    <main className="grid min-h-svh place-items-center bg-background px-6 text-foreground">
      <section className="flex max-w-sm flex-col gap-4 text-center">
        <h1 className="text-xl font-semibold">Service unavailable</h1>
        <p className="text-sm text-muted-foreground">
          Pulse could not verify your session. Check the service and try again.
        </p>
        <Button type="button" className="mx-auto" onClick={onRetry}>
          Try again
        </Button>
      </section>
    </main>
  );
}
