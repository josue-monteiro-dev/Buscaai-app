import { useFocusEffect } from 'expo-router';
import { useCallback, useState } from 'react';
import { errorMessage } from '@/lib/customer-api';

export function useCustomerQuery<T>(load: (signal: AbortSignal) => Promise<T>, intervalMs = 0) {
  const [data, setData] = useState<T | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);
  const [revision, setRevision] = useState(0);
  const refresh = useCallback(() => setRevision(value => value + 1), []);
  useFocusEffect(useCallback(() => {
    let active = true;
    let controller: AbortController | undefined;
    setData(null);
    const run = async () => {
      controller?.abort();
      const pending = new AbortController();
      controller = pending;
      setLoading(true);
      try {
        const result = await load(pending.signal);
        if (active && !pending.signal.aborted) { setData(result); setError(null); }
      } catch (err) {
        if (active && !pending.signal.aborted) setError(errorMessage(err));
      } finally {
        if (active && !pending.signal.aborted) setLoading(false);
      }
    };
    void run();
    const timer = intervalMs ? setInterval(() => void run(), intervalMs) : undefined;
    return () => { active = false; controller?.abort(); if (timer) clearInterval(timer); };
  }, [load, intervalMs, revision]));
  return { data, error, loading, refresh };
}
