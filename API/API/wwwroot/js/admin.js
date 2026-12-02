/**
 * DMS Dien Lanh - Admin Dashboard & Management Scripts
 * Xử lý tất cả các thao tác CRUD Admin qua AJAX (RepairBookings, Repairs, Categories, Menus, Analytics)
 */

document.addEventListener('DOMContentLoaded', function () {
    'use strict';

    // 1. Quản lý Đặt lịch (Repair Bookings)
    initBookingManagement();

    // 2. Quản lý Dịch vụ sửa chữa (Repairs CRUD)
    initRepairManagement();

    // 3. Quản lý Danh mục (Categories CRUD)
    initCategoryManagement();

    // 4. Quản lý Menus (Menus CRUD)
    initMenuManagement();

    // 5. Khởi tạo biểu đồ Analytics / Dashboard
    initDashboardCharts();
});

// ==========================================
// 1. BOOKINGS MANAGEMENT
// ==========================================
function initBookingManagement() {
    const bookingTableBody = document.getElementById('bookingTableBody');
    if (!bookingTableBody) return;

    // A. Thay đổi trạng thái lịch hẹn qua AJAX
    document.addEventListener('change', async function (e) {
        if (e.target && e.target.classList.contains('booking-status-select')) {
            const selectEl = e.target;
            const bookingId = selectEl.getAttribute('data-id');
            const newStatus = selectEl.value;
            const previousStatus = selectEl.getAttribute('data-current') || 'Pending';

            try {
                selectEl.disabled = true;
                await DMS.bookings.updateStatus(bookingId, newStatus);
                selectEl.setAttribute('data-current', newStatus);

                // Cập nhật màu sắc class
                updateStatusSelectColor(selectEl, newStatus);

                DMS.notify.toast('success', `Đã cập nhật trạng thái đơn #${bookingId} thành ${getStatusText(newStatus)}`);
            } catch (err) {
                selectEl.value = previousStatus;
                DMS.notify.error('Lỗi cập nhật', err.message || 'Không thể đổi trạng thái lịch hẹn.');
            } finally {
                selectEl.disabled = false;
            }
        }
    });

    // B. Xóa lịch hẹn qua AJAX
    document.addEventListener('click', async function (e) {
        const deleteBtn = e.target.closest('.btn-delete-booking');
        if (deleteBtn) {
            const bookingId = deleteBtn.getAttribute('data-id');
            const confirmed = await DMS.notify.confirm(
                'Xác nhận xóa?',
                `Bạn có chắc chắn muốn xóa lịch hẹn #${bookingId}? Hành động này không thể hoàn tác.`
            );

            if (confirmed) {
                try {
                    deleteBtn.disabled = true;
                    await DMS.bookings.delete(bookingId);
                    const row = document.getElementById(`booking-row-${bookingId}`);
                    if (row) {
                        row.style.transition = 'all 0.4s ease';
                        row.style.opacity = '0';
                        setTimeout(() => row.remove(), 400);
                    }
                    DMS.notify.toast('success', `Đã xóa lịch hẹn #${bookingId}`);
                } catch (err) {
                    deleteBtn.disabled = false;
                    DMS.notify.error('Xóa thất bại', err.message || 'Không thể xóa lịch hẹn lúc này.');
                }
            }
        }
    });

    // C. Xem chi tiết lịch hẹn trong Modal
    document.addEventListener('click', async function (e) {
        const viewBtn = e.target.closest('.btn-view-booking');
        if (viewBtn) {
            const bookingId = viewBtn.getAttribute('data-id');
            try {
                const booking = await DMS.bookings.getById(bookingId);
                if (booking) {
                    document.getElementById('viewBookingId').textContent = `#${booking.id}`;
                    document.getElementById('viewCustomerName').textContent = booking.customerName || 'N/A';
                    document.getElementById('viewPhoneNumber').textContent = booking.phoneNumber || 'N/A';
                    document.getElementById('viewRepairName').textContent = booking.repairName || 'Dịch vụ sửa chữa';
                    document.getElementById('viewBookingDate').textContent = booking.bookingDate ? new Date(booking.bookingDate).toLocaleString('vi-VN') : 'N/A';
                    document.getElementById('viewNotes').textContent = booking.notes || 'Không có ghi chú';
                    document.getElementById('viewStatusBadge').innerHTML = renderStatusBadge(booking.status);

                    const modalEl = document.getElementById('viewBookingModal');
                    if (modalEl && typeof bootstrap !== 'undefined') {
                        bootstrap.Modal.getOrCreateInstance(modalEl).show();
                    }
                }
            } catch (err) {
                DMS.notify.error('Lỗi tải thông tin', err.message || 'Không thể lấy thông tin chi tiết lịch hẹn.');
            }
        }
    });

    // D. Lọc và Tìm kiếm lịch hẹn trong bảng
    const searchInput = document.getElementById('bookingSearchInput');
    const filterStatus = document.getElementById('bookingStatusFilter');

    function filterTable() {
        const query = searchInput ? searchInput.value.toLowerCase().trim() : '';
        const status = filterStatus ? filterStatus.value : 'all';

        const rows = bookingTableBody.querySelectorAll('tr');
        rows.forEach(row => {
            const name = row.querySelector('.col-customer')?.textContent?.toLowerCase() || '';
            const phone = row.querySelector('.col-phone')?.textContent?.toLowerCase() || '';
            const rowStatus = row.getAttribute('data-status') || '';

            const matchQuery = !query || name.includes(query) || phone.includes(query);
            const matchStatus = status === 'all' || rowStatus === status;

            if (matchQuery && matchStatus) {
                row.style.display = '';
            } else {
                row.style.display = 'none';
            }
        });
    }

    if (searchInput) searchInput.addEventListener('input', filterTable);
    if (filterStatus) filterStatus.addEventListener('change', filterTable);
}

