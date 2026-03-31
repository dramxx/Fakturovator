import {
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Paper,
  IconButton,
  Typography,
  Box,
} from '@mui/material';
import DeleteIcon from '@mui/icons-material/Delete';
import EditIcon from '@mui/icons-material/Edit';
import VisibilityIcon from '@mui/icons-material/Visibility';

interface TableColumn {
  key: string;
  label: string;
  render?: (value: unknown, row: Record<string, unknown>) => React.ReactNode;
  align?: 'left' | 'center' | 'right';
}

interface CrudTableProps {
  data: Record<string, unknown>[];
  columns: TableColumn[];
  onEdit?: (item: Record<string, unknown>) => void;
  onDelete?: (id: number) => void;
  onView?: (item: Record<string, unknown>) => void;
  emptyMessage?: string;
  title?: string;
}

const CrudTable = ({ 
  data, 
  columns, 
  onEdit, 
  onDelete, 
  onView, 
  emptyMessage,
  title 
}: CrudTableProps) => {
  if (!data || data.length === 0) {
    return (
      <Box sx={{ mt: 4 }}>
        <Typography variant="body1" color="text.secondary" align="center">
          {emptyMessage || 'No data available'}
        </Typography>
      </Box>
    );
  }

  return (
    <Box sx={{ mt: 4 }}>
      {title && (
        <Typography variant="h5" component="h2" gutterBottom>
          {title}
        </Typography>
      )}
      <TableContainer component={Paper}>
        <Table>
          <TableHead>
            <TableRow>
              {columns.map(col => (
                <TableCell key={col.key} align={col.align || 'left'}>
                  {col.label}
                </TableCell>
              ))}
              {(onEdit || onDelete || onView) && (
                <TableCell align="center">Actions</TableCell>
              )}
            </TableRow>
          </TableHead>
          <TableBody>
            {data.map(item => (
              <TableRow key={item.id as number}>
                {columns.map(col => (
                  <TableCell key={col.key} align={col.align || 'left'}>
                    {col.render ? col.render(item[col.key], item) : (item[col.key] as React.ReactNode)}
                  </TableCell>
                ))}
                {(onEdit || onDelete || onView) && (
                  <TableCell align="center">
                    {onView && (
                      <IconButton
                        color="primary"
                        onClick={() => onView(item)}
                        aria-label="View"
                      >
                        <VisibilityIcon />
                      </IconButton>
                    )}
                    {onEdit && (
                      <IconButton
                        color="secondary"
                        onClick={() => onEdit(item)}
                        aria-label="Edit"
                      >
                        <EditIcon />
                      </IconButton>
                    )}
                    {onDelete && (
                      <IconButton
                        color="error"
                        onClick={() => onDelete(item.id as number)}
                        aria-label="Delete"
                      >
                        <DeleteIcon />
                      </IconButton>
                    )}
                  </TableCell>
                )}
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </TableContainer>
    </Box>
  );
};

export default CrudTable;
