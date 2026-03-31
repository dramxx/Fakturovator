import { useState } from 'react';
import SectionTitle from '../components/SectionTitle';
import GeneralButton from '../components/GeneralButton';
import CrudTable from '../components/CrudTable';
import InvoiceForm from '../components/InvoiceForm';
import ConfirmDialog from '../components/ConfirmDialog';
import { Box, CircularProgress } from '@mui/material';
import { useTranslation } from 'react-i18next';
import { useInvoices, useCreateInvoice, useUpdateInvoice, useDeleteInvoice } from '../api/invoiceApi';
import { useCompanies } from '../api/companyApi';
import { useClients } from '../api/clientApi';
import { Invoice, CreateInvoiceRequest } from '../types';

const InvoicesPage = () => {
  const { t } = useTranslation();
  const { data: invoices, isLoading: invoicesLoading } = useInvoices();
  const { data: companies, isLoading: companiesLoading } = useCompanies();
  const { data: clients, isLoading: clientsLoading } = useClients();
  const createInvoice = useCreateInvoice();
  const updateInvoice = useUpdateInvoice();
  const deleteInvoice = useDeleteInvoice();

  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingInvoice, setEditingInvoice] = useState<Invoice | null>(null);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [deletingId, setDeletingId] = useState<number | null>(null);

  const formatDate = (val: unknown) => val ? new Date(val as string).toLocaleDateString() : '-';
  const formatCurrency = (val: unknown, item: Record<string, unknown>) => `${(val as number)?.toFixed(2) || '0.00'} ${item.currency || 'EUR'}`;

  const columns = [
    { key: 'invoiceNumber', label: 'Invoice #' },
    { key: 'dateOfIssue', label: 'Date', render: formatDate },
    { key: 'supplierCompanyName', label: 'Company' },
    { key: 'customerClientName', label: 'Client' },
    { 
      key: 'totalWithVat', 
      label: 'Total',
      align: 'right',
      render: formatCurrency,
    },
    { 
      key: 'totalDue', 
      label: 'Due',
      align: 'right',
      render: formatCurrency,
    },
  ];

  const handleCreate = () => {
    setEditingInvoice(null);
    setDialogOpen(true);
  };

  const handleEdit = (invoice: Invoice) => {
    setEditingInvoice(invoice);
    setDialogOpen(true);
  };

  const handleDeleteClick = (id: number) => {
    setDeletingId(id);
    setDeleteDialogOpen(true);
  };

  const handleDeleteConfirm = () => {
    if (deletingId) {
      deleteInvoice.mutate(deletingId);
    }
    setDeleteDialogOpen(false);
    setDeletingId(null);
  };

  const handleDeleteCancel = () => {
    setDeleteDialogOpen(false);
    setDeletingId(null);
  };

  const handleSubmit = (data: CreateInvoiceRequest) => {
    if (editingInvoice) {
      updateInvoice.mutate({ id: editingInvoice.id, ...data });
    } else {
      createInvoice.mutate(data);
    }
    setDialogOpen(false);
    setEditingInvoice(null);
  };

  if (invoicesLoading || companiesLoading || clientsLoading) {
    return (
      <Box sx={{ display: 'flex', justifyContent: 'center', mt: 4 }}>
        <CircularProgress />
      </Box>
    );
  }

  return (
    <>
      <Box
        sx={{
          display: 'flex',
          justifyContent: 'space-between',
          alignItems: 'center',
          mb: 4,
        }}
      >
        <SectionTitle>{t('pages.invoices.title')}</SectionTitle>
        <GeneralButton onClick={handleCreate} disabled={!companies?.length || !clients?.length}>
          {t('pages.invoices.addButton', 'Add Invoice')}
        </GeneralButton>
      </Box>

      <CrudTable
        data={(invoices || []) as unknown as Record<string, unknown>[]}
        columns={columns}
        onEdit={handleEdit}
        onDelete={handleDeleteClick}
        emptyMessage={t('pages.invoices.empty', 'No invoices yet. Create your first invoice.')}
      />

      <InvoiceForm
        open={dialogOpen}
        onClose={() => setDialogOpen(false)}
        onSubmit={handleSubmit}
        invoice={editingInvoice || undefined}
        companies={companies || []}
        clients={clients || []}
        isEdit={!!editingInvoice}
      />

      <ConfirmDialog
        open={deleteDialogOpen}
        onClose={handleDeleteCancel}
        onConfirm={handleDeleteConfirm}
        title={t('pages.invoices.deleteTitle', 'Delete Invoice')}
        message={t('pages.invoices.deleteMessage', 'Are you sure you want to delete this invoice? This action cannot be undone.')}
        confirmText={t('common.delete', 'Delete')}
        cancelText={t('common.cancel', 'Cancel')}
      />
    </>
  );
};

export default InvoicesPage;
