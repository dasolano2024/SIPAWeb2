self.onmessage = function (event) {
    var url = event.data.url; // URL de la API
    var tipo = event.data.tipo; // Tipo de petición (GET, POST, etc.)
    var formData = event.data.formData; // Datos del formulario serializados

    var xhr = new XMLHttpRequest();
    xhr.open(tipo, url, true);
    xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');

    xhr.onload = function () {
        if (xhr.status >= 200 && xhr.status < 400) {
            var result = xhr.responseText;
            // Manejar la respuesta exitosa
            self.postMessage(result);
        } else {
            var error = 'Error en la petición: ' + xhr.status;
            // Manejar el error
            self.postMessage({ error: error });
        }
    };

    xhr.onerror = function () {
        var error = 'Error en la petición: ' + xhr.status;
        // Manejar el error
        self.postMessage({ error: error });
    };

    xhr.send(formData);
};