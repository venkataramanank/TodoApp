import { useMemo, useState } from "react";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { TodoForm } from "./components/TodoForm";
import { TodoList } from "./components/TodoList";
import { useCreateTodo } from "./hooks/useTodoMutations";
import { ErrorMessage } from "./components/ErrorMessage";
import type { CreateTodoPayload } from "./types/todo";
import "./App.css";

function AppContent() {
  const [showForm, setShowForm] = useState(true);
  const createTodoMutation = useCreateTodo();

  const onCreate = (payload: CreateTodoPayload) => {
    createTodoMutation.mutate(payload);
  };

  return (
    <main className="app-shell">
      <header className="app-header">
        <div>
          <p className="eyebrow">Todo App</p>
          <h1>Task management that feels intentional</h1>
          <p className="subtitle">
            Create, update, filter, and delete tasks while keeping API contract and state handling clean.
          </p>
        </div>
        <button className="button button-primary" type="button" onClick={() => setShowForm((current) => !current)}>
          {showForm ? "Hide task form" : "Add new task"}
        </button>
      </header>

      {createTodoMutation.isError && (
        <ErrorMessage message={createTodoMutation.error?.message ?? "Unable to submit new task."} />
      )}

      {showForm && <TodoForm onSubmit={onCreate} isLoading={createTodoMutation.isPending} />}

      <TodoList />
    </main>
  );
}

function App() {
  const queryClient = useMemo(
    () =>
      new QueryClient({
        defaultOptions: {
          queries: {
            retry: false,
          },
          mutations: {
            retry: false,
          },
        },
      }),
    []
  );

  return (
    <QueryClientProvider client={queryClient}>
      <AppContent />
    </QueryClientProvider>
  );
}

export default App;
