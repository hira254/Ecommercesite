// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// This connects the 'Filter' button logic without a full page reload if you prefer
function searchProducts() {
    let input = document.getElementById('adminSearchInput').value.toLowerCase();
    let rows = document.querySelectorAll('tbody tr');

    rows.forEach(row => {
        let name = row.querySelector('.product-name').textContent.toLowerCase();
        let category = row.querySelector('.product-category').textContent.toLowerCase();

        if (name.includes(input) || category.includes(input)) {
            row.style.display = "";
        } else {
            row.style.display = "none";
        }
    });
}