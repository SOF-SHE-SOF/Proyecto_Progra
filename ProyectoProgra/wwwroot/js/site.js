// Cambia entre modo claro y modo oscuro y lo guarda para la próxima vez
function cambiarTema() {
    var html = document.documentElement;
    var temaNuevo = html.getAttribute("data-bs-theme") == "dark" ? "light" : "dark";
    html.setAttribute("data-bs-theme", temaNuevo);
    localStorage.setItem("tema", temaNuevo);
    actualizarBotonTema();
}

// El botón dice a qué modo se va a cambiar
function actualizarBotonTema() {
    var boton = document.getElementById("botonTema");
    if (boton != null) {
        if (document.documentElement.getAttribute("data-bs-theme") == "dark")
            boton.textContent = "Claro";
        else
            boton.textContent = "Oscuro";
    }
}

actualizarBotonTema();
