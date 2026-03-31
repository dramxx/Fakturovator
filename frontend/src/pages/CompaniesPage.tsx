import { useState } from 'react';
import SectionTitle from '../components/SectionTitle';
import GeneralButton from '../components/GeneralButton';
import CrudTable from '../components/CrudTable';
import CrudDialog from '../components/CrudDialog';
import ConfirmDialog from '../components/ConfirmDialog';
import { Box, CircularProgress } from '@mui/material';
import { useTranslation } from 'react-i18next';
import { useCompanies, useCreateCompany, useUpdateCompany, useDeleteCompany } from '../api/companyApi';
import { Company } from '../types';

const companyFields = [
  { name: 'businessName', label: 'Business Name', required: true, xs: 12 },
  { name: 'street', label: 'Street', xs: 12, sm: 6 },
  { name: 'city', label: 'City', xs: 12, sm: 6 },
  { name: 'zip', label: 'ZIP', xs: 12, sm: 4 },
  { name: 'state', label: 'State', xs: 12, sm: 4 },
  { name: 'companyIdICO', label: 'IČO', xs: 12, sm: 4 },
  { name: 'taxNumberDIC', label: 'DIČ', xs: 12, sm: 6 },
  { name: 'vatIdICDPH', label: 'IČ DPH', xs: 12, sm: 6 },
  { name: 'vatPayer', label: 'VAT Payer', type: 'boolean', defaultValue: false, xs: 12 },
  { name: 'phone', label: 'Phone', xs: 12, sm: 6 },
  { name: 'email', label: 'Email', type: 'email', xs: 12, sm: 6 },
  { name: 'website', label: 'Website', xs: 12, sm: 6 },
  { name: 'defaultBankAccount', label: 'Default Bank Account', xs: 12, sm: 6 },
  { name: 'issuedBy', label: 'Issued By', xs: 12, sm: 6 },
  { name: 'noteAboveItems', label: 'Note Above Items', multiline: true, rows: 2, xs: 12 },
  { name: 'noteBelowItems', label: 'Note Below Items', multiline: true, rows: 2, xs: 12 },
  { name: 'details', label: 'Details', multiline: true, rows: 3, xs: 12 },
];

const CompaniesPage = () => {
  const { t } = useTranslation();
  const { data: companies, isLoading } = useCompanies();
  const createCompany = useCreateCompany();
  const updateCompany = useUpdateCompany();
  const deleteCompany = useDeleteCompany();

  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingCompany, setEditingCompany] = useState<Company | null>(null);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [deletingId, setDeletingId] = useState<number | null>(null);

  const columns = [
    { key: 'businessName', label: 'Name' },
    { key: 'email', label: 'Email' },
    { key: 'phone', label: 'Phone' },
    { key: 'companyIdICO', label: 'IČO' },
  ];

  const handleCreate = () => {
    setEditingCompany(null);
    setDialogOpen(true);
  };

  const handleEdit = (company: Company) => {
    setEditingCompany(company);
    setDialogOpen(true);
  };

  const handleDeleteClick = (id: number) => {
    setDeletingId(id);
    setDeleteDialogOpen(true);
  };

  const handleDeleteConfirm = () => {
    if (deletingId) {
      deleteCompany.mutate(deletingId);
    }
    setDeleteDialogOpen(false);
    setDeletingId(null);
  };

  const handleDeleteCancel = () => {
    setDeleteDialogOpen(false);
    setDeletingId(null);
  };

  const handleSubmit = (data: Record<string, unknown>) => {
    if (editingCompany) {
      updateCompany.mutate({ id: editingCompany.id, ...data });
    } else {
      createCompany.mutate(data);
    }
    setDialogOpen(false);
    setEditingCompany(null);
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
        <SectionTitle>{t('pages.companies.title')}</SectionTitle>
        <GeneralButton onClick={handleCreate}>
          {t('pages.companies.addButton', 'Add Company')}
        </GeneralButton>
      </Box>

      <CrudTable
        data={(companies || []) as unknown as Record<string, unknown>[]}
        columns={columns}
        onEdit={handleEdit}
        onDelete={handleDeleteClick}
        emptyMessage={t('pages.companies.empty', 'No companies yet. Add your first company.')}
      />

      <CrudDialog
        open={dialogOpen}
        onClose={() => setDialogOpen(false)}
        onSubmit={handleSubmit}
        title={editingCompany ? t('pages.companies.editTitle', 'Edit Company') : t('pages.companies.createTitle', 'Add Company')}
        fields={companyFields}
        initialData={editingCompany || {}}
        submitLabel={editingCompany ? 'Update' : 'Create'}
      />

      <ConfirmDialog
        open={deleteDialogOpen}
        onClose={handleDeleteCancel}
        onConfirm={handleDeleteConfirm}
        title={t('pages.companies.deleteTitle', 'Delete Company')}
        message={t('pages.companies.deleteMessage', 'Are you sure you want to delete this company? This action cannot be undone.')}
        confirmText={t('common.delete', 'Delete')}
        cancelText={t('common.cancel', 'Cancel')}
      />
    </>
  );
};

export default CompaniesPage;
