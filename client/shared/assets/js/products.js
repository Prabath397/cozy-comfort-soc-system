const productGrid = document.querySelector("[data-products]");

if (productGrid) {
    loadProducts();
}

async function loadProducts() {
    productGrid.innerHTML = "<p>Loading products...</p>";
    try {
        const products = await apiRequest("/products");
        productGrid.innerHTML = products.map(renderProduct).join("");
        productGrid.querySelectorAll("[data-add]").forEach((button) => {
            button.addEventListener("click", () => addToCart(Number(button.dataset.add)));
        });
    } catch (error) {
        productGrid.innerHTML = `<p class="message">${error.message}</p>`;
    }
}

function renderProduct(product) {
    return `
        <article class="card">
            <img class="product-image" src="${product.imageUrl}" alt="${product.name}">
            <div class="card-body">
                <span class="badge">${product.material}</span>
                <h3>${product.name}</h3>
                <p class="muted">${product.description}</p>
                <p>${product.size} size</p>
                <p class="price">${money(product.price)}</p>
                <button data-add="${product.id}">Add to cart</button>
            </div>
        </article>
    `;
}

function addToCart(productId) {
    const cart = JSON.parse(localStorage.getItem("cozyCart") || "[]");
    const existing = cart.find((item) => item.productId === productId);
    if (existing) {
        existing.quantity += 1;
    } else {
        cart.push({ productId, quantity: 1 });
    }
    localStorage.setItem("cozyCart", JSON.stringify(cart));
    showToast("✓ Added to cart");
}
