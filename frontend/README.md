# Frontend

React + TypeScript client for TodoApp.

## Tech

- React
- TypeScript
- Vite
- React Query
- Axios
- Vitest + React Testing Library

## Development

```bash
npm install
npm run dev
```

Local URL:

- http://localhost:5173

## Environment

Set .env:

```env
VITE_API_URL=http://localhost:5080/api
```

## Scripts

- npm run dev: start dev server
- npm run build: build for production
- npm run preview: preview production build
- npm run lint: run lint checks
- npm test -- --run: run tests once

## Tests

```bash
npm test -- --run
```

Tests cover:

- component behavior (form fields, validation, loading/error states)
- app-level integration flows (load, create, update, delete)
- filtering behavior and mutation error handling
