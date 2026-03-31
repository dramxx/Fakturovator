import { useState, ReactNode } from 'react';
import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Button,
  TextField,
  Grid,
  Switch,
  FormControlLabel,
  Box,
  IconButton,
} from '@mui/material';
import CloseIcon from '@mui/icons-material/Close';

interface FormField {
  name: string;
  label: string;
  type?: 'text' | 'email' | 'number' | 'boolean' | 'select';
  required?: boolean;
  defaultValue?: unknown;
  options?: { value: string; label: string }[];
  group?: string;
  multiline?: boolean;
  rows?: number;
  inputProps?: Record<string, unknown>;
  xs?: number;
  sm?: number;
}

interface CrudDialogProps {
  open: boolean;
  onClose: () => void;
  onSubmit: (data: Record<string, unknown>) => void;
  title: string;
  fields: FormField[];
  initialData?: Record<string, unknown>;
  submitLabel?: string;
}

const CrudDialog = ({
  open,
  onClose,
  onSubmit,
  title,
  fields,
  initialData = {},
  submitLabel = 'Save',
}: CrudDialogProps) => {
  const [formData, setFormData] = useState<Record<string, unknown>>(initialData);

  const handleChange = (field: string, value: unknown) => {
    setFormData(prev => ({ ...prev, [field]: value }));
  };

  const handleSubmit = () => {
    onSubmit(formData);
    setFormData({});
  };

  const handleClose = () => {
    setFormData({});
    onClose();
  };

  const renderField = (field: FormField) => {
    const value = formData[field.name] ?? field.defaultValue ?? '';

    if (field.type === 'boolean') {
      return (
        <FormControlLabel
          control={
            <Switch
              checked={!!value}
              onChange={e => handleChange(field.name, e.target.checked)}
            />
          }
          label={field.label}
        />
      );
    }

    if (field.type === 'number') {
      return (
        <TextField
          fullWidth
          label={field.label}
          type="number"
          value={value}
          onChange={e => handleChange(field.name, parseFloat(e.target.value) || 0)}
          inputProps={field.inputProps}
        />
      );
    }

    if (field.type === 'select') {
      return (
        <TextField
          fullWidth
          select
          label={field.label}
          value={value as string}
          onChange={e => handleChange(field.name, e.target.value)}
          SelectProps={{ native: true }}
        >
          {field.options?.map(opt => (
            <option key={opt.value} value={opt.value}>
              {opt.label}
            </option>
          ))}
        </TextField>
      );
    }

    return (
      <TextField
        fullWidth
        label={field.label}
        type={field.type || 'text'}
        value={value as string}
        onChange={e => handleChange(field.name, e.target.value)}
        multiline={field.multiline}
        rows={field.rows || 1}
        required={field.required}
      />
    );
  };

  const groupedFields = fields.reduce<Record<string, FormField[]>>((acc, field) => {
    const group = field.group || 'default';
    if (!acc[group]) acc[group] = [];
    acc[group].push(field);
    return acc;
  }, {});

  return (
    <Dialog open={open} onClose={handleClose} maxWidth="md" fullWidth>
      <DialogTitle sx={{ m: 0, p: 2 }}>
        {title}
        <IconButton
          aria-label="close"
          onClick={handleClose}
          sx={{
            position: 'absolute',
            right: 8,
            top: 8,
            color: 'grey.500',
          }}
        >
          <CloseIcon />
        </IconButton>
      </DialogTitle>
      <DialogContent dividers>
        <Box sx={{ pt: 1 }}>
          {Object.entries(groupedFields).map(([group, groupFields]) => (
            <Box key={group} sx={{ mb: group !== 'default' ? 3 : 0 }}>
              {group !== 'default' && (
                <Box sx={{ mb: 2, fontWeight: 'bold', color: 'text.secondary' }}>
                  {group}
                </Box>
              )}
              <Grid container spacing={2}>
                {groupFields.map(field => (
                  <Grid
                    item
                    xs={field.xs || 12}
                    sm={field.sm || 6}
                    key={field.name}
                  >
                    {renderField(field)}
                  </Grid>
                ))}
              </Grid>
            </Box>
          ))}
        </Box>
      </DialogContent>
      <DialogActions>
        <Button onClick={handleClose}>Cancel</Button>
        <Button onClick={handleSubmit} variant="contained">
          {submitLabel}
        </Button>
      </DialogActions>
    </Dialog>
  );
};

export default CrudDialog;
