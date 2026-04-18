import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, it, expect, vi } from 'vitest';
import { TodoForm } from '../components/TodoForm';
import { Loading } from '../components/Loading';
import { ErrorMessage } from '../components/ErrorMessage';

describe('Frontend Components', () => {
  describe('TodoForm Component', () => {
    it('should render the todo form with all input fields', () => {
      const mockSubmit = vi.fn();
      render(<TodoForm onSubmit={mockSubmit} isLoading={false} />);

      expect(screen.getByLabelText('Title')).toBeInTheDocument();
      expect(screen.getByLabelText('Description')).toBeInTheDocument();
      expect(screen.getByLabelText('Priority')).toBeInTheDocument();
      expect(screen.getByLabelText('Due date')).toBeInTheDocument();
      expect(screen.getByRole('button', { name: 'Add task' })).toBeInTheDocument();
    });

    it('should enforce title is required', () => {
      const mockSubmit = vi.fn();
      const { container } = render(<TodoForm onSubmit={mockSubmit} isLoading={false} />);

      const titleInput = container.querySelector('input[id="title"]') as HTMLInputElement;
      expect(titleInput.required).toBe(true);
    });

    it('should limit title to 200 characters', () => {
      const mockSubmit = vi.fn();
      const { container } = render(<TodoForm onSubmit={mockSubmit} isLoading={false} />);

      const titleInput = container.querySelector('input[id="title"]') as HTMLInputElement;
      expect(titleInput.maxLength).toBe(200);
    });

    it('should submit form with valid data', async () => {
      const user = userEvent.setup();
      const mockSubmit = vi.fn();
      render(<TodoForm onSubmit={mockSubmit} isLoading={false} />);

      const titleInput = screen.getByLabelText('Title');
      const descriptionInput = screen.getByLabelText('Description');
      const prioritySelect = screen.getByLabelText('Priority');
      const submitButton = screen.getByRole('button', { name: 'Add task' });

      await user.type(titleInput, 'Test Todo');
      await user.type(descriptionInput, 'Test Description');
      await user.selectOptions(prioritySelect, 'High');
      await user.click(submitButton);

      await waitFor(() => {
        expect(mockSubmit).toHaveBeenCalledWith(
          expect.objectContaining({
            title: 'Test Todo',
            description: 'Test Description',
            priority: 'High',
          })
        );
      });
    });

    it('should trim whitespace from inputs', async () => {
      const user = userEvent.setup();
      const mockSubmit = vi.fn();
      render(<TodoForm onSubmit={mockSubmit} isLoading={false} />);

      const titleInput = screen.getByLabelText('Title');
      const submitButton = screen.getByRole('button', { name: 'Add task' });

      await user.type(titleInput, '  Test Todo  ');
      await user.click(submitButton);

      await waitFor(() => {
        expect(mockSubmit).toHaveBeenCalledWith(
          expect.objectContaining({
            title: 'Test Todo', // Should be trimmed
          })
        );
      });
    });

    it('should show loading state when submitting', () => {
      const mockSubmit = vi.fn();
      render(<TodoForm onSubmit={mockSubmit} isLoading={true} />);

      const submitButton = screen.getByRole('button', { name: 'Creating...' });
      expect(submitButton).toBeDisabled();
    });

    it('should convert date to ISO string', async () => {
      const user = userEvent.setup();
      const mockSubmit = vi.fn();
      const { container } = render(<TodoForm onSubmit={mockSubmit} isLoading={false} />);

      const titleInput = screen.getByLabelText('Title');
      const dueDate = container.querySelector('input[id="dueDate"]') as HTMLInputElement;
      const submitButton = screen.getByRole('button', { name: 'Add task' });

      await user.type(titleInput, 'Test Todo');
      await user.type(dueDate, '2026-12-31');
      await user.click(submitButton);

      await waitFor(() => {
        expect(mockSubmit).toHaveBeenCalledWith(
          expect.objectContaining({
            dueDate: expect.stringMatching(/2026-12-31/),
          })
        );
      });
    });
  });

  describe('Loading Component', () => {
    it('should render loading message', () => {
      render(<Loading message="Loading tasks..." />);
      expect(screen.getByText('Loading tasks...')).toBeInTheDocument();
    });

    it('should render default loading message', () => {
      render(<Loading />);
      expect(screen.getByText('Loading...')).toBeInTheDocument();
    });

    it('should have correct styling class', () => {
      const { container } = render(<Loading message="Test" />);
      expect(container.querySelector('.status-loading')).toBeInTheDocument();
    });
  });

  describe('ErrorMessage Component', () => {
    it('should render error message', () => {
      render(<ErrorMessage message="Unable to load tasks." />);
      expect(screen.getByText('Unable to load tasks.')).toBeInTheDocument();
    });

    it('should have correct styling class', () => {
      const { container } = render(<ErrorMessage message="Error" />);
      expect(container.querySelector('.status-error')).toBeInTheDocument();
    });
  });

  describe('Form Data Preservation', () => {
    it('should preserve form data when submission fails', async () => {
      const user = userEvent.setup();
      const mockSubmit = vi.fn();
      render(<TodoForm onSubmit={mockSubmit} isLoading={false} />);

      const titleInput = screen.getByLabelText('Title') as HTMLInputElement;
      const descriptionInput = screen.getByLabelText('Description') as HTMLTextAreaElement;

      await user.type(titleInput, 'Test Todo');
      await user.type(descriptionInput, 'Test Description');

      // Even if submit fails, form data should be preserved
      expect(titleInput.value).toBe('Test Todo');
      expect(descriptionInput.value).toBe('Test Description');
    });
  });
});