function updateStatusSelectColor(selectEl, status) {
    selectEl.className = 'form-select form-select-sm fw-semibold booking-status-select';
    switch (status) {
        case 'Pending':
            selectEl.classList.add('bg-warning-subtle', 'text-warning-emphasis', 'border-warning');
            break;
        case 'Confirmed':
            selectEl.classList.add('bg-info-subtle', 'text-info-emphasis', 'border-info');
            break;
        case 'Completed':
            selectEl.classList.add('bg-success-subtle', 'text-success-emphasis', 'border-success');
            break;
        case 'Cancelled':
            selectEl.classList.add('bg-secondary-subtle', 'text-secondary-emphasis', 'border-secondary');
            break;
    }
}

function getStatusText(status) {
    switch (status) {
        case 'Pending': return 'Chờ xử lý';
        case 'Confirmed': return 'Đã xác nhận';
        case 'Completed': return 'Hoàn thành';
        case 'Cancelled': return 'Đã hủy';
        default: return status;
    }
}

function renderStatusBadge(status) {
    switch (status) {
        case 'Pending': return '<span class="badge bg-warning text-dark"><i class="bi bi-clock me-1"></i>Chờ xử lý</span>';
        case 'Confirmed': return '<span class="badge bg-info text-dark"><i class="bi bi-check-circle me-1"></i>Đã xác nhận</span>';
        case 'Completed': return '<span class="badge bg-success"><i class="bi bi-patch-check me-1"></i>Hoàn thành</span>';
        case 'Cancelled': return '<span class="badge bg-secondary"><i class="bi bi-x-circle me-1"></i>Đã hủy</span>';
        default: return `<span class="badge bg-dark">${status}</span>`;
    }
}

