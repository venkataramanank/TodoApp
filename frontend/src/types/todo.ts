export type Priority = "Low" | "Medium" | "High";

export interface Todo {
  todoId: string;
  userId: string;
  title: string;
  description?: string;
  isComplete: boolean;
  priority: Priority;
  dueDate?: string | null;
  createdAt: string;
  updatedAt: string;
}

export interface CreateTodoPayload {
  title: string;
  description?: string;
  priority: Priority;
  dueDate?: string | null;
}

export interface UpdateTodoPayload {
  title?: string;
  description?: string;
  priority?: Priority;
  dueDate?: string | null;
  clearDueDate?: boolean;
  isComplete?: boolean;
}

export interface PaginatedResponse<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}
