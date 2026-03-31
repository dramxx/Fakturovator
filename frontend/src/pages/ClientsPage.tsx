import { useState } from 'react';
import SectionTitle from '../components/SectionTitle';
import GeneralButton from '../components/GeneralButton';
import CrudTable from '../components/CrudTable';
import CrudDialog from '../components/CrudDialog';
import ConfirmDialog from '../components/ConfirmDialog';
import { Box, CircularProgress } from '@mui/material';
import { useTranslation } from 'react-i18next';
import { useClients, useCreateClient, useUpdateClient, useDeleteClient } from '../api/clientApi';
import { Client } from '../types';

const clientFields = [
  { name: 'businessName', label: 'Business Name', required: true, xs: 12 },
  { name: 'street', label: 'Street', xs: 12, sm: 6 },
  { name: 'city', label: 'City', xs: 12, sm: 6 },
  { name: 'zip', label: 'ZIP', xs: 12, sm: 4 },
  { name: 'state', label: 'State', xs: 12, sm: 4 },
  { name: 'companyIdICO', label: 'IČO', xs: 12, sm: 4 },
  { name: 'taxNumberDIC', label: 'DIČ', xs: 12, sm: 6 },
  { name: 'vatIdICDPH', label: 'IČ DPH', xs: 12, sm: 6 },
  { name: 'email', label: 'Email', type: 'email', xs: 12, sm: 6 },
  { name: 'details', label: 'Details', multiline: true, rows: 2, xs: 12 },
  { name: 'deliveryBusinessName', label: 'Delivery Business Name', xs: 12, sm: 6 },
  { name: 'deliveryStreet', label: 'Delivery Street', xs: 12, sm: 6 },
  { name: 'deliveryCity', label: 'Delivery City', xs: 12, sm: 6 },
  { name: 'deliveryZIP', label: 'Delivery ZIP', xs: 12, sm: 4 },
  { name: 'deliveryState', label: 'Delivery State', xs: 12, sm: 4 },
  { name: 'totalDiscountPercent', label: 'Default Discount %', type: 'number', defaultValue: 0, xs: 12, sm: 4, inputProps: { min: 0, max: 100 } },
  { name: 'dueDateDays', label: 'Due Date Days', type: 'number', defaultValue: 15, xs: 12, sm: 4, inputProps: { min: 0 } },
  { name: 'defaultPriceLevel', label: 'Default Price Level', xs: 12, sm: 4 },
  { name: 'defaultPaymentMethod', label: 'Default Payment Method', xs: 12, sm: 6 },
  { name: 'defaultLanguage', label: 'Default Language', xs: 12, sm: 6 },
  { name: 'defaultCurrency', label: 'Default Currency', xs: 12, sm: 6 },
  { name: 'noteAboveItems', label: 'Note Above Items', multiline: true, rows: 2, xs: 12 },
  { name: 'noteBelowItems', label: 'Note Below Items', multiline: true, rows: 2, xs: 12 },
];

const ClientsPage = () => {
  const { t } = useTranslation();
  const { data: clients, isLoading } = useClients();
  const createClient = useCreateClient();
  const updateClient = useUpdateClient();
  const deleteClient = useDeleteClient();

  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingClient, setEditingClient] = useState<Client | null>(null);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [deletingId, setDeletingId] = useState<number | null>(null);

  const columns = [
    { key: 'businessName', label: 'Name' },
    { key: 'email', label: 'Email' },
    { key: 'companyIdICO', label: 'IČO' },
  ];

  const handleCreate = () => {
    setEditingClient(null);
    setDialogOpen(true);
  };

  const handleEdit = (client: Client) => {
    setEditingClient(client);
    setDialogOpen(true);
  };

  const handleDeleteClick = (id: number) => {
    setDeletingId(id);
    setDeleteDialogOpen(true);
  };

  const handleDeleteConfirm = () => {
    if (deletingId) {
      deleteClient.mutate(deletingId);
    }
    setDeleteDialogOpen(false);
    setDeletingId(null);
  };

  const handleDeleteCancel = () => {
    setDeleteDialogOpen(false);
    setDeletingId(null);
  };

  const handleSubmit = (data: Record<string, unknown>) => {
    if (editingClient) {
      updateClient.mutate({ id: editingClient.id, ...data });
    } else {
      createClient.mutate(data);
    }
    setDialogOpen(false);
    setEditingClient(null);
  };

  if (isLoading) {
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
        <SectionTitle>{t('pages.clients.title')}</SectionTitle>
        <GeneralButton onClick={handleCreate}>
          {t('pages.clients.addButton', 'Add Client')}
        </GeneralButton>
      </Box>

      <CrudTable
        data={(clients || []) as unknown as Record<string, unknown>[]}
        columns={columns}
        onEdit={handleEdit}
        onDelete={handleDeleteClick}
        emptyMessage={t('pages.clients.empty', 'No clients yet. Add your first client.')}
      />

      <CrudDialog
        open={dialogOpen}
        onClose={() => setDialogOpen(false)}
        onSubmit={handleSubmit}
        title={editingClient ? t('pages.clients.editTitle', 'Edit Client') : t('pages.clients.createTitle', 'Add Client')}
        fields={clientFields}
        initialData={editingClient || {}}
        submitLabel={editingClient ? 'Update' : 'Create'}
      />

      <ConfirmDialog
        open={deleteDialogOpen}
        onClose={handleDeleteCancel}
        onConfirm={handleDeleteConfirm}
        title={t('pages.clients.deleteTitle', 'Delete Client')}
        message={t('pages.clients.deleteMessage', 'Are you sure you want to delete this client? This action cannot be undone.')}
        confirmText={t('common.delete', 'Delete')}
        cancelText={t('common.cancel', 'Cancel')}
      />
    </>
  );
};

export default ClientsPage;
