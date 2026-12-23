// Select every password toggle button.
document.querySelectorAll("button[data-toggle-password]").forEach(function (button) {
    // Handle clicks on each toggle button.
    button.addEventListener("click", function () {
        // Find the input linked by the button's data attribute.
        const input = document.getElementById(button.dataset.togglePassword);
        if (!input) {
            return;
        }

        // Switch the input between hidden and visible text.
        input.type = input.type === "password" ? "text" : "password";

        // Keep the button's accessible state in sync with the input.
        const isVisible = input.type === "text";
        button.setAttribute("aria-pressed", isVisible ? "true" : "false");
        button.setAttribute("aria-label", isVisible ? "Hide password" : "Show password");
    });
});
