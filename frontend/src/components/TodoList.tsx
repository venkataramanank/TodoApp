import { useState } from "react";
import { TodoItem } from "./TodoItem";
import { useTodos } from "../hooks/useTodos";
import { useDeleteTodo, useUpdateTodo } from "../hooks/useTodoMutations";
import { Loading } from "./Loading";
import { ErrorMessage } from "./ErrorMessage";
import type { Todo } from "../types/todo";

interface TodoListProps {
  defaultSort?: string;
}

export const TodoList = ({ defaultSort = "createdAt" }: TodoListProps) => {
  const [page, setPage] = useState(1);
  const [filterComplete, setFilterComplete] = useState<string>("");
  const [filterPriority, setFilterPriority] = useState<string>("");
  const [sortBy, setSortBy] = useState<string>(defaultSort);

  const { data, isLoading, isError, error } = useTodos({
    pageNumber: page,
    pageSize: 10,
    isComplete: filterComplete === "" ? undefined : filterComplete === "true",
    priority: filterPriority || undefined,
    sortBy,
  });

  const deleteMutation = useDeleteTodo();
  const updateMutation = useUpdateTodo();

  const items = data?.items ?? [];

  const handleToggle = (todo: Todo) => {
    updateMutation.mutate({ id: todo.todoId, payload: { isComplete: !todo.isComplete } });
  };

  const handleDelete = (id: string) => {
    deleteMutation.mutate(id);
  };

  return (
    <section className="todo-section">
      <div className="todo-toolbar">
        <div className="toolbar-group">
          <label>
            Status
            <select value={filterComplete} onChange={(e) => { setPage(1); setFilterComplete(e.target.value); }}>
              <option value="">All</option>
              <option value="false">Pending</option>
              <option value="true">Complete</option>
            </select>
          </label>
          <label>
            Priority
            <select value={filterPriority} onChange={(e) => { setPage(1); setFilterPriority(e.target.value); }}>
              <option value="">All</option>
              <option value="Low">Low</option>
              <option value="Medium">Medium</option>
              <option value="High">High</option>
            </select>
          </label>
          <label>
            Sort by
            <select value={sortBy} onChange={(e) => setSortBy(e.target.value)}>
              <option value="createdAt">Newest</option>
              <option value="dueDate">Due date</option>
              <option value="priority">Priority</option>
              <option value="title">Title</option>
            </select>
          </label>
        </div>
      </div>

      {isLoading ? (
        <Loading message="Loading tasks..." />
      ) : isError ? (
        <ErrorMessage message={error?.message ?? "Unable to load tasks."} />
      ) : items.length === 0 ? (
        <div className="status status-empty">No tasks found. Add one to get started.</div>
      ) : (
        <ul className="todo-list">
          {items.map((todo) => (
            <TodoItem key={todo.todoId} todo={todo} onToggle={handleToggle} onDelete={handleDelete} />
          ))}
        </ul>
      )}

      <div className="pagination">
        <button className="button" type="button" disabled={page <= 1} onClick={() => setPage((prev) => Math.max(1, prev - 1))}>
          Previous
        </button>
        <span>
          Page {page} of {data?.totalPages ?? 1}
        </span>
        <button className="button" type="button" disabled={!data?.hasNextPage} onClick={() => setPage((prev) => prev + 1)}>
          Next
        </button>
      </div>
    </section>
  );
};
