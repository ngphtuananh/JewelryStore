$(document).ready(function () {
    // Initialize AOS
    if (typeof AOS !== 'undefined') {
        AOS.init({ duration: 800, once: true, offset: 100 });
    }

    // Update cart count
    var cartCount = sessionStorage.getItem('cartCount') || 0;
    $('.cart-count').text(cartCount);
});

// Toast notification
function showToast(message, type) {
    var toastHtml = '<div class="toast-notification toast-' + type + '"><i class="fas fa-' + (type === 'success' ? 'check-circle' : 'exclamation-circle') + '"></i><span>' + message + '</span></div>';
    $('body').append(toastHtml);
    setTimeout(function () { $('.toast-notification').addClass('show'); }, 100);
    setTimeout(function () { $('.toast-notification').removeClass('show'); setTimeout(function () { $('.toast-notification').remove(); }, 300); }, 3000);
}

// Xử lý thêm vào giỏ hàng
$(document).on('submit', 'form[action*="AddToCart"]', function (e) {
    e.preventDefault();

    var form = $(this);
    var btn = form.find('button');

    // Tắt nút để tránh bấm nhiều lần
    btn.prop('disabled', true).html('<i class="fas fa-spinner fa-spin"></i> Đang thêm...');

    var formData = new FormData(this);

    $.ajax({
        url: form.attr('action'),
        type: 'POST',
        data: formData,
        processData: false,
        contentType: false,
        dataType: 'json',
        success: function (data) {
            if (data.success) {
                showToastMessage(data.message);

                // Cập nhật số lượng giỏ hàng
                var cartBadge = document.querySelector('.cart-count');
                if (cartBadge) {
                    cartBadge.textContent = data.cartCount;
                }
            } else {
                // Hiển thị thông báo lỗi
                alert(data.message);
            }
            btn.prop('disabled', false).html('<i class="fas fa-shopping-bag me-2"></i> Thêm vào giỏ');
        },
        error: function () {
            alert('Có lỗi xảy ra!');
            btn.prop('disabled', false).html('<i class="fas fa-shopping-bag me-2"></i> Thêm vào giỏ');
        }
    });
});

// Hàm hiển thị thông báo
function showToastMessage(message) {
    var container = $('#toast-container');
    if (container.length === 0) {
        container = $('<div id="toast-container"></div>').css({
            'position': 'fixed',
            'top': '100px',
            'right': '20px',
            'z-index': '9999'
        }).appendTo('body');
    }

    var toast = $('<div class="toast-message"></div>').text(message).css({
        'background': '#28a745',
        'color': 'white',
        'padding': '15px 25px',
        'border-radius': '5px',
        'margin-bottom': '10px',
        'box-shadow': '0 4px 12px rgba(0,0,0,0.15)',
        'animation': 'slideInToast 0.3s ease',
        'min-width': '250px'
    });

    container.append(toast);

    setTimeout(function () {
        toast.fadeOut(300, function () {
            $(this).remove();
        });
    }, 3000);
}