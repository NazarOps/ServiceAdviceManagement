import { useState } from 'react';
import { api } from '@/lib/api';
export function useMutation(onSuccess) {
  const [busy, setBusy] = useState(false),
    [error, setError] = useState(null);
  async function submit(path, body) {
    setBusy(true);
    setError(null);
    try {
      const result = await api(path, {
        method: 'POST',
        body: JSON.stringify(body),
      });
      onSuccess(result);
    } catch (error) {
      setError(error);
    } finally {
      setBusy(false);
    }
  }
  return { busy, error, submit };
}
