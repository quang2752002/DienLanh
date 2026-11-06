/**
 * DMS Dien Lanh - Unified AJAX API Client
 * Cung cấp các hàm gọi Controller / Web API qua AJAX (fetch)
 * Tự động gắn JWT Bearer Token từ localStorage và xử lý thông báo SweetAlert2
 */

(function (window) {
    'use strict';

    const TOKEN_KEY = 'token';
    const USER_KEY = 'user';

    // Base request function using fetch
    async function request(endpoint, options = {}) {
        const headers = {
            'Content-Type': 'application/json',
            'Accept': 'application/json',
            ...(options.headers || {})
        };

        const token = localStorage.getItem(TOKEN_KEY);
        if (token) {
            headers['Authorization'] = `Bearer ${token}`;
        }

        const config = {
            method: options.method || 'GET',
            headers: headers,
            ...options
        };

        if (options.body && typeof options.body === 'object' && !(options.body instanceof FormData)) {
            config.body = JSON.stringify(options.body);
        }

        try {
            const response = await fetch(endpoint, config);

            // Handle No Content (204)
            if (response.status === 204) {
                return true;
            }

            // Handle unauthorized (401)
            if (response.status === 401) {
                if (window.location.pathname.startsWith('/Admin')) {
                    localStorage.removeItem(TOKEN_KEY);
                    localStorage.removeItem(USER_KEY);
                    window.location.href = '/Account/Login?returnUrl=' + encodeURIComponent(window.location.pathname);
                }
                throw new Error('Chưa đăng nhập hoặc phiên làm việc đã hết hạn.');
            }

            // Parse response
            let data = null;
            const contentType = response.headers.get('content-type');
            if (contentType && contentType.includes('application/json')) {
                data = await response.json();
            } else {
                data = await response.text();
            }

            if (!response.ok) {
                const message = (data && data.message) || (typeof data === 'string' && data) || 'Có lỗi xảy ra trong quá trình xử lý.';
                throw new Error(message);
            }

            return data;
        } catch (error) {
            console.error('API Error [' + endpoint + ']:', error);
            throw error;
        }
    }

    // UI Toast & Alert helpers (SweetAlert2 fallback to standard alert)
    const notify = {
        toast: function (icon, title) {
            if (typeof Swal !== 'undefined') {
                Swal.fire({
                    toast: true,
                    position: 'top-end',
                    icon: icon,
                    title: title,
                    showConfirmButton: false,
                    timer: 3000,
                    timerProgressBar: true
                });
            } else {
                alert(title);
            }
        },
        success: function (title, text) {
            if (typeof Swal !== 'undefined') {
                return Swal.fire({
                    icon: 'success',
                    title: title,
                    text: text || '',
                    confirmButtonColor: '#2563eb'
                });
            }
            alert(title + (text ? '\n' + text : ''));
            return Promise.resolve();
        },
        error: function (title, text) {
            if (typeof Swal !== 'undefined') {
                return Swal.fire({
                    icon: 'error',
                    title: title || 'Lỗi',
                    text: text || '',
                    confirmButtonColor: '#ef4444'
                });
            }
            alert((title ? title + ': ' : '') + text);
            return Promise.resolve();
        },
        confirm: function (title, text, confirmButtonText = 'Đồng ý') {
            if (typeof Swal !== 'undefined') {
                return Swal.fire({
                    title: title,
                    text: text,
                    icon: 'warning',
                    showCancelButton: true,
                    confirmButtonColor: '#ef4444',
                    cancelButtonColor: '#64748b',
                    confirmButtonText: confirmButtonText,
                    cancelButtonText: 'Hủy'
                }).then(result => result.isConfirmed);
            }
            return Promise.resolve(confirm(title + '\n' + text));
        }
    };

    // Public API Client
    const DMS = {
        notify: notify,

        auth: {
            getToken: () => localStorage.getItem(TOKEN_KEY),
            getUser: () => {
                const user = localStorage.getItem(USER_KEY);
                return user ? JSON.parse(user) : null;
            },
            login: async function (username, password) {
                const result = await request('/Account/Login', {
                    method: 'POST',
                    body: { username, password }
                });
                if (result.accessToken) {
                    localStorage.setItem(TOKEN_KEY, result.accessToken);
                    if (result.user) {
                        localStorage.setItem(USER_KEY, JSON.stringify(result.user));
                    }
                }
                return result;
            },
            logout: function () {
                localStorage.removeItem(TOKEN_KEY);
                localStorage.removeItem(USER_KEY);
                window.location.href = '/Account/Logout';
            }
        },

        bookings: {
            getAll: () => request('/api/RepairBookings'),
            getMyBookings: () => request('/api/RepairBookings/my-bookings'),
            getById: (id) => request(`/api/RepairBookings/${id}`),
            create: (data) => request('/api/RepairBookings', { method: 'POST', body: data }),
            updateStatus: (id, status) => request(`/api/RepairBookings/${id}/status`, {
                method: 'PATCH',
                body: { status: status }
            }),
            delete: (id) => request(`/api/RepairBookings/${id}`, { method: 'DELETE' })
        },

        repairs: {
            getAll: () => request('/api/Repairs'),
            getPaged: (params) => {
                const query = new URLSearchParams(params).toString();
                return request(`/api/Repairs/paged?${query}`);
            },
            getById: (id) => request(`/api/Repairs/${id}`),
            getBySlug: (slug) => request(`/api/Repairs/slug/${slug}`),
            create: (data) => request('/api/Repairs', { method: 'POST', body: data }),
            update: (id, data) => request(`/api/Repairs/${id}`, { method: 'PUT', body: data }),
            delete: (id) => request(`/api/Repairs/${id}`, { method: 'DELETE' })
        },

        categories: {
            getAll: () => request('/api/Categories'),
            getById: (id) => request(`/api/Categories/${id}`),
            create: (data) => request('/api/Categories', { method: 'POST', body: data }),
            update: (id, data) => request(`/api/Categories/${id}`, { method: 'PUT', body: data }),
            delete: (id) => request(`/api/Categories/${id}`, { method: 'DELETE' })
        },

        menus: {
            getAll: () => request('/api/Menus'),
            getTree: () => request('/api/Menus/tree'),
            getById: (id) => request(`/api/Menus/${id}`),
            create: (data) => request('/api/Menus', { method: 'POST', body: data }),
            update: (id, data) => request(`/api/Menus/${id}`, { method: 'PUT', body: data }),
            delete: (id) => request(`/api/Menus/${id}`, { method: 'DELETE' })
        },

        tips: {
            getAll: () => request('/api/Tips'),
            getById: (id) => request(`/api/Tips/${id}`)
        },

        slides: {
            getAll: () => request('/api/Slides'),
            getActive: () => request('/api/Slides/active'),
            getById: (id) => request(`/api/Slides/${id}`),
            create: (data) => request('/api/Slides', { method: 'POST', body: data }),
            update: (id, data) => request(`/api/Slides/${id}`, { method: 'PUT', body: data }),
            delete: (id) => request(`/api/Slides/${id}`, { method: 'DELETE' }),
            toggleActive: (id) => request(`/api/Slides/${id}/toggle`, { method: 'PATCH' })
        },

        admin: {
            getStats: () => request('/api/admin/stats')
        }
    };

    window.DMS = DMS;
})(window);
