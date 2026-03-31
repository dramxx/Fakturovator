import { describe, it, expect, vi } from 'vitest';
import { render, screen, fireEvent } from '@testing-library/react';
import ConfirmDialog from '../components/ConfirmDialog';

describe('ConfirmDialog', () => {
  it('renders with default values', () => {
    const onClose = vi.fn();
    const onConfirm = vi.fn();
    
    render(
      <ConfirmDialog
        open={true}
        onClose={onClose}
        onConfirm={onConfirm}
      />
    );
    
    expect(screen.getByRole('heading', { name: 'Confirm' })).toBeDefined();
    expect(screen.getByText('Are you sure you want to perform this action?')).toBeDefined();
    expect(screen.getAllByRole('button').length).toBe(2);
    expect(screen.getByRole('button', { name: /cancel/i })).toBeDefined();
  });

  it('renders with custom title and message', () => {
    const onClose = vi.fn();
    const onConfirm = vi.fn();
    
    render(
      <ConfirmDialog
        open={true}
        onClose={onClose}
        onConfirm={onConfirm}
        title="Delete Item"
        message="Are you sure you want to delete this item?"
      />
    );
    
    expect(screen.getByRole('heading', { name: 'Delete Item' })).toBeDefined();
    expect(screen.getByText('Are you sure you want to delete this item?')).toBeDefined();
  });

  it('calls onClose when Cancel button is clicked', () => {
    const onClose = vi.fn();
    const onConfirm = vi.fn();
    
    render(
      <ConfirmDialog
        open={true}
        onClose={onClose}
        onConfirm={onConfirm}
      />
    );
    
    fireEvent.click(screen.getByRole('button', { name: /cancel/i }));
    expect(onClose).toHaveBeenCalledTimes(1);
    expect(onConfirm).not.toHaveBeenCalled();
  });

  it('calls onConfirm when Confirm button is clicked', () => {
    const onClose = vi.fn();
    const onConfirm = vi.fn();
    
    render(
      <ConfirmDialog
        open={true}
        onClose={onClose}
        onConfirm={onConfirm}
      />
    );
    
    fireEvent.click(screen.getAllByRole('button')[1]); // Confirm button
    expect(onConfirm).toHaveBeenCalledTimes(1);
    expect(onClose).not.toHaveBeenCalled();
  });

  it('does not render when open is false', () => {
    const onClose = vi.fn();
    const onConfirm = vi.fn();
    
    render(
      <ConfirmDialog
        open={false}
        onClose={onClose}
        onConfirm={onConfirm}
        title="Delete"
      />
    );
    
    expect(screen.queryByText('Delete')).toBeNull();
  });
});