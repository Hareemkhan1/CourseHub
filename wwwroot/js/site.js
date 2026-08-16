document.addEventListener("DOMContentLoaded", function () {

    const body = document.getElementById("pageBody");
    const button = document.getElementById("themeToggle");

    if (!button || !body)
        return;

    // Load saved theme
    const savedTheme = localStorage.getItem("theme");

    if (savedTheme === "dark") {
        enableDark();
    }
    else {
        enableLight();
    }

    button.addEventListener("click", function () {

        if (body.classList.contains("dark-mode")) {
            enableLight();
        }
        else {
            enableDark();
        }

    });

    function enableDark() {

        body.classList.add("dark-mode");

        localStorage.setItem("theme", "dark");

        button.innerHTML = "☀️ Light Mode";

    }

    function enableLight() {

        body.classList.remove("dark-mode");

        localStorage.setItem("theme", "light");

        button.innerHTML = "🌙 Dark Mode";

    }

});