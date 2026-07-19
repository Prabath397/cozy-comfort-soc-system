const dashboard = document.querySelector("[data-dashboard]");

if (dashboard) {
    initDashboard();
}

async function initDashboard() {
    const role = dashboard.dataset.dashboard;
    const user = JSON.parse(sessionStorage.getItem("cozyUser") || "null");

    if (!user || user.role !== role) {
        window.location.href = "login.php";
        return;
    }

    document.querySelector("[data-user]").textContent = user.displayName;
    document.querySelector("[data-logout]").addEventListener("click", () => {
        sessionStorage.removeItem("cozyUser");
        window.location.href = "login.php";
    });

    await refreshDashboard(role);

    const manualForm = document.querySelector("[data-manual-request]");
    if (manualForm) {
        manualForm.addEventListener("submit", (event) => createManualRequest(event, role));
    }
}

async function refreshDashboard(role) {
    const [products, inventory, requests, notifications] = await Promise.all([
        apiRequest("/products"),
        apiRequest(`/inventory?ownerType=${role}`),
        apiRequest(`/requests?role=${role}`),
        apiRequest(`/notifications?role=${role}`)
    ]);

    renderStats(inventory, requests, notifications);
    renderInventory(products, inventory, role);
    renderRequests(products, requests, role);
    renderNotifications(notifications);

    if (role === "Seller") {
        const orders = await apiRequest("/orders");
        renderOrders(products, orders);
    }

    fillProductOptions(products);
}

function renderStats(inventory, requests, notifications) {
    const totalStock = inventory.reduce((sum, item) => sum + item.quantity, 0);
    const pending = requests.filter((request) => request.status === "Pending").length;
    const unread = notifications.filter((note) => !note.isRead).length;
    document.querySelector("[data-stats]").innerHTML = `
        <div class="stat"><span>Total stock</span><strong>${totalStock}</strong></div>
        <div class="stat"><span>Pending requests</span><strong>${pending}</strong></div>
        <div class="stat"><span>Unread notifications</span><strong>${unread}</strong></div>
    `;
}

function renderInventory(products, inventory, role) {
    const container = document.querySelector("[data-inventory]");
    container.innerHTML = inventory.map((item) => {
        const product = products.find((entry) => entry.id === item.blanketModelId);
        return `
            <div class="dashboard-row">
                <div>
                    <strong>${product?.name || "Unknown product"}</strong>
                    <p class="muted">${item.ownerName}</p>
                </div>
                <span class="badge">${role}</span>
                <strong>${item.quantity} units</strong>
                <form data-stock-form data-owner="${role}" data-product="${item.blanketModelId}" class="actions">
                    <input type="number" name="quantity" min="0" value="${item.quantity}">
                    <button>Update</button>
                </form>
            </div>
        `;
    }).join("");

    container.querySelectorAll("[data-stock-form]").forEach((form) => {
        form.addEventListener("submit", updateStock);
    });
}

async function updateStock(event) {
    event.preventDefault();
    const form = event.currentTarget;
    const role = document.querySelector("[data-dashboard]").dataset.dashboard;
    const newQuantity = Number(new FormData(form).get("quantity"));
    await apiRequest(`/inventory/${form.dataset.owner}/${form.dataset.product}`, {
        method: "PUT",
        body: JSON.stringify({ quantity: newQuantity })
    });
    showToast(`Stock updated to ${newQuantity} units`);
    await refreshDashboard(role);
}

function renderRequests(products, requests, role) {
    const container = document.querySelector("[data-requests]");
    if (requests.length === 0) {
        container.innerHTML = "<p class='message'>No service requests yet.</p>";
        return;
    }

    container.innerHTML = requests.map((request) => {
        const product = products.find((entry) => entry.id === request.blanketModelId);
        const canResolve = request.targetRole === role && request.status === "Pending";
        return `
            <div class="list-item">
                <h3>Request #${request.id} <span class="${statusClass(request.status)}">${request.status}</span></h3>
                <p><strong>${request.sourceRole}</strong> to <strong>${request.targetRole}</strong> | ${product?.name || "Product"} | ${request.quantity} units</p>
                <p class="muted">${request.notes || "No notes"}</p>
                ${request.relatedOrderId ? `<p class="badge">Order #${request.relatedOrderId}</p>` : ""}
                ${canResolve ? `
                    <div class="actions">
                        <button class="success" data-approve="${request.id}">Approve</button>
                        <button class="danger" data-reject="${request.id}">Reject</button>
                    </div>` : ""}
            </div>
        `;
    }).join("");

    container.querySelectorAll("[data-approve]").forEach((button) => {
        button.addEventListener("click", () => resolveRequest(Number(button.dataset.approve), true));
    });
    container.querySelectorAll("[data-reject]").forEach((button) => {
        button.addEventListener("click", () => resolveRequest(Number(button.dataset.reject), false));
    });
}

async function resolveRequest(id, approve) {
    const role = document.querySelector("[data-dashboard]").dataset.dashboard;
    await apiRequest(`/requests/${id}/${approve ? "approve" : "reject"}`, {
        method: "POST",
        body: JSON.stringify({ notes: approve ? "Approved from dashboard." : "Rejected from dashboard." })
    });
    await refreshDashboard(role);
}

function renderNotifications(notifications) {
    const container = document.querySelector("[data-notifications]");
    container.innerHTML = notifications.slice(0, 8).map((note) => `
        <div class="list-item">
            <h3>${note.title}</h3>
            <p>${note.message}</p>
            <p class="muted">${new Date(note.createdAt).toLocaleString()}</p>
        </div>
    `).join("") || "<p class='message'>No notifications yet.</p>";
}

function renderOrders(products, orders) {
    const container = document.querySelector("[data-orders]");
    container.innerHTML = orders.map((order) => {
        const product = products.find((entry) => entry.id === order.blanketModelId);
        return `
            <div class="list-item">
                <h3>Order #${order.id} <span class="${statusClass(order.status)}">${order.status}</span></h3>
                <p>${order.customerName} | ${order.customerEmail}</p>
                <p>${product?.name || "Product"} | ${order.quantity} units | ${money(order.totalAmount)}</p>
                <p class="muted">${order.message}</p>
                <div class="actions">
                    <button data-notify="${order.id}" ${order.customerNotified ? "disabled" : ""}>Notify customer</button>
                </div>
            </div>
        `;
    }).join("") || "<p class='message'>No customer orders yet.</p>";

    container.querySelectorAll("[data-notify]").forEach((button) => {
        button.addEventListener("click", () => notifyCustomer(Number(button.dataset.notify)));
    });
}

async function notifyCustomer(id) {
    await apiRequest(`/orders/${id}/notify`, {
        method: "POST",
        body: JSON.stringify({ message: "Customer has been updated by the seller dashboard." })
    });
    await refreshDashboard("Seller");
}

function fillProductOptions(products) {
    document.querySelectorAll("[data-product-options]").forEach((select) => {
        select.innerHTML = products.map((product) => `<option value="${product.id}">${product.name}</option>`).join("");
    });
}

async function createManualRequest(event, role) {
    event.preventDefault();
    const form = event.currentTarget;
    const formData = new FormData(form);
    const targetRole = role === "Seller" ? "Distributor" : "Manufacturer";

    await apiRequest("/requests", {
        method: "POST",
        body: JSON.stringify({
            sourceRole: role,
            targetRole,
            blanketModelId: Number(formData.get("blanketModelId")),
            quantity: Number(formData.get("quantity")),
            relatedOrderId: null,
            notes: formData.get("notes")
        })
    });

    form.reset();
    await refreshDashboard(role);
}