// ==========================================
// 2. REPAIRS MANAGEMENT (CRUD)
// ==========================================
function initRepairManagement() {
    const repairForm = document.getElementById('repairModalForm');
    if (!repairForm) return;

    // Submit Create / Edit Repair via AJAX
    repairForm.addEventListener('submit', async function (e) {
        e.preventDefault();

        const submitBtn = repairForm.querySelector('button[type="submit"]');
        const originalText = submitBtn ? submitBtn.innerHTML : '';
        if (submitBtn) {
            submitBtn.disabled = true;
            submitBtn.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span>Đang lưu...';
        }

        const repairId = parseInt(document.getElementById('repairFormId')?.value || '0', 10);
        const name = document.getElementById('repairFormName')?.value?.trim();
        const slug = document.getElementById('repairFormSlug')?.value?.trim();
        const categoryId = parseInt(document.getElementById('repairFormCategory')?.value || '0', 10);
        const img = document.getElementById('repairFormImg')?.value?.trim();
        const description = document.getElementById('repairFormDescription')?.value?.trim();
        const content = document.getElementById('repairFormContent')?.value?.trim();
        const priceVal = document.getElementById('repairFormPrice')?.value?.trim();
        const price = priceVal ? parseFloat(priceVal) : null;
        const discountPriceVal = document.getElementById('repairFormDiscountPrice')?.value?.trim();
        const discountPrice = discountPriceVal ? parseFloat(discountPriceVal) : null;

        const payload = {
            id: repairId,
            name: name,
            slug: slug || generateSlug(name),
            categoryId: categoryId > 0 ? categoryId : null,
            img: img,
            description: description,
            content: content,
            price: price,
            discountPrice: discountPrice
        };

        try {
            if (repairId > 0) {
                await DMS.repairs.update(repairId, payload);
                DMS.notify.toast('success', 'Đã cập nhật dịch vụ sửa chữa thành công!');
            } else {
                await DMS.repairs.create(payload);
                DMS.notify.toast('success', 'Đã thêm dịch vụ sửa chữa mới!');
            }

            // Ẩn modal và reload trang để hiển thị dữ liệu mới
            const modalEl = document.getElementById('repairModal');
            if (modalEl && typeof bootstrap !== 'undefined') {
                bootstrap.Modal.getInstance(modalEl)?.hide();
            }

            setTimeout(() => window.location.reload(), 600);
        } catch (err) {
            DMS.notify.error('Lỗi lưu dịch vụ', err.message || 'Không thể lưu dịch vụ sửa chữa.');
        } finally {
            if (submitBtn) {
                submitBtn.disabled = false;
                submitBtn.innerHTML = originalText;
            }
        }
    });

    // Auto-generate slug from name
    const nameInput = document.getElementById('repairFormName');
    const slugInput = document.getElementById('repairFormSlug');
    if (nameInput && slugInput) {
        nameInput.addEventListener('input', function () {
            if (!document.getElementById('repairFormId')?.value) {
                slugInput.value = generateSlug(this.value);
            }
        });
    }

    // Nút Sửa Repair (Mở modal và fill dữ liệu qua AJAX)
    document.addEventListener('click', async function (e) {
        const editBtn = e.target.closest('.btn-edit-repair');
        if (editBtn) {
            const repairId = editBtn.getAttribute('data-id');
            try {
                const repair = await DMS.repairs.getById(repairId);
                if (repair) {
                    document.getElementById('repairModalLabel').textContent = 'Chỉnh Sửa Dịch Vụ Sửa Chữa';
                    document.getElementById('repairFormId').value = repair.id;
                    document.getElementById('repairFormName').value = repair.name || '';
                    document.getElementById('repairFormSlug').value = repair.slug || '';
                    document.getElementById('repairFormCategory').value = repair.categoryId || '';
                    document.getElementById('repairFormImg').value = repair.img || '';
                    document.getElementById('repairFormDescription').value = repair.description || '';
                    document.getElementById('repairFormContent').value = repair.content || '';
                    document.getElementById('repairFormPrice').value = repair.price ?? '';
                    document.getElementById('repairFormDiscountPrice').value = repair.discountPrice ?? '';

                    const modalEl = document.getElementById('repairModal');
                    if (modalEl && typeof bootstrap !== 'undefined') {
                        bootstrap.Modal.getOrCreateInstance(modalEl).show();
                    }
                }
            } catch (err) {
                DMS.notify.error('Lỗi', err.message || 'Không thể tải chi tiết dịch vụ.');
            }
        }
    });

    // Nút Thêm mới Repair
    const btnNewRepair = document.getElementById('btnNewRepair');
    if (btnNewRepair) {
        btnNewRepair.addEventListener('click', function () {
            repairForm.reset();
            document.getElementById('repairFormId').value = '';
            document.getElementById('repairFormPrice').value = '';
            document.getElementById('repairFormDiscountPrice').value = '';
            document.getElementById('repairModalLabel').textContent = 'Thêm Dịch Vụ Sửa Chữa Mới';
            const modalEl = document.getElementById('repairModal');
            if (modalEl && typeof bootstrap !== 'undefined') {
                bootstrap.Modal.getOrCreateInstance(modalEl).show();
            }
        });
    }

    // Xóa Repair qua AJAX
    document.addEventListener('click', async function (e) {
        const deleteBtn = e.target.closest('.btn-delete-repair');
        if (deleteBtn) {
            const repairId = deleteBtn.getAttribute('data-id');
            const confirmed = await DMS.notify.confirm(
                'Xác nhận xóa?',
                `Bạn có chắc muốn xóa dịch vụ sửa chữa này? Hành động này sẽ chuyển trạng thái bài viết thành đã xóa.`
            );

            if (confirmed) {
                try {
                    deleteBtn.disabled = true;
                    await DMS.repairs.delete(repairId);
                    const row = document.getElementById(`repair-row-${repairId}`);
                    if (row) {
                        row.style.transition = 'all 0.3s ease';
                        row.style.opacity = '0';
                        setTimeout(() => row.remove(), 300);
                    }
                    DMS.notify.toast('success', 'Đã xóa dịch vụ thành công!');
                } catch (err) {
                    deleteBtn.disabled = false;
                    DMS.notify.error('Xóa thất bại', err.message || 'Không thể xóa dịch vụ lúc này.');
                }
            }
        }
    });
}

