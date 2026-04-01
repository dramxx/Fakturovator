const BASE_URL = '/api';

let isRefreshing = false;
let refreshPromise: Promise<boolean> | null = null;

const refreshToken = async (): Promise<boolean> => {
  if (isRefreshing) {
    return refreshPromise ?? Promise.resolve(false);
  }

  isRefreshing = true;
  refreshPromise = (async () => {
    try {
      const response = await fetch(`${BASE_URL}/auth/refresh`, {
        method: 'POST',
        credentials: 'include',
      });
      return response.ok;
    } catch {
      return false;
    } finally {
      isRefreshing = false;
      refreshPromise = null;
    }
  })();

  return refreshPromise;
};

const apiClient = {
  async get<T>(url: string): Promise<T> {
    const response = await fetch(`${BASE_URL}${url}`, {
      credentials: 'include',
    });
    return handleResponse<T>(response);
  },

  async post<T>(url: string, data?: unknown): Promise<T> {
    const response = await fetch(`${BASE_URL}${url}`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: data ? JSON.stringify(data) : undefined,
      credentials: 'include',
    });
    return handleResponse<T>(response);
  },

  async put<T>(url: string, data?: unknown): Promise<T> {
    const response = await fetch(`${BASE_URL}${url}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: data ? JSON.stringify(data) : undefined,
      credentials: 'include',
    });
    return handleResponse<T>(response);
  },

  async delete(url: string): Promise<void> {
    const response = await fetch(`${BASE_URL}${url}`, {
      method: 'DELETE',
      credentials: 'include',
    });
    if (!response.ok) {
      throw await createError(response);
    }
  },
};

async function handleResponse<T>(response: Response): Promise<T> {
  if (response.status === 401) {
    if (response.url.includes('/auth/me')) {
      return Promise.reject(new Error('Not authenticated')) as Promise<T>;
    }
    const success = await refreshToken();
    if (success) {
      window.location.reload();
      return Promise.reject(new Error('Token refreshed, retrying...')) as Promise<T>;
    }
    window.location.href = '/login';
  }

  if (!response.ok) {
    throw await createError(response);
  }

  return response.json();
}

async function createError(response: Response): Promise<Error> {
  try {
    const data = await response.json();
    return new Error(data.message || 'Request failed');
  } catch {
    return new Error(response.statusText || 'Request failed');
  }
}

export default apiClient;
