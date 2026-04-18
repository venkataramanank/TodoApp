import { useQuery } from "@tanstack/react-query";
import { getTodos } from "../api/todoApi";
import type { GetTodosQueryParams } from "../api/todoApi";

export const useTodos = (params: GetTodosQueryParams) => {
  return useQuery({
    queryKey: ["todos", params],
    queryFn: () => getTodos(params),
    staleTime: 1000 * 60 * 2,
  });
};
