function realizarOferta(id) {

    alert(
        "Subasta seleccionada: #" + id
    );

}


function buscarProducto() {

    const texto =
        document.getElementById("searchInput").value;

    if (texto.trim() === "") {

        alert("Escribe un producto para buscar.");

        return;
    }

    alert(
        "Buscando: " + texto
    );

    function cerrarAlerta() {
        const alerta = document.getElementById("alertaOferta");

        if (alerta) {
            alerta.style.opacity = "0";

            setTimeout(function () {
                alerta.remove();
            }, 200);
        }
    }

    function mostrarPasswordModal() {

    const password = document.getElementById("modalPassword");
    const boton = document.querySelector(".login-eye");

    if (password.type === "password") {

        password.type = "text";
        boton.textContent = "🙈";

    } else {

        password.type = "password";
        boton.textContent = "👁";

    }
}
}