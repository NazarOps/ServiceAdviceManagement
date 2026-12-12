let accessToken = null;
let onExpired = () => {};
export function setSession(token, expire) {
  accessToken = token;
  onExpired = expire;
}
export async function api(path, options = {}) {
  const response = await fetch(`/api${path}`, {
    ...options,
    headers: {
      ...(options.body ? { 'Content-Type': 'application/json' } : {}),
      ...(accessToken ? { Authorization: `Bearer ${accessToken}` } : {}),
      ...options.headers,
    },
  });
  const body = await response.json().catch(() => ({}));
  if (!response.ok) {
    if (response.status === 401 && accessToken) onExpired();
    const error = new Error(
      body.title || `Anropet misslyckades (${response.status}).`,
    );
    error.errors = body.errors;
    error.status = response.status;
    throw error;
  }
  return body;
}