// ==========================================
// 3. CATEGORIES MANAGEMENT (CRUD)
// ==========================================
function initCategoryManagement() {
    const categoryForm = document.getElementById('categoryModalForm');
    if (!categoryForm) return;

    categoryForm.addEventListener('submit', async function (e) {
        e.preventDefault();

        const submitBtn = categoryForm.querySelector('button[type="submit"]');
        if (submitBtn) submitBtn.disabled = true;

        const catId = parseInt(document.getElementById('catFormId')?.value || '0', 10);
        const name = document.getElementById('catFormName')?.value?.trim();
        const description = document.getElementById('catFormDescription')?.value?.trim();
        const isActive = document.getElementById('catFormIsActive')?.checked ?? true;

        const payload = {
            id: catId,
            name: name,
            description: description,
            isActive: isActive
        };

        try {
            if (catId > 0) {
                await DMS.categories.update(catId, payload);
                DMS.notify.toast('success', 'Đã cập nhật danh mục thành công!');
            } else {
                await DMS.categories.create(payload);
                DMS.notify.toast('success', 'Đã thêm danh mục mới!');
            }

            const modalEl = document.getElementById('categoryModal');
            if (modalEl && typeof bootstrap !== 'undefined') {
                bootstrap.Modal.getInstance(modalEl)?.hide();
            }

            setTimeout(() => window.location.reload(), 500);
        } catch (err) {
            DMS.notify.error('Lỗi', err.message || 'Không thể lưu danh mục.');
        } finally {
            if (submitBtn) submitBtn.disabled = false;
        }
    });

    // Mở modal thêm mới Category
    const btnNewCat = document.getElementById('btnNewCategory');
    if (btnNewCat) {
        btnNewCat.addEventListener('click', function () {
            categoryForm.reset();
            document.getElementById('catFormId').value = '';
            document.getElementById('catFormIsActive').checked = true;
            document.getElementById('categoryModalLabel').textContent = 'Thêm Danh Mục Mới';
            const modalEl = document.getElementById('categoryModal');
            if (modalEl && typeof bootstrap !== 'undefined') {
                bootstrap.Modal.getOrCreateInstance(modalEl).show();
            }
        });
    }

    // Sửa Category
    document.addEventListener('click', async function (e) {
        const editBtn = e.target.closest('.btn-edit-category');
        if (editBtn) {
            const catId = editBtn.getAttribute('data-id');
            try {
                const cat = await DMS.categories.getById(catId);
                if (cat) {
                    document.getElementById('categoryModalLabel').textContent = 'Chỉnh Sửa Danh Mục';
                    document.getElementById('catFormId').value = cat.id;
                    document.getElementById('catFormName').value = cat.name || '';
                    document.getElementById('catFormDescription').value = cat.description || '';
                    document.getElementById('catFormIsActive').checked = cat.isActive !== false;

                    const modalEl = document.getElementById('categoryModal');
                    if (modalEl && typeof bootstrap !== 'undefined') {
                        bootstrap.Modal.getOrCreateInstance(modalEl).show();
                    }
                }
            } catch (err) {
                DMS.notify.error('Lỗi', err.message);
            }
        }
    });

    // Xóa Category
    document.addEventListener('click', async function (e) {
        const deleteBtn = e.target.closest('.btn-delete-category');
        if (deleteBtn) {
            const catId = deleteBtn.getAttribute('data-id');
            const confirmed = await DMS.notify.confirm(
                'Xác nhận xóa danh mục?',
                'Bạn có chắc chắn muốn xóa danh mục này?'
            );

            if (confirmed) {
                try {
                    deleteBtn.disabled = true;
                    await DMS.categories.delete(catId);
                    const row = document.getElementById(`cat-row-${catId}`);
                    if (row) {
                        row.style.opacity = '0';
                        setTimeout(() => row.remove(), 300);
                    }
                    DMS.notify.toast('success', 'Đã xóa danh mục!');
                } catch (err) {
                    deleteBtn.disabled = false;
                    DMS.notify.error('Lỗi xóa', err.message);
                }
            }
        }
    });
}

