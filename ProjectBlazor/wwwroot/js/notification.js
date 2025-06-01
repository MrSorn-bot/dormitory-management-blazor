window.ShowToastr = function (type, message) {
    if (type == "success") {
        toastr.success(message);
    }
    if (type == "error") {
        toastr.error(message);
    }
}
window.ShowSwal = function (type, message) {
    return new Promise((test) => {
        if (type == "success") {
            Swal.fire({
                title: message,
                icon: "warning",
                showCancelButton: true,
                confirmButtonColor: "#3085d6",
                cancelButtonColor: "#d33",
                confirmButtonText: "ตกลง"
            }).then((result) => {
                if (result.isConfirmed) {
                    test(true);
                } else {
                    test(false);
                }
            });
        }
        else if (type == "error") {
            Swal.fire({
                title: "Task Failed!",
                text: message,
                icon: "error"
            }).then(() => {
                test(false);
            });
        }
        else if (type == "test") {
            Swal.fire({
                icon: "success",
                title: message,
                showConfirmButton: false,
                timer: 1500
            }).then(() => {
                test(false);
            });
        }
        else if (type == "confirm") {
            Swal.fire({
                title: "ข้อมูลซ้ำ",
                text: message,
                icon: "warning",
                showCancelButton: true,
                confirmButtonColor: "#3085d6",
                cancelButtonColor: "#d33",
                confirmButtonText: "บันทึกซ้ำ",
                cancelButtonText: "ยกเลิก"
            }).then((result) => {
                test(result.isConfirmed);
            });
        }
    });
};