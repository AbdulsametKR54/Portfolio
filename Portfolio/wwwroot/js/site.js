document.addEventListener("DOMContentLoaded", function () {
    console.log("site.js başarıyla yüklendi.");


    // 1. SİLME ONAYI (.btn-delete)
    document.addEventListener("click", function (e) {
        const deleteBtn = e.target.closest(".btn-delete");
        if (!deleteBtn) return;

        // Silme butonunun bağlı olduğu formu bul.
        const deleteForm = deleteBtn.closest("form");

        // Form yoksa işlemi durdur.
        if (!deleteForm) return;

        e.preventDefault();

        const itemName = deleteBtn.getAttribute("data-item-name") || "Bu kaydı";

        // SweetAlert mevcut değilse normal confirm kullan.
        if (typeof Swal === "undefined") {
            if (confirm(`${itemName} silmek istediğinize emin misiniz?`)) {
                deleteForm.submit();
            }
            return;
        }

        Swal.fire({
            title: "Emin misiniz?",
            text: `${itemName} silmek istediğinize emin misiniz? Bu işlem geri alınamaz!`,
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#8276D9",
            cancelButtonColor: "#E11D48",
            confirmButtonText: "Evet, Sil!",
            cancelButtonText: "Vazgeç"
        }).then((result) => {
            if (result.isConfirmed) {
                deleteForm.submit();
            }
        });
    });


    // 2. BAŞARI BİLDİRİMİ (TempData["Success"])
    const successVal = document.body.getAttribute("data-swal-success");
    if (successVal && successVal.trim() !== "" && successVal !== "null") {
        Swal.fire({
            title: "İşlem başarıyla tamamlandı",
            icon: "success",
            draggable: true,
            timer: 2000,
            timerProgressBar: true,
            confirmButtonColor: "#8276D9",
            confirmButtonText: "Tamam"
        });
    }

    // 3. HATA BİLDİRİMİ (TempData["Error"])
    const errorVal = document.body.getAttribute("data-swal-error");
    if (errorVal && errorVal.trim() !== "" && errorVal !== "null") {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: errorVal,
            footer: '<a href="javascript:void(0);" onclick="window.location.reload();" style="color: #4F46E5; font-weight: 600; text-decoration: none;"><i class="bi bi-arrow-clockwise"></i> Sayfayı Yenile</a>',
            confirmButtonColor: "#E11D48",
            confirmButtonText: "Kapat"
        });
    }
});