// ==========================================
// 4. MENUS MANAGEMENT (CRUD)
// ==========================================
function initMenuManagement() {
    const menuForm = document.getElementById('menuModalForm');
    if (!menuForm) return;

    menuForm.addEventListener('submit', async function (e) {
        e.preventDefault();

        const submitBtn = menuForm.querySelector('button[type="submit"]');
        if (submitBtn) submitBtn.disabled = true;

        const menuId = parseInt(document.getElementById('menuFormId')?.value || '0', 10);
        const title = document.getElementById('menuFormTitle')?.value?.trim();
        const url = document.getElementById('menuFormUrl')?.value?.trim();
        const icon = document.getElementById('menuFormIcon')?.value?.trim();
        const sortOrder = parseInt(document.getElementById('menuFormSortOrder')?.value || '1', 10);
        const parentIdVal = document.getElementById('menuFormParentId')?.value;
        const parentId = parentIdVal ? parseInt(parentIdVal, 10) : null;
        const isActive = document.getElementById('menuFormIsActive')?.checked ?? true;

        const payload = {
            id: menuId,
            title: title,
            url: url,
            icon: icon,
            sortOrder: sortOrder,
            parentId: parentId,
            isActive: isActive
        };

        try {
            if (menuId > 0) {
                await DMS.menus.update(menuId, payload);
                DMS.notify.toast('success', 'Đã cập nhật menu thành công!');
            } else {
                await DMS.menus.create(payload);
                DMS.notify.toast('success', 'Đã thêm menu mới!');
            }

            const modalEl = document.getElementById('menuModal');
            if (modalEl && typeof bootstrap !== 'undefined') {
                bootstrap.Modal.getInstance(modalEl)?.hide();
            }

            setTimeout(() => window.location.reload(), 500);
        } catch (err) {
            DMS.notify.error('Lỗi', err.message);
        } finally {
            if (submitBtn) submitBtn.disabled = false;
        }
    });

    const btnNewMenu = document.getElementById('btnNewMenu');
    if (btnNewMenu) {
        btnNewMenu.addEventListener('click', function () {
            menuForm.reset();
            document.getElementById('menuFormId').value = '';
            document.getElementById('menuFormIsActive').checked = true;
            document.getElementById('menuModalLabel').textContent = 'Thêm Menu Điều Hướng Mới';
            const modalEl = document.getElementById('menuModal');
            if (modalEl && typeof bootstrap !== 'undefined') {
                bootstrap.Modal.getOrCreateInstance(modalEl).show();
            }
        });
    }

    // Sửa Menu
    document.addEventListener('click', async function (e) {
        const editBtn = e.target.closest('.btn-edit-menu');
        if (editBtn) {
            const menuId = editBtn.getAttribute('data-id');
            try {
                const menu = await DMS.menus.getById(menuId);
                if (menu) {
                    document.getElementById('menuModalLabel').textContent = 'Chỉnh Sửa Menu';
                    document.getElementById('menuFormId').value = menu.id;
                    document.getElementById('menuFormTitle').value = menu.title || '';
                    document.getElementById('menuFormUrl').value = menu.url || '';
                    document.getElementById('menuFormIcon').value = menu.icon || '';
                    document.getElementById('menuFormSortOrder').value = menu.sortOrder || 1;
                    document.getElementById('menuFormParentId').value = menu.parentId || '';
                    document.getElementById('menuFormIsActive').checked = menu.isActive !== false;

                    const modalEl = document.getElementById('menuModal');
                    if (modalEl && typeof bootstrap !== 'undefined') {
                        bootstrap.Modal.getOrCreateInstance(modalEl).show();
                    }
                }
            } catch (err) {
                DMS.notify.error('Lỗi', err.message);
            }
        }
    });

    // Xóa Menu
    document.addEventListener('click', async function (e) {
        const deleteBtn = e.target.closest('.btn-delete-menu');
        if (deleteBtn) {
            const menuId = deleteBtn.getAttribute('data-id');
            const confirmed = await DMS.notify.confirm('Xác nhận xóa menu?', 'Bạn có chắc chắn muốn xóa mục menu này?');
            if (confirmed) {
                try {
                    deleteBtn.disabled = true;
                    await DMS.menus.delete(menuId);
                    const row = document.getElementById(`menu-row-${menuId}`);
                    if (row) {
                        row.style.opacity = '0';
                        setTimeout(() => row.remove(), 300);
                    }
                    DMS.notify.toast('success', 'Đã xóa menu!');
                } catch (err) {
                    deleteBtn.disabled = false;
                    DMS.notify.error('Lỗi xóa', err.message);
                }
            }
        }
    });
}

