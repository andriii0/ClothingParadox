// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


function triggerCartAnimation(event) {

    const cartIcon = document.querySelector('.fa-shopping-cart');
    const cartItemCount = document.querySelector('#cart-item-count');

    if (cartIcon) {
        cartIcon.classList.add('cart-animation');
        setTimeout(() => cartIcon.classList.remove('cart-animation'), 500);
    }

    if (cartItemCount) {
        const currentCount = parseInt(cartItemCount.textContent) || 0;
        const quantityInput = document.querySelector('#quantity');
        const quantityToAdd = parseInt(quantityInput.value) || 1;
        cartItemCount.textContent = currentCount + quantityToAdd;
    }

    setTimeout(() => event.target.submit(), 350);
}

