document.querySelectorAll("button[data-password-toggle]").forEach((button) => {
    const input = document.getElementById(button.getAttribute("aria-controls"));
    if (!input || input.type !== "password") return;

    function setVisible(visible) {
        input.type = visible ? "text" : "password";
        const action = visible ? "Hide" : "Show";
        button.textContent = action;
        button.setAttribute("aria-label", action + " " + button.dataset.passwordToggle);
    }

    setVisible(false);
    button.hidden = false;
    button.addEventListener("click", () => setVisible(input.type === "password"));
});