// ==========================================
// 5. DASHBOARD CHARTS (Chart.js)
// ==========================================
function initDashboardCharts() {
    // Biểu đồ hình tròn phân bố trạng thái đặt lịch
    const statusPieCanvas = document.getElementById('bookingStatusPieChart');
    if (statusPieCanvas && typeof Chart !== 'undefined') {
        const pending = parseInt(statusPieCanvas.getAttribute('data-pending') || '0', 10);
        const confirmed = parseInt(statusPieCanvas.getAttribute('data-confirmed') || '0', 10);
        const completed = parseInt(statusPieCanvas.getAttribute('data-completed') || '0', 10);
        const cancelled = parseInt(statusPieCanvas.getAttribute('data-cancelled') || '0', 10);

        new Chart(statusPieCanvas, {
            type: 'doughnut',
            data: {
                labels: ['Chờ xử lý', 'Đã xác nhận', 'Hoàn thành', 'Đã hủy'],
                datasets: [{
                    data: [pending, confirmed, completed, cancelled],
                    backgroundColor: ['#f59e0b', '#3b82f6', '#10b981', '#6b7280'],
                    hoverBackgroundColor: ['#d97706', '#2563eb', '#059669', '#4b5563'],
                    borderWidth: 2,
                    borderColor: '#ffffff'
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        position: 'bottom',
                        labels: { boxWidth: 14, font: { family: 'Segoe UI', size: 12 } }
                    }
                },
                cutout: '70%'
            }
        });
    }

    // Biểu đồ đường lượt đặt lịch 7 ngày qua
    const weeklyCanvas = document.getElementById('bookingWeeklyLineChart');
    if (weeklyCanvas && typeof Chart !== 'undefined') {
        const labels = ['T2', 'T3', 'T4', 'T5', 'T6', 'T7', 'CN'];
        const dataValues = [4, 7, 5, 8, 12, 15, 10]; // Dữ liệu mẫu hoặc tính toán

        new Chart(weeklyCanvas, {
            type: 'line',
            data: {
                labels: labels,
                datasets: [{
                    label: 'Lượt đặt lịch',
                    data: dataValues,
                    backgroundColor: 'rgba(59, 130, 246, 0.1)',
                    borderColor: '#2563eb',
                    borderWidth: 2.5,
                    pointBackgroundColor: '#2563eb',
                    pointRadius: 4,
                    pointHoverRadius: 6,
                    tension: 0.35,
                    fill: true
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                scales: {
                    y: {
                        beginAtZero: true,
                        ticks: { stepSize: 2 }
                    }
                },
                plugins: {
                    legend: { display: false }
                }
            }
        });
    }
}

// Utility: Slug Generator
function generateSlug(str) {
    if (!str) return '';
    return str
        .toLowerCase()
        .normalize('NFD')
        .replace(/[\u0300-\u036f]/g, '')
        .replace(/[đĐ]/g, 'd')
        .replace(/[^a-z0-9\s-]/g, '')
        .trim()
        .replace(/\s+/g, '-');
}
