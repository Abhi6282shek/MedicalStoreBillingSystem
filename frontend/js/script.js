/* ==========================================
   PharmaSync - Central Client-Side script
   ========================================== */

const API_BASE_URL = "https://localhost:7214/api";

// Ensure the user is logged in
function checkLogin() {
    const page = window.location.pathname.split("/").pop();
    if (page !== "login.html") {
        if (localStorage.getItem("isLoggedIn") !== "true") {
            window.location.href = "login.html";
            return;
        }

        // Enforce page authorization
        const role = localStorage.getItem("role");
        const adminOnlyPages = ["stock.html", "reports.html"];
        if (adminOnlyPages.includes(page) && role !== "Admin") {
            window.location.href = "dashboard.html";
        }
    }
}

checkLogin();

document.addEventListener("DOMContentLoaded", () => {
    // Load Dark Mode setting
    const savedTheme = localStorage.getItem("theme") || "light";
    document.documentElement.setAttribute("data-theme", savedTheme);

    // Initialize UI parts (Sidebar, Loader, Toasts Container)
    initializeCommonUI();
});

// Render Sidebar dynamically to prevent duplicate HTML
function initializeCommonUI() {
    const page = window.location.pathname.split("/").pop();
    if (page === "login.html") return;

    // Create Toast Container if it doesn't exist
    if (!document.getElementById("toastContainer")) {
        const toastContainer = document.createElement("div");
        toastContainer.id = "toastContainer";
        toastContainer.className = "toast-container";
        document.body.appendChild(toastContainer);
    }

    // Create Loader Container if it doesn't exist
    if (!document.getElementById("loaderContainer")) {
        const loaderContainer = document.createElement("div");
        loaderContainer.id = "loaderContainer";
        loaderContainer.className = "loader-container";
        loaderContainer.innerHTML = '<div class="loader"></div>';
        document.body.appendChild(loaderContainer);
    }

    // Render Sidebar if a sidebar placeholder exists
    const sidebarPlaceholder = document.getElementById("sidebarPlaceholder");
    if (sidebarPlaceholder) {
        const username = localStorage.getItem("username") || "Admin";
        const role = localStorage.getItem("role") || "Admin";
        
        let navItemsHtml = `
            <li class="nav-item ${page === "dashboard.html" || page === "" ? "active" : ""}">
                <a href="dashboard.html" class="nav-link">
                    <i class="fas fa-chart-pie"></i>
                    <span>Dashboard</span>
                </a>
            </li>
            <li class="nav-item ${page === "medicines.html" ? "active" : ""}">
                <a href="medicines.html" class="nav-link">
                    <i class="fas fa-pills"></i>
                    <span>Medicines</span>
                </a>
            </li>
            <li class="nav-item ${page === "billing.html" ? "active" : ""}">
                <a href="billing.html" class="nav-link">
                    <i class="fas fa-file-invoice-dollar"></i>
                    <span>Billing</span>
                </a>
            </li>
        `;

        if (role === "Admin") {
            navItemsHtml += `
                <li class="nav-item ${page === "stock.html" ? "active" : ""}">
                    <a href="stock.html" class="nav-link">
                        <i class="fas fa-boxes"></i>
                        <span>Stock Control</span>
                    </a>
                </li>
                <li class="nav-item ${page === "reports.html" ? "active" : ""}">
                    <a href="reports.html" class="nav-link">
                        <i class="fas fa-file-alt"></i>
                        <span>Reports</span>
                    </a>
                </li>
            `;
        }

        sidebarPlaceholder.innerHTML = `
            <aside class="sidebar">
                <div>
                    <div class="brand">
                        <div class="brand-icon">
                            <i class="fas fa-prescription-bottle-alt"></i>
                        </div>
                        <span class="brand-name">PharmaSync</span>
                    </div>
                    <ul class="nav-menu">
                        ${navItemsHtml}
                    </ul>
                </div>
                <div class="sidebar-footer">
                    <div style="padding: 10px 15px; border-top: 1px solid var(--glass-border); margin-bottom: 10px; text-align: left;">
                        <div style="font-weight: bold; font-size: 0.9rem; color: var(--text-heading);">${username}</div>
                        <div style="font-size: 0.75rem; color: var(--text-muted);">${role}</div>
                    </div>
                    <button class="theme-toggle-btn" onclick="toggleTheme()" style="margin-bottom: 12px;">
                        <i class="fas fa-adjust"></i>
                        <span>Toggle Theme</span>
                    </button>
                    <button class="btn btn-danger btn-sm" onclick="logout()" style="width: 100%;">
                        <i class="fas fa-sign-out-alt"></i>
                        <span>Logout</span>
                    </button>
                </div>
            </aside>
        `;
    }
}

// Toggle light / dark mode
function toggleTheme() {
    const currentTheme = document.documentElement.getAttribute("data-theme");
    const newTheme = currentTheme === "dark" ? "light" : "dark";
    
    document.documentElement.setAttribute("data-theme", newTheme);
    localStorage.setItem("theme", newTheme);
    showToast("Theme Updated", `Switched to ${newTheme} mode.`, "info");
}

// Loading state controller
function showLoader(show) {
    const loader = document.getElementById("loaderContainer");
    if (loader) {
        if (show) loader.classList.add("active");
        else loader.classList.remove("active");
    }
}

// Custom Toast alert notifications
function showToast(title, message, type = "success") {
    const container = document.getElementById("toastContainer");
    if (!container) return;

    const toast = document.createElement("div");
    toast.className = `toast toast-${type}`;

    let iconClass = "fa-check-circle";
    if (type === "warning") iconClass = "fa-exclamation-triangle";
    if (type === "danger") iconClass = "fa-times-circle";
    if (type === "info") iconClass = "fa-info-circle";

    toast.innerHTML = `
        <div class="toast-icon">
            <i class="fas ${iconClass}"></i>
        </div>
        <div class="toast-content">
            <div class="toast-title">${title}</div>
            <div class="toast-message">${message}</div>
        </div>
    `;

    container.appendChild(toast);

    // Slide in
    setTimeout(() => {
        toast.classList.add("show");
    }, 50);

    // Slide out and remove
    setTimeout(() => {
        toast.classList.remove("show");
        setTimeout(() => {
            toast.remove();
        }, 400);
    }, 4000);
}

// Log out of session
function logout() {
    localStorage.removeItem("isLoggedIn");
    localStorage.removeItem("username");
    localStorage.removeItem("role");
    window.location.href = "login.html";
}
