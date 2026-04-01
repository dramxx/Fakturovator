import { useState, useEffect, useMemo } from 'react';
import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Button,
  TextField,
  Grid,
  Box,
  IconButton,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Paper,
  Typography,
  Select,
  MenuItem,
  FormControl,
  InputLabel,
} from '@mui/material';
import CloseIcon from '@mui/icons-material/Close';
import AddIcon from '@mui/icons-material/Add';
import DeleteIcon from '@mui/icons-material/Delete';
import { Company, Client, Invoice, InvoiceItem, CreateInvoiceRequest } from '../types';

interface InvoiceFormProps {
  open: boolean;
  onClose: () => void;
  onSubmit: (data: CreateInvoiceRequest) => void;
  invoice?: Invoice;
  companies: Company[];
  clients: Client[];
  isEdit: boolean;
}

interface InvoiceLineItem {
  itemDescription: string;
  unit: string;
  quantity: number;
  pricePerUnit: number;
  vatRate: number;
}

const emptyItem: InvoiceLineItem = {
  itemDescription: '',
  unit: 'ks',
  quantity: 1,
  pricePerUnit: 0,
  vatRate: 20,
};

const InvoiceForm = ({ open, onClose, onSubmit, invoice, companies, clients, isEdit }: InvoiceFormProps) => {
  const [formData, setFormData] = useState({
    invoiceNumber: '',
    invoiceType: 'Invoice',
    dateOfIssue: new Date().toISOString().split('T')[0],
    dateOfDelivery: '',
    dueDate: '',
    orderNumber: '',
    serviceOrSymbol: '',
    currency: 'EUR',
    paymentMethod: 'bank transfer',
    alreadyPaid: 0,
    alreadyPaidCurrency: 'EUR',
    discountPercent: 0,
    displayMessage: '',
    language: 'sk',
    noteAboveItems: '',
    noteBeforeItems: '',
    internalNote: '',
    issuedBy: '',
    labels: '',
    invoiceStyle: 'classic',
    supplierCompanyId: '',
    customerClientId: '',
    items: [{ ...emptyItem }],
  });

  useEffect(() => {
    if (invoice) {
      setFormData({
        ...invoice,
        dateOfIssue: invoice.dateOfIssue?.split('T')[0] || '',
        dateOfDelivery: invoice.dateOfDelivery?.split('T')[0] || '',
        dueDate: invoice.dueDate?.split('T')[0] || '',
        supplierCompanyId: invoice.supplierCompanyId || '',
        customerClientId: invoice.customerClientId || '',
        items: invoice.items?.length > 0 ? invoice.items : [{ ...emptyItem }],
      });
    } else {
      setFormData({
        invoiceNumber: '',
        invoiceType: 'Invoice',
        dateOfIssue: new Date().toISOString().split('T')[0],
        dateOfDelivery: '',
        dueDate: '',
        orderNumber: '',
        serviceOrSymbol: '',
        currency: 'EUR',
        paymentMethod: 'bank transfer',
        alreadyPaid: 0,
        alreadyPaidCurrency: 'EUR',
        discountPercent: 0,
        displayMessage: '',
        language: 'sk',
        noteAboveItems: '',
        noteBeforeItems: '',
        internalNote: '',
        issuedBy: '',
        labels: '',
        invoiceStyle: 'classic',
        supplierCompanyId: '',
        customerClientId: '',
        items: [{ ...emptyItem }],
      });
    }
  }, [invoice, open]);

  // Apply client defaults when client is selected
  useEffect(() => {
    if (formData.customerClientId && clients?.length > 0 && !invoice) {
      const selectedClient = clients.find(c => String(c.id) === String(formData.customerClientId));
      if (selectedClient) {
        setFormData(prev => ({
          ...prev,
          currency: prev.currency || selectedClient.defaultCurrency || 'EUR',
          paymentMethod: prev.paymentMethod || selectedClient.defaultPaymentMethod || 'bank transfer',
          discountPercent: prev.discountPercent || selectedClient.totalDiscountPercent || 0,
          noteAboveItems: prev.noteAboveItems || selectedClient.noteAboveItems || '',
          noteBelowItems: prev.noteBelowItems || selectedClient.noteBelowItems || '',
        }));
      }
    }
  }, [formData.customerClientId, clients, invoice]);

  const handleChange = (field: string, value: unknown) => {
    setFormData(prev => ({ ...prev, [field]: value }));
  };

  const handleItemChange = (index: number, field: string, value: unknown) => {
    const newItems = [...formData.items];
    newItems[index] = { ...newItems[index], [field]: value };
    setFormData(prev => ({ ...prev, items: newItems }));
  };

  const addItem = () => {
    setFormData(prev => ({
      ...prev,
      items: [...prev.items, { ...emptyItem }],
    }));
  };

  const removeItem = (index: number) => {
    if (formData.items.length > 1) {
      const newItems = formData.items.filter((_, i) => i !== index);
      setFormData(prev => ({ ...prev, items: newItems }));
    }
  };

  const handleSubmit = () => {
    const supplierId = parseInt(formData.supplierCompanyId);
    const clientId = parseInt(formData.customerClientId);

    if (isNaN(supplierId) || isNaN(clientId)) {
      return;
    }

    const submitData = {
      ...formData,
      dateOfIssue: formData.dateOfIssue ? new Date(formData.dateOfIssue) : new Date(),
      dateOfDelivery: formData.dateOfDelivery ? new Date(formData.dateOfDelivery) : null,
      dueDate: formData.dueDate ? new Date(formData.dueDate) : null,
      supplierCompanyId: supplierId,
      customerClientId: clientId,
      alreadyPaid: parseFloat(String(formData.alreadyPaid)) || 0,
      discountPercent: parseFloat(String(formData.discountPercent)) || 0,
      items: formData.items.map(item => ({
        itemDescription: item.itemDescription,
        unit: item.unit,
        quantity: item.quantity,
        pricePerUnit: item.pricePerUnit,
        vatRate: item.vatRate,
      })),
    };
    onSubmit(submitData as CreateInvoiceRequest);
  };

  const calculateLineTotal = (item: InvoiceLineItem) => {
    return (item.quantity || 0) * (item.pricePerUnit || 0);
  };

  const calculateLineVat = (item: InvoiceLineItem) => {
    return calculateLineTotal(item) * (item.vatRate || 0) / 100;
  };

  const calculateTotals = () => {
    let subtotal = 0;
    let totalVat = 0;
    formData.items.forEach(item => {
      subtotal += calculateLineTotal(item);
      totalVat += calculateLineVat(item);
    });
    if (formData.discountPercent > 0) {
      subtotal -= subtotal * formData.discountPercent / 100;
    }
    return {
      subtotal: subtotal.toFixed(2),
      totalVat: totalVat.toFixed(2),
      totalWithVat: (subtotal + totalVat).toFixed(2),
    };
  };

  const totals = useMemo(calculateTotals, [formData.items, formData.discountPercent]);

  const invoiceTypes = ['Invoice', 'Proforma', 'Credit note', 'Advance invoice'];
  const currencies = ['EUR', 'USD', 'CZK', 'GBP'];
  const paymentMethods = ['bank transfer', 'cash', 'card', 'cash on delivery'];
  const languages = ['sk', 'en', 'de', 'cs'];

  return (
    <Dialog open={open} onClose={onClose} maxWidth="lg" fullWidth>
      <DialogTitle sx={{ m: 0, p: 2 }}>
        {isEdit ? 'Edit Invoice' : 'Create Invoice'}
        <IconButton
          aria-label="close"
          onClick={onClose}
          sx={{ position: 'absolute', right: 8, top: 8, color: 'grey.500' }}
        >
          <CloseIcon />
        </IconButton>
      </DialogTitle>
      <DialogContent dividers>
        <Box sx={{ pt: 1 }}>
          <Grid container spacing={2}>
            <Grid item xs={12} sm={6}>
              <FormControl fullWidth>
                <InputLabel>Supplier (Company)</InputLabel>
                <Select
                  value={formData.supplierCompanyId}
                  label="Supplier (Company)"
                  onChange={e => handleChange('supplierCompanyId', e.target.value)}
                >
                  {companies?.map(c => (
                    <MenuItem key={c.id} value={c.id}>{c.businessName}</MenuItem>
                  ))}
                </Select>
              </FormControl>
            </Grid>
            <Grid item xs={12} sm={6}>
              <FormControl fullWidth>
                <InputLabel>Customer (Client)</InputLabel>
                <Select
                  value={formData.customerClientId}
                  label="Customer (Client)"
                  onChange={e => handleChange('customerClientId', e.target.value)}
                >
                  {clients?.map(c => (
                    <MenuItem key={c.id} value={c.id}>{c.businessName}</MenuItem>
                  ))}
                </Select>
              </FormControl>
            </Grid>
            <Grid item xs={12} sm={3}>
              <TextField
                fullWidth
                label="Invoice Number"
                value={formData.invoiceNumber}
                onChange={e => handleChange('invoiceNumber', e.target.value)}
              />
            </Grid>
            <Grid item xs={12} sm={3}>
              <FormControl fullWidth>
                <InputLabel>Invoice Type</InputLabel>
                <Select
                  value={formData.invoiceType}
                  label="Invoice Type"
                  onChange={e => handleChange('invoiceType', e.target.value)}
                >
                  {invoiceTypes.map(t => <MenuItem key={t} value={t}>{t}</MenuItem>)}
                </Select>
              </FormControl>
            </Grid>
            <Grid item xs={12} sm={3}>
              <TextField
                fullWidth
                label="Date of Issue"
                type="date"
                value={formData.dateOfIssue}
                onChange={e => handleChange('dateOfIssue', e.target.value)}
                InputLabelProps={{ shrink: true }}
              />
            </Grid>
            <Grid item xs={12} sm={3}>
              <TextField
                fullWidth
                label="Date of Delivery"
                type="date"
                value={formData.dateOfDelivery}
                onChange={e => handleChange('dateOfDelivery', e.target.value)}
                InputLabelProps={{ shrink: true }}
              />
            </Grid>
            <Grid item xs={12} sm={3}>
              <TextField
                fullWidth
                label="Due Date"
                type="date"
                value={formData.dueDate}
                onChange={e => handleChange('dueDate', e.target.value)}
                InputLabelProps={{ shrink: true }}
              />
            </Grid>
            <Grid item xs={12} sm={3}>
              <TextField
                fullWidth
                label="Order Number"
                value={formData.orderNumber}
                onChange={e => handleChange('orderNumber', e.target.value)}
              />
            </Grid>
            <Grid item xs={12} sm={3}>
              <TextField
                fullWidth
                label="Variable Symbol"
                value={formData.serviceOrSymbol}
                onChange={e => handleChange('serviceOrSymbol', e.target.value)}
              />
            </Grid>
            <Grid item xs={12} sm={3}>
              <FormControl fullWidth>
                <InputLabel>Currency</InputLabel>
                <Select
                  value={formData.currency}
                  label="Currency"
                  onChange={e => handleChange('currency', e.target.value)}
                >
                  {currencies.map(c => <MenuItem key={c} value={c}>{c}</MenuItem>)}
                </Select>
              </FormControl>
            </Grid>
            <Grid item xs={12} sm={3}>
              <FormControl fullWidth>
                <InputLabel>Payment Method</InputLabel>
                <Select
                  value={formData.paymentMethod}
                  label="Payment Method"
                  onChange={e => handleChange('paymentMethod', e.target.value)}
                >
                  {paymentMethods.map(p => <MenuItem key={p} value={p}>{p}</MenuItem>)}
                </Select>
              </FormControl>
            </Grid>
            <Grid item xs={12} sm={3}>
              <TextField
                fullWidth
                label="Already Paid"
                type="number"
                value={formData.alreadyPaid}
                onChange={e => handleChange('alreadyPaid', e.target.value)}
              />
            </Grid>
            <Grid item xs={12} sm={3}>
              <TextField
                fullWidth
                label="Discount %"
                type="number"
                value={formData.discountPercent}
                onChange={e => handleChange('discountPercent', e.target.value)}
                inputProps={{ min: 0, max: 100 }}
              />
            </Grid>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                label="Issued By"
                value={formData.issuedBy}
                onChange={e => handleChange('issuedBy', e.target.value)}
              />
            </Grid>
            <Grid item xs={12} sm={6}>
              <FormControl fullWidth>
                <InputLabel>Language</InputLabel>
                <Select
                  value={formData.language}
                  label="Language"
                  onChange={e => handleChange('language', e.target.value)}
                >
                  {languages.map(l => <MenuItem key={l} value={l}>{l.toUpperCase()}</MenuItem>)}
                </Select>
              </FormControl>
            </Grid>
            <Grid item xs={12}>
              <TextField
                fullWidth
                label="Note Above Items"
                multiline
                rows={2}
                value={formData.noteAboveItems}
                onChange={e => handleChange('noteAboveItems', e.target.value)}
              />
            </Grid>
            <Grid item xs={12}>
              <TextField
                fullWidth
                label="Note Before Items"
                multiline
                rows={2}
                value={formData.noteBeforeItems}
                onChange={e => handleChange('noteBeforeItems', e.target.value)}
              />
            </Grid>
            <Grid item xs={12}>
              <TextField
                fullWidth
                label="Internal Note"
                multiline
                rows={2}
                value={formData.internalNote}
                onChange={e => handleChange('internalNote', e.target.value)}
              />
            </Grid>
          </Grid>

          <Typography variant="h6" sx={{ mt: 3, mb: 2 }}>Invoice Items</Typography>
          <TableContainer component={Paper}>
            <Table size="small">
              <TableHead>
                <TableRow>
                  <TableCell>Description</TableCell>
                  <TableCell>Unit</TableCell>
                  <TableCell>Qty</TableCell>
                  <TableCell>Price</TableCell>
                  <TableCell>VAT %</TableCell>
                  <TableCell>Total</TableCell>
                  <TableCell>VAT</TableCell>
                  <TableCell>Total+VAT</TableCell>
                  <TableCell></TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                {formData.items.map((item, index) => (
                  <TableRow key={index}>
                    <TableCell>
                      <TextField
                        fullWidth
                        size="small"
                        value={item.itemDescription}
                        onChange={e => handleItemChange(index, 'itemDescription', e.target.value)}
                      />
                    </TableCell>
                    <TableCell>
                      <TextField
                        size="small"
                        value={item.unit}
                        onChange={e => handleItemChange(index, 'unit', e.target.value)}
                        sx={{ width: 60 }}
                      />
                    </TableCell>
                    <TableCell>
                      <TextField
                        type="number"
                        size="small"
                        value={item.quantity}
                        onChange={e => handleItemChange(index, 'quantity', parseFloat(e.target.value) || 0)}
                        sx={{ width: 60 }}
                      />
                    </TableCell>
                    <TableCell>
                      <TextField
                        type="number"
                        size="small"
                        value={item.pricePerUnit}
                        onChange={e => handleItemChange(index, 'pricePerUnit', parseFloat(e.target.value) || 0)}
                        sx={{ width: 80 }}
                      />
                    </TableCell>
                    <TableCell>
                      <TextField
                        type="number"
                        size="small"
                        value={item.vatRate}
                        onChange={e => handleItemChange(index, 'vatRate', parseFloat(e.target.value) || 0)}
                        inputProps={{ min: 0, max: 100, step: 0.01 }}
                        sx={{ width: 70 }}
                      />
                    </TableCell>
                    <TableCell>{calculateLineTotal(item).toFixed(2)}</TableCell>
                    <TableCell>{calculateLineVat(item).toFixed(2)}</TableCell>
                    <TableCell>{(calculateLineTotal(item) + calculateLineVat(item)).toFixed(2)}</TableCell>
                    <TableCell>
                      <IconButton
                        size="small"
                        color="error"
                        onClick={() => removeItem(index)}
                        disabled={formData.items.length === 1}
                      >
                        <DeleteIcon />
                      </IconButton>
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </TableContainer>
          <Button
            startIcon={<AddIcon />}
            onClick={addItem}
            sx={{ mt: 1 }}
          >
            Add Item
          </Button>

          <Box sx={{ mt: 2, textAlign: 'right' }}>
            <Typography>Subtotal: {totals.subtotal} {formData.currency}</Typography>
            <Typography>VAT: {totals.totalVat} {formData.currency}</Typography>
            <Typography variant="h6">Total: {totals.totalWithVat} {formData.currency}</Typography>
          </Box>
        </Box>
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose}>Cancel</Button>
        <Button onClick={handleSubmit} variant="contained">
          {isEdit ? 'Update' : 'Create'}
        </Button>
      </DialogActions>
    </Dialog>
  );
};

export default InvoiceForm;
