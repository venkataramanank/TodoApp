import { render, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import App from '../App';
import * as todoApi from '../api/todoApi';
import type { Todo } from '../types/todo';
import type { GetTodosQueryParams, PaginatedTodoResponse } from '../api/todoApi';

vi.mock('../api/todoApi', () => ({
  getTodos: vi.fn(),
  createTodo: vi.fn(),
  updateTodo: vi.fn(),
  deleteTodo: vi.fn(),
}));

const getTodosMock = vi.mocked(todoApi.getTodos);
const createTodoMock = vi.mocked(todoApi.createTodo);
const updateTodoMock = vi.mocked(todoApi.updateTodo);
const deleteTodoMock = vi.mocked(todoApi.deleteTodo);

const buildSeedTodos = (): Todo[] => [
  {
    todoId: 'todo-1',
    userId: '00000000-0000-0000-0000-000000000001',
    title: 'Finish docs',
    description: 'Write project docs',
    isComplete: false,
    priority: 'High',
    dueDate: null,
    createdAt: '2026-04-10T00:00:00.000Z',
    updatedAt: '2026-04-10T00:00:00.000Z',
  },
  {
    todoId: 'todo-2',
    userId: '00000000-0000-0000-0000-000000000001',
    title: 'Write tests',
    description: 'Add frontend tests',
    isComplete: false,
    priority: 'Medium',
    dueDate: null,
    createdAt: '2026-04-11T00:00:00.000Z',
    updatedAt: '2026-04-11T00:00:00.000Z',
  },
];

describe('App integration tests', () => {
  let todos: Todo[];

  beforeEach(() => {
    vi.clearAllMocks();
    todos = buildSeedTodos();

    getTodosMock.mockImplementation(async (params: GetTodosQueryParams = {}): Promise<PaginatedTodoResponse> => {
      const pageNumber = params.pageNumber ?? 1;
      const pageSize = params.pageSize ?? 10;

      let filtered = [...todos];

      if (typeof params.isComplete === 'boolean') {
        filtered = filtered.filter((todo) => todo.isComplete === params.isComplete);
      }

      if (params.priority) {
        filtered = filtered.filter((todo) => todo.priority === params.priority);
      }

      const totalCount = filtered.length;
      const totalPages = Math.max(1, Math.ceil(totalCount / pageSize));
      const start = (pageNumber - 1) * pageSize;
      const items = filtered.slice(start, start + pageSize);

      return {
        items,
        pageNumber,
        pageSize,
        totalCount,
        totalPages,
        hasNextPage: pageNumber < totalPages,
        hasPreviousPage: pageNumber > 1,
      };
    });

    createTodoMock.mockImplementation(async (payload) => {
      const newTodo: Todo = {
        todoId: `todo-${todos.length + 1}`,
        userId: '00000000-0000-0000-0000-000000000001',
        title: payload.title,
        description: payload.description,
        isComplete: false,
        priority: payload.priority,
        dueDate: payload.dueDate,
        createdAt: '2026-04-12T00:00:00.000Z',
        updatedAt: '2026-04-12T00:00:00.000Z',
      };

      todos = [newTodo, ...todos];
      return newTodo;
    });

    updateTodoMock.mockImplementation(async ({ id, payload }) => {
      const index = todos.findIndex((todo) => todo.todoId === id);
      if (index === -1) {
        throw new Error('Todo not found');
      }

      const updated: Todo = {
        ...todos[index],
        ...payload,
        updatedAt: '2026-04-13T00:00:00.000Z',
      };

      todos[index] = updated;
      return updated;
    });

    deleteTodoMock.mockImplementation(async (id) => {
      todos = todos.filter((todo) => todo.todoId !== id);
    });
  });

  it('loads todos and creates a new todo through the app flow', async () => {
    const user = userEvent.setup();
    render(<App />);

    expect(await screen.findByText('Finish docs')).toBeInTheDocument();
    expect(await screen.findByText('Write tests')).toBeInTheDocument();

    await user.type(screen.getByLabelText('Title'), 'Integration created todo');
    await user.click(screen.getByRole('button', { name: 'Add task' }));

    await waitFor(() => {
      expect(createTodoMock).toHaveBeenCalledWith(
        expect.objectContaining({
          title: 'Integration created todo',
          priority: 'Medium',
        })
      );
    });

    expect(await screen.findByText('Integration created todo')).toBeInTheDocument();
  });

  it('marks a todo complete and deletes it through list actions', async () => {
    const user = userEvent.setup();
    render(<App />);

    const titleNode = await screen.findByText('Write tests');
    const todoItem = titleNode.closest('li');
    expect(todoItem).not.toBeNull();

    await user.click(within(todoItem as HTMLLIElement).getByRole('button', { name: 'Mark Complete' }));

    await waitFor(() => {
      expect(updateTodoMock).toHaveBeenCalledWith({
        id: 'todo-2',
        payload: { isComplete: true },
      });
    });

    const refreshedItem = screen.getByText('Write tests').closest('li');
    expect(refreshedItem).not.toBeNull();
    await user.click(within(refreshedItem as HTMLLIElement).getByRole('button', { name: 'Delete' }));

    await waitFor(() => {
      expect(deleteTodoMock).toHaveBeenCalledWith('todo-2');
    });

    await waitFor(() => {
      expect(screen.queryByText('Write tests')).not.toBeInTheDocument();
    });
  });

  it('applies priority filtering through the toolbar and updates results', async () => {
    const user = userEvent.setup();
    render(<App />);

    await screen.findByText('Finish docs');

    const prioritySelects = screen.getAllByLabelText('Priority') as HTMLSelectElement[];
    const filterPrioritySelect = prioritySelects.find((select) => select.options.length === 4);
    expect(filterPrioritySelect).toBeDefined();

    await user.selectOptions(filterPrioritySelect as HTMLSelectElement, 'High');

    await waitFor(() => {
      expect(screen.getByText('Finish docs')).toBeInTheDocument();
      expect(screen.queryByText('Write tests')).not.toBeInTheDocument();
    });

    expect(getTodosMock).toHaveBeenCalledWith(
      expect.objectContaining({
        priority: 'High',
      })
    );
  });

  it('shows an error message when creating a todo fails', async () => {
    const user = userEvent.setup();
    createTodoMock.mockRejectedValueOnce(new Error('Create failed'));

    render(<App />);

    await screen.findByText('Finish docs');

    await user.type(screen.getByLabelText('Title'), 'Failing todo');
    await user.click(screen.getByRole('button', { name: 'Add task' }));

    expect(await screen.findByText('Create failed')).toBeInTheDocument();
    expect(screen.queryByText('Failing todo')).not.toBeInTheDocument();
  });

  it('shows the backend validation message for a past due date', async () => {
    const user = userEvent.setup();
    createTodoMock.mockRejectedValueOnce(new Error('Due date must be in the future.'));

    render(<App />);

    await screen.findByText('Finish docs');

    await user.type(screen.getByLabelText('Title'), 'Past due todo');
    await user.click(screen.getByRole('button', { name: 'Add task' }));

    expect(await screen.findByText('Due date must be in the future.')).toBeInTheDocument();
  });

  it('shows an error message when the initial todo load fails', async () => {
    getTodosMock.mockRejectedValueOnce(new Error('Unable to load tasks.'));

    render(<App />);

    expect(await screen.findByText('Unable to load tasks.')).toBeInTheDocument();
  });
});
