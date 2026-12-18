(() => {
    const form = document.getElementById("prestamoForm");
    if (!form) return;

    const tipo = document.getElementById("TipoLector");
    const fechaPrestamo = document.getElementById("FechaPrestamo");
    const fechaDevolucion = document.getElementById("FechaDevolucion");
    const ayuda = document.getElementById("ayudaDevolucion");
    const plazos = { "0": 7, "1": 15, "2": 3 };

    const fechaLocal = (valor) => {
        const [y, m, d] = valor.split("-").map(Number);
        return new Date(y, m - 1, d);
    };
    const formato = (fecha) => {
        const y = fecha.getFullYear();
        const m = String(fecha.getMonth() + 1).padStart(2, "0");
        const d = String(fecha.getDate()).padStart(2, "0");
        return `${y}-${m}-${d}`;
    };

    function actualizarPlazo() {
        if (!tipo.value || !fechaPrestamo.value) {
            ayuda.textContent = "Selecciona el tipo de lector para conocer el plazo.";
            fechaDevolucion.removeAttribute("max");
            return;
        }
        const dias = plazos[tipo.value];
        const inicio = fechaLocal(fechaPrestamo.value);
        const limite = new Date(inicio);
        limite.setDate(limite.getDate() + dias);
        fechaDevolucion.min = formato(new Date(inicio.getFullYear(), inicio.getMonth(), inicio.getDate() + 1));
        fechaDevolucion.max = formato(limite);
        ayuda.textContent = `Plazo máximo: ${dias} días. Devuelve el libro hasta el ${limite.toLocaleDateString("es-BO")}.`;
        if (fechaDevolucion.value &&
            (fechaLocal(fechaDevolucion.value) <= inicio || fechaLocal(fechaDevolucion.value) > limite)) {
            fechaDevolucion.value = formato(limite);
        }
    }

    tipo.addEventListener("change", actualizarPlazo);
    fechaPrestamo.addEventListener("change", actualizarPlazo);
    document.getElementById("CodigoLector").addEventListener("input", (e) => {
        e.target.setCustomValidity("");
    });

    const hoy = new Date();
    const hoyTexto = formato(hoy);
    fechaPrestamo.max = hoyTexto;
    actualizarPlazo();

    form.addEventListener("submit", (e) => {
        const codigoLector = document.getElementById("CodigoLector");
        const nombreLector = document.getElementById("NombreLector");
        const tituloLibro = document.getElementById("TituloLibro");
        const codigoEjemplar = document.getElementById("CodigoEjemplar");

        codigoLector.value = codigoLector.value.trim();
        nombreLector.value = nombreLector.value.trim();
        tituloLibro.value = tituloLibro.value.trim();
        codigoEjemplar.value = codigoEjemplar.value.trim().toUpperCase();

        if (!/^\d{6}$/.test(codigoLector.value)) {
            codigoLector.setCustomValidity("El código del lector debe contener exactamente 6 dígitos. Ejemplo: 123456.");
        } else {
            codigoLector.setCustomValidity("");
        }

        if (!/^\d{6}$/.test(codigoLector.value) ||
            nombreLector.value.length < 3 ||
            !/^LIB-\d{4}$/.test(codigoEjemplar.value) ||
            !tituloLibro.value ||
            !tipo.value) {
            e.preventDefault();
            form.reportValidity();
        }
    });
})();
