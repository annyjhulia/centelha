import { useState } from 'react';
import { authService } from '../services/authService';

type UseRegisterViewModelParams = {
  onSuccess: () => void;
  onEmailConfirmationRequired?: (message: string) => void;
};

export function useRegisterViewModel({
  onSuccess,
  onEmailConfirmationRequired,
}: UseRegisterViewModelParams) {
  const [fullName, setFullName] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [selectedGenres, setSelectedGenres] = useState<string[]>([
    'Musical',
    'Infantil',
  ]);
  const [acceptedTerms, setAcceptedTerms] = useState(true);
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  function toggleGenre(genre: string) {
    setSelectedGenres((currentGenres) => {
      if (currentGenres.includes(genre)) {
        return currentGenres.filter((item) => item !== genre);
      }

      return [...currentGenres, genre];
    });
  }

  function toggleAcceptedTerms() {
    setAcceptedTerms((current) => !current);
  }

  async function handleGoogleRegister() {
    setError('');
    try {
      setLoading(true);
      await authService.loginWithGoogle();
      onSuccess();
    } catch {
      setError('Não foi possível continuar com Google.');
    } finally {
      setLoading(false);
    }
  }

  async function handleRegister() {
    setError('');

    if (!fullName.trim()) {
      setError('Informe seu nome completo.');
      return;
    }

    if (!email.trim()) {
      setError('Informe seu e-mail.');
      return;
    }

    if (!password.trim()) {
      setError('Informe sua senha.');
      return;
    }

    if (password.length < 6) {
      setError('A senha precisa ter pelo menos 6 caracteres.');
      return;
    }

    if (password !== confirmPassword) {
      setError('As senhas não são iguais.');
      return;
    }

    if (selectedGenres.length === 0) {
      setError('Escolha pelo menos uma preferência.');
      return;
    }

    if (!acceptedTerms) {
      setError('Você precisa aceitar os termos.');
      return;
    }

    try {
      setLoading(true);

      const response = await authService.register({
        fullName: fullName.trim(),
        email: email.trim(),
        password,
        preferences: selectedGenres,
      });
      
      if (response.requiresEmailConfirmation) {
        onEmailConfirmationRequired?.(
          response.message ??
          'Cadastro criado. Verifique seu e-mail para confirmar a conta antes de fazer login.',
        );
      
        return;
      }
      
      onSuccess();
      
    } catch (error) {
      console.error('Erro no cadastro:', error);
    
      setError(
        error instanceof Error
          ? error.message
          : 'Não foi possível criar sua conta. Tente novamente.',
      );
    } finally {
      setLoading(false);
    }
  }

  return {
    fullName,
    email,
    password,
    confirmPassword,
    selectedGenres,
    acceptedTerms,
    error,
    loading,
    setFullName,
    setEmail,
    setPassword,
    setConfirmPassword,
    toggleGenre,
    toggleAcceptedTerms,
    handleRegister,
    handleGoogleRegister,
  };
}