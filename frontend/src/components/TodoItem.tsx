import type { Todo } from "../types/todo";

interface TodoItemProps {
  todo: Todo;
  onToggle: (todo: Todo) => void;
  onDelete: (id: string) => void;
}

export const TodoItem = ({ todo, onToggle, onDelete }: TodoItemProps) => {
  return (
    <li className={`todo-item ${todo.isComplete ? "completed" : "pending"}`}>
      <div className="todo-main">
        <div>
          <h3>{todo.title}</h3>
          <p>{todo.description || "No description."}</p>
        </div>
        <div className="todo-meta">
          <span className="tag">Priority: {todo.priority}</span>
          <span className="tag">Due: {todo.dueDate ? new Date(todo.dueDate).toLocaleDateString() : "None"}</span>
        </div>
      </div>
      <div className="todo-actions">
        <button className="button button-secondary" type="button" onClick={() => onToggle(todo)}>
          {todo.isComplete ? "Mark Pending" : "Mark Complete"}
        </button>
        <button className="button button-danger" type="button" onClick={() => onDelete(todo.todoId)}>
          Delete
        </button>
      </div>
    </li>
  );
};
