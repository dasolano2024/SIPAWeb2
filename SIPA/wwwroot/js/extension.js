// Extensiones para funciones JQuery.
jQuery.fn.extend({
    // Restringe los valores a ingresar a números únicamente.
    soloNumeros: function () {
        $(this).keypress(function (e) {
            var charCode = (e.which) ? e.which : e.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }
        });
    }
});