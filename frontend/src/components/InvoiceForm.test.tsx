import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import InvoiceForm from '../components/InvoiceForm';
import { Company, Client } from '../types';

const mockCompanies: Company[] = [
  { id: 1, businessName: 'Company A', email: 'company@test.com', vatPayer: false, createdAt: '' },
];

const mockClients: Client[] = [
  { id: 1, businessName: 'Client A', email: 'client@test.com', totalDiscountPercent: 0, dueDateDays: 15, createdAt: '' },
];

const renderWithProviders = (component: React.ReactElement) => {
  const queryClient = new QueryClient({
    defaultOptions: {
      queries: { retry: false },
      mutations: { retry: false },
    },
  });
  
  return render(
    <QueryClientProvider client={queryClient}>
      {component}
    </QueryClientProvider>
  );
};

describe('InvoiceForm', () => {
  it('renders form with default values', () => {
    const onClose = vi.fn();
    const onSubmit = vi.fn();
    
    renderWithProviders(
      <InvoiceForm
        open={true}
        onClose={onClose}
        onSubmit={onSubmit}
        companies={mockCompanies}
        clients={mockClients}
        isEdit={false}
      />
    );
    
    // Check form elements exist - MUI renders label text multiple times
    expect(screen.getAllByText('Supplier (Company)').length).toBeGreaterThan(0);
    expect(screen.getAllByText('Customer (Client)').length).toBeGreaterThan(0);
    expect(screen.getAllByText('Invoice Number').length).toBeGreaterThan(0);
    expect(screen.getAllByText('Invoice Type').length).toBeGreaterThan(0);
  });

  it('renders invoice items table', () => {
    const onClose = vi.fn();
    const onSubmit = vi.fn();
    
    renderWithProviders(
      <InvoiceForm
        open={true}
        onClose={onClose}
        onSubmit={onSubmit}
        companies={mockCompanies}
        clients={mockClients}
        isEdit={false}
      />
    );
    
    expect(screen.getByText('Description')).toBeDefined();
    expect(screen.getByText('Unit')).toBeDefined();
    expect(screen.getByText('Qty')).toBeDefined();
    expect(screen.getByText('Price')).toBeDefined();
    expect(screen.getByText('VAT %')).toBeDefined();
  });

  it('has Add Item button', () => {
    const onClose = vi.fn();
    const onSubmit = vi.fn();
    
    renderWithProviders(
      <InvoiceForm
        open={true}
        onClose={onClose}
        onSubmit={onSubmit}
        companies={mockCompanies}
        clients={mockClients}
        isEdit={false}
      />
    );
    
    expect(screen.getByText('Add Item')).toBeDefined();
  });

  it('shows totals section', () => {
    const onClose = vi.fn();
    const onSubmit = vi.fn();
    
    renderWithProviders(
      <InvoiceForm
        open={true}
        onClose={onClose}
        onSubmit={onSubmit}
        companies={mockCompanies}
        clients={mockClients}
        isEdit={false}
      />
    );
    
    expect(screen.getByText(/Subtotal:/)).toBeDefined();
    expect(screen.getByText(/VAT:/)).toBeDefined();
    expect(screen.getByText(/Total:/)).toBeDefined();
  });

  it('shows correct title for create mode', () => {
    const onClose = vi.fn();
    const onSubmit = vi.fn();
    
    renderWithProviders(
      <InvoiceForm
        open={true}
        onClose={onClose}
        onSubmit={onSubmit}
        companies={mockCompanies}
        clients={mockClients}
        isEdit={false}
      />
    );
    
    expect(screen.getByRole('heading', { name: 'Create Invoice' })).toBeDefined();
  });

  it('shows correct title for edit mode', () => {
    const onClose = vi.fn();
    const onSubmit = vi.fn();
    
    renderWithProviders(
      <InvoiceForm
        open={true}
        onClose={onClose}
        onSubmit={onSubmit}
        companies={mockCompanies}
        clients={mockClients}
        isEdit={true}
      />
    );
    
    expect(screen.getByRole('heading', { name: 'Edit Invoice' })).toBeDefined();
  });

  it('does not render when open is false', () => {
    const onClose = vi.fn();
    const onSubmit = vi.fn();
    
    renderWithProviders(
      <InvoiceForm
        open={false}
        onClose={onClose}
        onSubmit={onSubmit}
        companies={mockCompanies}
        clients={mockClients}
        isEdit={false}
      />
    );
    
    expect(screen.queryByText('Invoice Number')).toBeNull();
  });

  it('receives companies and clients data', () => {
    const onClose = vi.fn();
    const onSubmit = vi.fn();
    
    renderWithProviders(
      <InvoiceForm
        open={true}
        onClose={onClose}
        onSubmit={onSubmit}
        companies={mockCompanies}
        clients={mockClients}
        isEdit={false}
      />
    );
    
    // Just verify form renders with data passed in - MUI renders labels multiple times
    expect(screen.getAllByText('Supplier (Company)').length).toBeGreaterThan(0);
    expect(screen.getAllByText('Customer (Client)').length).toBeGreaterThan(0);
  });
});
