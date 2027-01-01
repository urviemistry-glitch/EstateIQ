# EstateIQ frontend

Angular 22 standalone application with strict TypeScript, Signals, RxJS, reactive-forms support, Vitest, ESLint, and Prettier.

## Commands

```bash
npm ci
npm start                 # development server with the /api proxy
npm run lint
npm run format:check
npm run test:ci
npm run build:prod
```

The browser uses relative `/api` URLs. `proxy.conf.json` forwards them to the local API during development; production deployments must provide the same-origin API route or update the environment configuration. The dev server allows local hosts and the scoped `.e2b.app` preview suffix; do not replace this with an allow-all setting.

## Structure

- `src/app/core`: application-wide configuration and HTTP interceptors.
- `src/app/shared`: shared contracts and presentation primitives.
- `src/app/features`: lazy-loaded features; Phase 0 contains only platform status.
- `src/app/layouts`: responsive application shell.
- `src/design-system`: typography and theme tokens.
- `src/environments`: development and production configuration.

No authentication, tenant management, property CRUD, or AI features are included in Phase 0.
