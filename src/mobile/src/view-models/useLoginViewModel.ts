import { useState } from 'react';
import { authService } from '../services/authService';

type UseLoginViewModelParams = {
  onSuccess: () => void;
};

export function useLoginViewModel({ onSuccess }: UseLoginViewModelParams) {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [isPasswordVisible, setIsPasswordVisible] = useState(false);
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  function togglePasswordVisibility() {
    setIsPasswordVisible((current) => !current);
  }

  async function handleLogin() {
    setError('');

    if (!email.trim()) {
      setError('Informe seu e-mail.');
      return;
    }

    if (!password.trim()) {
      setError('Informe sua senha.');
      return;
    }

    try {
      setLoading(true);

      await authService.login({
        email: email.trim(),
        password,
      });

      onSuccess();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Não foi possível entrar. Tente novamente.');
    } finally {
      setLoading(false);
    }
  }

  async function handleGoogleLogin() {
    setError('');

    try {
      setLoading(true);

      await authService.loginWithGoogle();

      onSuccess();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Não foi possível entrar com Google.');
    } finally {
      setLoading(false);
    }
  }

  return {
    email,
    password,
    isPasswordVisible,
    error,
    loading,
    setEmail,
    setPassword,
    togglePasswordVisibility,
    handleLogin,
    handleGoogleLogin,
  };
}