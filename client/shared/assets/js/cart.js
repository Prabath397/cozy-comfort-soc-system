const cartContainer = document.querySelector("[data-cart]");
const checkoutForm = document.querySelector("[data-checkout]");
let cartProducts = [];

if (cartContainer) {
    loadCart();
}

if (checkoutForm) {
    checkoutForm.addEventListener("submit", checkout);
}

async function loadCart() {
    const cart = getCart();
    if (cart.length === 0) {
        cartContainer.innerHTML = "<p class='message'>Your cart is empty.</p>";
        return;
    }

    const products = await apiRequest("/products");
    cartProducts = cart.map((item) => ({
        ...item,
        product: products.find((product) => product.id === item.productId)
    })).filter((item) => item.product);

    renderCart();
}

function renderCart() {
    const total = cartProducts.reduce((sum, item) => sum + item.product.price * item.quantity, 0);
    cartContainer.innerHTML = cartProducts.map((item) => `
        <div class="cart-line">
            <div>
                <strong>${item.product.name}</strong>
                <p class="muted">${item.product.material} | ${item.product.size}</p>
            </div>
            <div class="qty-control">
                <button data-minus="${item.productId}">-</button>
                <input value="${item.quantity}" readonly>
                <button data-plus="${item.productId}">+</button>
            </div>
            <strong>${money(item.product.price * item.quantity)}</strong>
            <button class="danger" data-remove="${item.productId}">Remove</button>
        </div>
    `).join("") + `<h2>Total: ${money(total)}</h2>`;

    cartContainer.querySelectorAll("[data-minus]").forEach((button) => button.addEventListener("click", () => changeQty(Number(button.dataset.minus), -1)));
    cartContainer.querySelectorAll("[data-plus]").forEach((button) => button.addEventListener("click", () => changeQty(Number(button.dataset.plus), 1)));
    cartContainer.querySelectorAll("[data-remove]").forEach((button) => button.addEventListener("click", () => removeItem(Number(button.dataset.remove))));
}

function getCart() {
    return JSON.parse(localStorage.getItem("cozyCart") || "[]");
}

function saveCart(cart) {
    localStorage.setItem("cozyCart", JSON.stringify(cart));
}

function changeQty(productId, change) {
    const cart = getCart().map((item) => item.productId === productId
        ? { ...item, quantity: Math.max(1, item.quantity + change) }
        : item);
    saveCart(cart);
    const newQty = cart.find(item => item.productId === productId)?.quantity || 0;
    showToast(`Quantity updated to ${newQty}`);
    loadCart();
}

function removeItem(productId) {
    saveCart(getCart().filter((item) => item.productId !== productId));
    showToast("Item removed from cart");
    loadCart();
}

async function checkout(event) {
    event.preventDefault();
    const message = document.querySelector("[data-checkout-message]");
    const formData = new FormData(checkoutForm);
    const customerName = String(formData.get("customerName") || "").trim();
    const customerEmail = String(formData.get("customerEmail") || "").trim();
    const cart = getCart();

    if (cart.length === 0) {
        message.textContent = "Add at least one blanket before checkout.";
        message.className = "message";
        return;
    }

    try {
        const created = [];
        for (const item of cart) {
            const order = await apiRequest("/orders", {
                method: "POST",
                body: JSON.stringify({
                    customerName,
                    customerEmail,
                    blanketModelId: item.productId,
                    quantity: item.quantity
                })
            });
            created.push(order);
        }

        localStorage.removeItem("cozyCart");
        cartContainer.innerHTML = "";
        message.className = "message";
        message.innerHTML = `Order request sent. Reference IDs: ${created.map((order) => `#${order.id}`).join(", ")}.`;
        showToast("✓ Order placed successfully!");
    } catch (error) {
        message.className = "message";
        message.textContent = error.message;
    }
}
