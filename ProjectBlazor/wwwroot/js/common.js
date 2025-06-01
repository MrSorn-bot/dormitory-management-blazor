// ==== Bootstrap Modal: Show/Hide ====
function ShowConfirmationModal() {
    const modalEl = document.getElementById('exampleModal');
    if (modalEl) {
        bootstrap.Modal.getOrCreateInstance(modalEl).show();
    }
}

function HideConfirmationModal() {
    const modalEl = document.getElementById('exampleModal');
    if (modalEl) {
        bootstrap.Modal.getOrCreateInstance(modalEl).hide();
    }
}

// ==== SweetAlert2 Confirm Dialog ====
window.showDeleteConfirmation = async function () {
    return await Swal.fire({
        title: 'คุณแน่ใจไหม?',
        text: "หากลบแล้วจะไม่สามารถกู้คืนได้!",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#3085d6',
        cancelButtonColor: '#d33',
        confirmButtonText: 'ลบเลย',
        cancelButtonText: 'ยกเลิก'
    }).then((result) => {
        return result.isConfirmed;
    });
};

// ==== Enable all Bootstrap Tooltips ====
window.enableTooltips = function () {
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });
};
