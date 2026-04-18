import { useState, type FormEvent } from "react";
import type { CreateTodoPayload, Priority } from "../types/todo";

const priorities: Priority[] = ["Low", "Medium", "High"];

interface TodoFormProps {
  onSubmit: (payload: CreateTodoPayload) => void;
  isLoading: boolean;
}

export const TodoForm = ({ onSubmit, isLoading }: TodoFormProps) => {
  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [priority, setPriority] = useState<Priority>("Medium");
  const [dueDate, setDueDate] = useState("");

  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();

    onSubmit({
      title: title.trim(),
      description: description.trim() || undefined,
      priority,
      dueDate: dueDate ? new Date(dueDate).toISOString() : null,
    });
  };

  return (
    <form className="todo-form" onSubmit={handleSubmit}>
      <div className="form-row">
        <label htmlFor="title">Title</label>
        <input
          id="title"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          placeholder="Write a title"
          required
          minLength={1}
          maxLength={200}
        />
      </div>
      <div className="form-row">
        <label htmlFor="description">Description</label>
        <textarea
          id="description"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          placeholder="Optional details"
          rows={3}
          maxLength={2000}
        />
      </div>
      <div className="form-row split">
        <label htmlFor="priority">Priority</label>
        <select id="priority" value={priority} onChange={(e) => setPriority(e.target.value as Priority)}>
          {priorities.map((value) => (
            <option key={value} value={value}>
              {value}
            </option>
          ))}
        </select>
      </div>
      <div className="form-row split">
        <label htmlFor="dueDate">Due date</label>
        <input id="dueDate" type="date" value={dueDate} onChange={(e) => setDueDate(e.target.value)} />
      </div>
      <button className="button button-primary" type="submit" disabled={isLoading}>
        {isLoading ? "Creating..." : "Add task"}
      </button>
    </form>
  );
};
