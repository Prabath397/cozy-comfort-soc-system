const apiBase = window.COZY_API_BASE || "http://localhost:5088/api";

async function apiRequest(path, options = {}) {
    const response = await fetch(`${apiBase}${path}`, {
        headers: {
            "Content-Type": "application/json",
            ...(options.headers || {})
        },
        ...options
    });

    if (!response.ok) {
        let message = `API error ${response.status}`;
        try {
            const body = await response.json();
            message = body.error || message;
        } catch {
            // Response did not include JSON.
        }
        throw new Error(message);
    }

    if (response.status === 204) {
        return null;
    }

    return response.json();
}

const USD_TO_LKR_RATE = 300;

function money(value) {
    const lkrValue = Number(value || 0) * USD_TO_LKR_RATE;

    return new Intl.NumberFormat("en-LK", {
        style: "currency",
        currency: "LKR",
        maximumFractionDigits: 0
    }).format(lkrValue);
}

function statusClass(status) {
    return `status-${String(status || "").replaceAll(" ", "")}`;
}

function showToast(message) {
    const toast = document.createElement("div");
    toast.className = "toast";
    toast.textContent = message;
    document.body.appendChild(toast);
    setTimeout(() => toast.remove(), 3000);
}
