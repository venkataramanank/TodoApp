import { useMutation, useQueryClient } from "@tanstack/react-query";
import { createTodo, deleteTodo, updateTodo } from "../api/todoApi";
import type { CreateTodoPayload, Todo, UpdateTodoPayload } from "../types/todo";

export const useCreateTodo = () => {
  const queryClient = useQueryClient();
  return useMutation<Todo, Error, CreateTodoPayload>({
    mutationFn: (payload: CreateTodoPayload) => createTodo(payload),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["todos"] });
    },
  });
};

export const useUpdateTodo = () => {
  const queryClient = useQueryClient();
  return useMutation<Todo, Error, { id: string; payload: UpdateTodoPayload }>({
    mutationFn: ({ id, payload }: { id: string; payload: UpdateTodoPayload }) => updateTodo({ id, payload }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["todos"] });
    },
  });
};

export const useDeleteTodo = () => {
  const queryClient = useQueryClient();
  return useMutation<void, Error, string>({
    mutationFn: (id: string) => deleteTodo(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["todos"] });
    },
  });
};
