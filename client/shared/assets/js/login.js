const loginForm = document.querySelector("[data-login]");

if (loginForm) {
    loginForm.addEventListener("submit", login);
}

async function login(event) {
    event.preventDefault();
    const message = document.querySelector("[data-login-message]");
    const formData = new FormData(loginForm);
    const role = String(loginForm.dataset.role || "");

    try {
        const result = await apiRequest("/auth/login", {
            method: "POST",
            body: JSON.stringify({
                username: formData.get("username"),
                password: formData.get("password"),
                role
            })
        });

        sessionStorage.setItem("cozyUser", JSON.stringify(result));
        window.location.href = "dashboard.php";
    } catch (error) {
        message.className = "message";
        message.textContent = error.message;
    }
}
