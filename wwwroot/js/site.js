
document.addEventListener("DOMContentLoaded", function () {

        var sidebar = document.getElementById("sidebar");
        var mainContent = document.getElementById("mainContent");
        var toggleButton = document.getElementById("toggleMenu");
        // Gérer l'affichage du menu au clic
        toggleButton.addEventListener("click", function () {
            if (sidebar.style.display === "none") {
                sidebar.style.display = "block";
                mainContent.classList.remove("col-md-12");
                mainContent.classList.add("col-md-10");
            } else {
                sidebar.style.display = "none";
                mainContent.classList.remove("col-md-10");
                mainContent.classList.add("col-md-12");
            }
        });
    const themeToggle = document.getElementById('themeToggle');
    if (themeToggle) {
        themeToggle.addEventListener('click', function () {
            document.body.classList.toggle('dark-theme');
            const icon = this.querySelector('i');
            if (document.body.classList.contains('dark-theme')) {
                icon.classList.replace('fa-moon', 'fa-sun');
                localStorage.setItem('theme', 'dark');
            } else {
                icon.classList.replace('fa-sun', 'fa-moon');
                localStorage.setItem('theme', 'light');
            }
        });
        // Charger le thème sauvegardé
        if (localStorage.getItem('theme') === 'dark') {
            document.body.classList.add('dark-theme');
            themeToggle.querySelector('i').classList.replace('fa-moon', 'fa-sun');
        }
    }

    });