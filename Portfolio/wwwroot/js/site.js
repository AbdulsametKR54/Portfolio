// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener("DOMContentLoaded", function () {

    // 1. GLOBAL SİLME ONAYI (.btn-delete)
    document.addEventListener("click", function (e) {
        const deleteBtn = e.target.closest(".btn-delete");
        if (!deleteBtn) return;

        e.preventDefault();

        const targetUrl = deleteBtn.getAttribute("href");
        if (!targetUrl || targetUrl === "#") return;

        const itemName = deleteBtn.getAttribute("data-item-name") || "Bu kaydı";

        if (typeof Swal === "undefined") {
            if (confirm(`${itemName} silmek istediğinize emin misiniz?`)) {
                window.location.href = targetUrl;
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
                window.location.href = targetUrl;
            }
        });
    });

    // 2. SABİT BAŞARI ALERTI (İçi boş değilse direkt çalışır)
    const isSuccess = document.body.getAttribute("data-swal-success");
    if (isSuccess && isSuccess.trim() !== "" && isSuccess !== "null") {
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

    // 3. BACKEND'DEN GELEN DİNAMİK HATA ALERTI
    const errorMsg = document.body.getAttribute("data-swal-error");
    if (errorMsg && errorMsg.trim() !== "" && errorMsg !== "null") {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: errorMsg,
            footer: '<button onclick="window.location.reload();" style="background: #EEF2FF; color: #4F46E5; border: 1px solid #C7D2FE; padding: 6px 14px; border-radius: 8px; font-size: 0.82rem; font-weight: 600; cursor: pointer;"><i class="bi bi-arrow-clockwise"></i> Sayfayı Yenile</button>'            confirmButtonColor: "#E11D48",
            confirmButtonText: "Kapat"
        });
    }

});