import * as Sentry from '@sentry/react';

// The DSN comes from VITE_SENTRY_DSN (inlined at build time); without it the SDK stays disabled.
Sentry.init({
    dsn: import.meta.env.VITE_SENTRY_DSN,
    environment: import.meta.env.MODE,
    // Set at build time by CI (short commit SHA, same as the image tag).
    release: import.meta.env.VITE_SENTRY_RELEASE,
    integrations: [Sentry.browserTracingIntegration(), Sentry.replayIntegration()],
    tracesSampleRate: import.meta.env.DEV ? 1.0 : 0.1,
    // Same base URL resolution as ItemService, so API requests carry sentry-trace and baggage.
    tracePropagationTargets: [
        'localhost',
        import.meta.env.VITE_API_URL ?? 'https://localhost:7297',
    ],
    replaysSessionSampleRate: 0.1,
    replaysOnErrorSampleRate: 1.0,
    // Logs (Sentry.logger) need no option in @sentry/react 11: `enableLogs` was removed.
    sendDefaultPii: false,
});
