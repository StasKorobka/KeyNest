// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// Global toast helper - works on every page
function showToast(message, type = 'success') {
    const toastEl = document.getElementById('globalToast');
    const toastBody = document.getElementById('toastBody');

    // Set color
    if (type === 'success') {
        toastEl.className = 'toast align-items-center text-white bg-success border-0';
    } else if (type === 'error' || type === 'danger') {
        toastEl.className = 'toast align-items-center text-white bg-danger border-0';
    } else if (type === 'warning') {
        toastEl.className = 'toast align-items-center text-white bg-warning border-0';
    }

    toastBody.textContent = message;

    // Show toast
    const toast = new bootstrap.Toast(toastEl, {
        autohide: true,
        delay: type === 'success' ? 2800 : 4000   // 3 sec for success, 5 sec for errors
    });
    toast.show();
}