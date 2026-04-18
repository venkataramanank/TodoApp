import { api } from "./client";
import type { CreateTodoPayload, Todo, UpdateTodoPayload } from "../types/todo";

export interface GetTodosQueryParams {
  pageNumber?: number;
  pageSize?: number;
  isComplete?: boolean;
  priority?: string;
  sortBy?: string;
}

export interface PaginatedTodoResponse {
  items: Todo[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export const getTodos = async (params: GetTodosQueryParams) => {
  const response = await api.get<PaginatedTodoResponse>("/todos", { params });
  return response.data;
};

export const createTodo = async (payload: CreateTodoPayload) => {
  const response = await api.post<Todo>("/todos", payload);
  return response.data;
};

export const updateTodo = async ({ id, payload }: { id: string; payload: UpdateTodoPayload }) => {
  const response = await api.put<Todo>(`/todos/${id}`, payload);
  return response.data;
};

export const deleteTodo = async (id: string) => {
  await api.delete(`/todos/${id}`);
};
