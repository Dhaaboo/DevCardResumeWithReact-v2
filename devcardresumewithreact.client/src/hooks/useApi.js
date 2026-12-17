import { useEffect, useState } from 'react';

/**
 * Runs `fetcher` on mount and whenever `deps` change.
 * Returns { data, error, loading }. Results from an earlier request are never shown for a newer one.
 */
export default function useApi(fetcher, deps = []) {
  const key = deps.map(String).join('|');
  const [result, setResult] = useState(null); // { key, data, error }

  useEffect(() => {
    let active = true;

    fetcher()
      .then((data) => {
        if (active) setResult({ key, data, error: null });
      })
      .catch((error) => {
        if (active) setResult({ key, data: null, error });
      });

    return () => {
      active = false;
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [key]);

  const current = result !== null && result.key === key;
  return {
    data: current ? result.data : null,
    error: current ? result.error : null,
    loading: !current,
  };
}
