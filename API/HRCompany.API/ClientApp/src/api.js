export const api = async (path, token, options = {}) => {
  const response = await fetch(`/api/${path}`, {
    ...options,
    headers: {
      Accept: 'application/json',
      ...(options.body ? { 'Content-Type': 'application/json' } : {}),
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...options.headers,
    },
  });
  const payload = response.status === 204 ? null : await response.json().catch(() => null);
  if (!response.ok) {
    const errors = Array.isArray(payload?.errors) ? payload.errors : Object.values(payload?.errors ?? {}).flat();
    const fallback = {
      401: 'برای ادامه وارد حساب شوید.',
      403: 'به این بخش دسترسی ندارید.',
      404: 'رکورد یا مسیر مورد نظر پیدا نشد.',
    }[response.status] || 'ارتباط با سامانه انجام نشد.';
    const message = (typeof payload === 'string' ? payload : payload?.error) || errors.join('، ') || payload?.title || fallback;
    if (response.status === 401) throw Object.assign(new Error(message), { unauthorized: true });
    throw new Error(message);
  }
  return payload;
};
