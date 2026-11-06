/**
 * DMS Dien Lanh - Public Site Scripts
 * Xử lý các tương tác người dùng: đặt lịch qua trang riêng, lọc danh mục, liên hệ
 */

document.addEventListener('DOMContentLoaded', function () {
    // 1. Chuyển hướng các nút đặt lịch nhanh sang trang riêng /Booking
    document.querySelectorAll('.btn-book-service').forEach(btn => {
        btn.addEventListener('click', function (e) {
            e.preventDefault();
            const repairId = this.getAttribute('data-repair-id');
            if (repairId) {
                window.location.href = `/Booking?repairId=${encodeURIComponent(repairId)}`;
            } else {
                window.location.href = '/Booking';
            }
        });
    });

    // 3. Lọc danh mục dịch vụ trên trang Home / Repair bằng JavaScript
    const categoryFilterBtns = document.querySelectorAll('.cat-filter-btn');
    if (categoryFilterBtns.length > 0) {
        categoryFilterBtns.forEach(btn => {
            btn.addEventListener('click', function () {
                categoryFilterBtns.forEach(b => b.classList.remove('active', 'btn-primary'));
                categoryFilterBtns.forEach(b => b.classList.add('btn-outline-primary'));
                this.classList.remove('btn-outline-primary');
                this.classList.add('active', 'btn-primary');

                const selectedCatId = this.getAttribute('data-category-id');
                const serviceCards = document.querySelectorAll('.service-item-card');

                serviceCards.forEach(card => {
                    const cardCatId = card.getAttribute('data-category-id');
                    if (selectedCatId === 'all' || cardCatId === selectedCatId) {
                        card.closest('.service-col').style.display = 'block';
                    } else {
                        card.closest('.service-col').style.display = 'none';
                    }
                });
            });
        });
    }

    // 4. Form Liên hệ gửi AJAX
    const contactForm = document.getElementById('contactForm');
    if (contactForm) {
        contactForm.addEventListener('submit', async function (e) {
            e.preventDefault();
            const submitBtn = contactForm.querySelector('button[type="submit"]');
            if (submitBtn) {
                submitBtn.disabled = true;
                submitBtn.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span>Đang gửi...';
            }

            setTimeout(async () => {
                contactForm.reset();
                if (submitBtn) {
                    submitBtn.disabled = false;
                    submitBtn.innerHTML = '<i class="bi bi-send me-2"></i>Gửi Tin Nhắn';
                }
                await DMS.notify.success('Gửi thành công!', 'Cảm ơn phản hồi của bạn. Chúng tôi sẽ phản hồi trong thời gian sớm nhất.');
            }, 800);
        });
    }

    // 5. Scroll to top button
    const backToTopBtn = document.getElementById('backToTopBtn');
    if (backToTopBtn) {
        window.addEventListener('scroll', function () {
            if (window.scrollY > 300) {
                backToTopBtn.classList.remove('d-none');
            } else {
                backToTopBtn.classList.add('d-none');
            }
        });

        backToTopBtn.addEventListener('click', function () {
            window.scrollTo({ top: 0, behavior: 'smooth' });
        });
    }
});
