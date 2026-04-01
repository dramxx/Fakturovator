import { useState } from 'react';
import { useNavigate, useLocation, Link as RouterLink } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { Box, TextField, Button, Typography, Paper, Link, Alert } from '@mui/material';
import { useAuth } from '../context/AuthContext';
import { getColor } from '../theme/colors';

export const LoginPage = () => {
  const { t } = useTranslation();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const { login } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  const from = (location.state as { from?: Location })?.from?.pathname || '/invoices';

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setIsLoading(true);

    try {
      await login(email, password);
      navigate(from, { replace: true });
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : t('auth.loginFailed');
      setError(message);
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <Box
      sx={{
        minHeight: '100vh',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        backgroundColor: getColor('background.light'),
        backgroundImage: `linear-gradient(135deg, ${getColor('primary.blue')} 0%, ${getColor('secondary.blue')} 100%)`,
        backgroundAttachment: 'fixed',
      }}
    >
      <Paper
        elevation={6}
        sx={{
          p: 4,
          width: '100%',
          maxWidth: 400,
          backdropFilter: 'blur(10px)',
        }}
      >
        <Typography variant="h5" component="h1" gutterBottom align="center" sx={{ fontWeight: 'bold' }}>
          {t('auth.signIn')}
        </Typography>
        
        <Typography variant="body2" color="text.secondary" align="center" sx={{ mb: 3 }}>
          {t('auth.loginSubtitle')}
        </Typography>

        {error && (
          <Alert severity="error" sx={{ mb: 2 }}>
            {error}
          </Alert>
        )}

        <form onSubmit={handleSubmit}>
          <TextField
            fullWidth
            label={t('auth.email')}
            type="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            margin="normal"
            required
            autoComplete="email"
          />
          <TextField
            fullWidth
            label={t('auth.password')}
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            margin="normal"
            required
            autoComplete="current-password"
          />
          <Box sx={{ display: 'flex', gap: 2, mt: 3, mb: 2 }}>
            <Button
              fullWidth
              variant="outlined"
              onClick={() => navigate('/')}
              sx={{
                borderColor: getColor('primary.blue'),
                color: getColor('primary.blue'),
              }}
            >
              {t('common.cancel')}
            </Button>
            <Button
              fullWidth
              type="submit"
              variant="contained"
              disabled={isLoading}
              sx={{
                backgroundColor: getColor('primary.blue'),
                '&:hover': {
                  backgroundColor: getColor('secondary.blue'),
                },
              }}
            >
              {isLoading ? t('auth.signingIn') : t('auth.signIn')}
            </Button>
          </Box>
        </form>

        <Typography variant="body2" align="center">
          {t('auth.noAccount')}{' '}
          <Link component={RouterLink} to="/register">
            {t('auth.registerHere')}
          </Link>
        </Typography>
      </Paper>
    </Box>
  );
};