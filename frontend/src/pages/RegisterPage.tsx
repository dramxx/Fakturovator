import { useState } from 'react';
import { useNavigate, Link as RouterLink } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { Box, TextField, Button, Typography, Paper, Link, Alert } from '@mui/material';
import { useAuth } from '../context/AuthContext';
import { getColor } from '../theme/colors';

export const RegisterPage = () => {
  const { t } = useTranslation();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [error, setError] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const { register } = useAuth();
  const navigate = useNavigate();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');

    if (password !== confirmPassword) {
      setError(t('auth.passwordMismatch'));
      return;
    }

    if (password.length < 8) {
      setError(t('auth.passwordTooShort'));
      return;
    }

    const hasUpperCase = /[A-Z]/.test(password);
    const hasLowerCase = /[a-z]/.test(password);
    const hasNumbers = /\d/.test(password);

    if (!hasUpperCase || !hasLowerCase || !hasNumbers) {
      setError(t('auth.passwordRequirements'));
      return;
    }

    setIsLoading(true);

    try {
      await register(email, password);
      navigate('/invoices', { replace: true });
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : t('auth.registerFailed');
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
          {t('auth.createAccount')}
        </Typography>
        
        <Typography variant="body2" color="text.secondary" align="center" sx={{ mb: 3 }}>
          {t('auth.registerSubtitle')}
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
            autoComplete="new-password"
          />
          <TextField
            fullWidth
            label={t('auth.confirmPassword')}
            type="password"
            value={confirmPassword}
            onChange={(e) => setConfirmPassword(e.target.value)}
            margin="normal"
            required
            autoComplete="new-password"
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
              {isLoading ? t('auth.creatingAccount') : t('auth.register')}
            </Button>
          </Box>
        </form>

        <Typography variant="body2" align="center">
          {t('auth.alreadyHaveAccount')}{' '}
          <Link component={RouterLink} to="/login">
            {t('auth.signInHere')}
          </Link>
        </Typography>
      </Paper>
    </Box>
  );
};