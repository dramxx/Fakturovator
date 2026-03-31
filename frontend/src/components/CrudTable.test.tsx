import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import CrudTable from '../components/CrudTable';

describe('CrudTable', () => {
  const mockData = [
    { id: 1, name: 'Company A', email: 'a@test.com' },
    { id: 2, name: 'Company B', email: 'b@test.com' },
  ];

  const mockColumns = [
    { key: 'name', label: 'Name' },
    { key: 'email', label: 'Email' },
  ];

  it('renders empty message when data is empty', () => {
    render(
      <CrudTable
        data={[]}
        columns={mockColumns}
        emptyMessage="No items found"
      />
    );
    
    expect(screen.getByText('No items found')).toBeDefined();
  });

  it('renders empty message when data is null', () => {
    render(
      <CrudTable
        data={null as unknown as Record<string, unknown>[]}
        columns={mockColumns}
        emptyMessage="No items found"
      />
    );
    
    expect(screen.getByText('No items found')).toBeDefined();
  });

  it('renders table with data', () => {
    render(
      <CrudTable
        data={mockData as unknown as Record<string, unknown>[]}
        columns={mockColumns}
      />
    );
    
    expect(screen.getByText('Company A')).toBeDefined();
    expect(screen.getByText('Company B')).toBeDefined();
    expect(screen.getByText('a@test.com')).toBeDefined();
  });

  it('renders column headers', () => {
    render(
      <CrudTable
        data={mockData as unknown as Record<string, unknown>[]}
        columns={mockColumns}
      />
    );
    
    expect(screen.getByText('Name')).toBeDefined();
    expect(screen.getByText('Email')).toBeDefined();
  });

  it('renders Actions column when onEdit is provided', () => {
    const onEdit = vi.fn();
    
    render(
      <CrudTable
        data={mockData as unknown as Record<string, unknown>[]}
        columns={mockColumns}
        onEdit={onEdit}
      />
    );
    
    expect(screen.getByText('Actions')).toBeDefined();
  });

  it('renders Actions column when onDelete is provided', () => {
    const onDelete = vi.fn();
    
    render(
      <CrudTable
        data={mockData as unknown as Record<string, unknown>[]}
        columns={mockColumns}
        onDelete={onDelete}
      />
    );
    
    expect(screen.getByText('Actions')).toBeDefined();
  });

  it('renders title when provided', () => {
    render(
      <CrudTable
        data={mockData as unknown as Record<string, unknown>[]}
        columns={mockColumns}
        title="Companies List"
      />
    );
    
    expect(screen.getByText('Companies List')).toBeDefined();
  });

  it('renders custom render function', () => {
    const columnsWithRender = [
      { key: 'name', label: 'Name', render: (val: unknown) => `Custom: ${val}` },
      { key: 'email', label: 'Email' },
    ];
    
    render(
      <CrudTable
        data={mockData as unknown as Record<string, unknown>[]}
        columns={columnsWithRender}
      />
    );
    
    expect(screen.getByText('Custom: Company A')).toBeDefined();
  });

  it('renders aligned columns', () => {
    const columnsWithAlign = [
      { key: 'name', label: 'Name', align: 'center' as const },
      { key: 'email', label: 'Email' },
    ];
    
    const { container } = render(
      <CrudTable
        data={mockData as unknown as Record<string, unknown>[]}
        columns={columnsWithAlign}
      />
    );
    
    // Table should render without errors
    expect(screen.getByText('Name')).toBeDefined();
  });
});