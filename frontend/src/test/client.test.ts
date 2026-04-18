import { describe, expect, it } from 'vitest';
import { toApiError } from '../api/client';

describe('API client error normalization', () => {
  it('prefers backend field validation messages over generic messages', () => {
    const error = {
      isAxiosError: true,
      message: 'Request failed with status code 400',
      response: {
        data: {
          message: 'Validation failed.',
          errors: {
            DueDate: ['Due date must be in the future.'],
          },
        },
      },
    };

    expect(toApiError(error).message).toBe('Due date must be in the future.');
  });

  it('falls back to backend top-level message when no field errors exist', () => {
    const error = {
      isAxiosError: true,
      message: 'Request failed with status code 400',
      response: {
        data: {
          message: 'Invalid or missing X-User-Id header.',
        },
      },
    };

    expect(toApiError(error).message).toBe('Invalid or missing X-User-Id header.');
  });
});
