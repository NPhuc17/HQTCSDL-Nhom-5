let currentPrice = 26990000;
let selectedColorName = 'Đen Titan';
let selectedStorageName = '128GB';

// ------------------------------------------
// KHAI BÁO CÁC INPUT ẨN CỦA FORM MVC
// ------------------------------------------
const inputColor = document.getElementById('inputColor');
const inputStorage = document.getElementById('inputStorage');
const inputQuantity = document.getElementById('inputQuantity');
const quantityInput = document.getElementById('quantity');


// ------------------------------------------
// CÁC HÀM TƯƠNG TÁC
// ------------------------------------------

function thongBao() {
    alert("Tính năng tìm kiếm sẽ được thêm vào sau!");
}

function changeImage(src) {
    const mainImage = document.getElementById('mainImage');
    const thumbnails = document.querySelectorAll('.thumbnail');
    mainImage.src = src;

    // Sử dụng event.currentTarget (cần truyền event vào hàm nếu gọi từ HTML)
    // Hoặc dùng EventListener trong JS
    // Tạm thời giữ nguyên logic cơ bản
    thumbnails.forEach(thumb => thumb.classList.remove('active'));
    event.currentTarget.classList.add('active');
}

/**
 * Cập nhật lựa chọn màu sắc và lưu giá trị vào input ẩn MVC.
 */
function selectColor(element) {
    const colorOptions = document.querySelectorAll('.color-option');
    const colorName = element.getAttribute('data-color');

    colorOptions.forEach(option => option.classList.remove('active'));
    element.classList.add('active');
    selectedColorName = colorName;
    document.getElementById('selectedColor').textContent = colorName;

    // CẬP NHẬT INPUT ẨN CHO CONTROLLER
    if (inputColor) {
        inputColor.value = colorName;
    }
}

/**
 * Cập nhật lựa chọn dung lượng, giá và lưu giá trị vào input ẩn MVC.
 */
function selectStorage(element, price) {
    const storageOptions = document.querySelectorAll('.storage-option');
    const storageName = element.getAttribute('data-storage');

    storageOptions.forEach(option => option.classList.remove('active'));

    element.classList.add('active');

    // Xử lý giá
    // (Giả định giá truyền vào đã bao gồm dấu phân cách, ví dụ: '26.990.000')
    const priceCleaned = price.replace(/\./g, '');
    currentPrice = Number(priceCleaned);
    selectedStorageName = storageName;

    const priceElement = document.querySelector('.price');
    if (priceElement) {
        priceElement.textContent = (currentPrice).toLocaleString('vi-VN') + ' VNĐ';
    }

    // CẬP NHẬT INPUT ẨN CHO CONTROLLER
    if (inputStorage) {
        inputStorage.value = storageName;
    }
}

/**
 * Thay đổi số lượng và lưu giá trị vào input ẩn MVC.
 */
function changeQuantity(delta) {
    let currentQuantity = parseInt(quantityInput.value);

    if (isNaN(currentQuantity)) {
        currentQuantity = 1;
    }

    currentQuantity += delta;

    if (currentQuantity < 1) currentQuantity = 1;
    if (currentQuantity > 10) currentQuantity = 10;

    quantityInput.value = currentQuantity;

    // CẬP NHẬT INPUT ẨN CHO CONTROLLER
    if (inputQuantity) {
        inputQuantity.value = currentQuantity;
    }
}


// ------------------------------------------
// CÁC HÀM GỬI DỮ LIỆU/CHUYỂN HƯỚNG
// ------------------------------------------

/**
 * Thêm vào giỏ hàng: Kích hoạt form submit để gửi dữ liệu lên Controller.
 */
function addToCart() {
    // Không cần alert(). Chỉ cần kích hoạt form submit.
    const form = document.getElementById('addToCartForm');
    if (form) {
        // Cập nhật giá trị Quantity cuối cùng trước khi submit
        if (inputQuantity && quantityInput) {
            inputQuantity.value = quantityInput.value;
        }
        form.submit();
    }
}

/**
 * Mua ngay: Giống như AddToCart, nhưng có thể thêm logic chuyển hướng sau.
 * CHÚ Ý: Hành động này thường được xử lý qua ActionLink hoặc Button type="submit" 
 * trên View CSHTML, không cần JS này nữa.
 */
/*
function buyNow() {
    // Hàm này nên được xử lý trên View CSHTML để chuyển hướng
    // Ví dụ: window.location.href = '@Url.Action("Index", "Cart")';
}
*/