
/**
 * 
 * @param { string } tipoAlerta Valores aceptados: error, informacion, advertencia, exito. Valor por defecto es vacío.
 * @param { string } titulo Titulo que se le dará a la alerta, por defecto se muestra GeCom
 * @param { string } contenido Mensaje que mostrará la alerta
 * @param { boolean } showBotonCerrar Mostrar boton cerrar en el toastr
 * @param { boolean } showProgressBar Mostrar barra de cierre en el toastr
 * @param { number } tiempoDuracion Tiempo que durará el toastr
 * 
 */
function AlertaGenericaToast(tipoAlerta = '', titulo = '', contenido, showBotonCerrar = false, showProgressBar = false, tiempoDuracion = 300) {

    titulo = titulo == '' ? '' : titulo;
    tipoAlerta = tipoAlerta == '' ? 'success' : tipoAlerta;

    switch (tipoAlerta) {
        case 'error':
            tipoAlerta = 'error'
            break;

        case 'informacion':
            tipoAlerta = 'info'
            break;

        case 'advertencia':
            tipoAlerta = 'warning'
            break;

        default:
            tipoAlerta = 'success'
            break;
    }

    //console.log(tipoAlerta);

    toastr.options = {
        "closeButton": showBotonCerrar,
        "progressBar": showProgressBar,
        "positionClass": "toast-bottom-full-width",
        "preventDuplicates": false,
        "onclick": null,
        "showDuration": tiempoDuracion,
        "showEasing": "swing",
        "hideEasing": "linear",
        "showMethod": "fadeIn",
        "hideMethod": "fadeOut"
    }

    tipoAlerta == 'error' ? toastr.error(contenido, titulo)
        : tipoAlerta == 'info' ? toastr.info(contenido, titulo)
            : tipoAlerta == 'warning' ? toastr.warning(contenido, titulo)
                : toastr.success(contenido, titulo);
}

/**
 * 
 * @param { string } tipoAlerta Valores aceptados: error, informacion, advertencia, exito. Valor por defecto es vacío.
 * @param { string } titulo Titulo que se le dará a la alerta, por defecto se muestra GeCom
 * @param { string } contenido Mensaje que mostrará la alerta
 * @param { boolean } showBotonCerrar Mostrar boton cerrar en el toastr
 * @param { boolean } showProgressBar Mostrar barra de cierre en el toastr
 * @param { number } tiempoDuracion Tiempo que durará el toastr
 * 
 */


function AlertaGenericaAceptarPerfil(titulo, contenido, funcionAceptar, tipoAlerta = '', textoAceptar = 'Aceptar') {
    var borde = '';
    var boton = '';
    var icono = ''; // 'fas fa-exclamation-circle';
    titulo = titulo === '' ? 'Excel Online' : titulo;
    textoAceptar = textoAceptar === '' ? 'Aceptar' : textoAceptar;

    switch (tipoAlerta) {
        case 'perfil':
            borde = 'yellow'; // Esto afecta el borde de la alerta.
            boton = 'btn-red'; // Clase del botón.
            icono = 'fas fa-info-circle jconfirm-icon'; // Ícono definido aquí.fas fa-exclamation-triangle jconfirm-icon
            break;

        default:
            break;
    }

    $.alert({
        theme: 'bootstrap',
        icon: icono, // Aquí defines el ícono FA que se mostrará.
        type: borde,
        title: titulo,
        animation: 'zoom',
        closeAnimation: 'scale',
        content: contenido,
        buttons: {
            botonAceptar: {
                text: textoAceptar,
                btnClass: boton,
                action: function () {
                    funcionAceptar();
                }
            }
        },
    });
}



function AlertaGenericaToastSiNo(tipoAlerta = '', titulo = '', contenido, showBotonCerrar = false, showProgressBar = false, tiempoDuracion = 300, funcionSi, funcionNo) {

    titulo = titulo == '' ? '' : titulo;
    tipoAlerta = tipoAlerta == '' ? 'Success' : tipoAlerta;

    switch (tipoAlerta) {
        case 'error':
            tipoAlerta = 'error'
            break;

        case 'informacion':
            tipoAlerta = 'info'
            break;

        case 'advertencia':
            tipoAlerta = 'warning'
            break;

        default:
            tipoAlerta = 'success'
            break;
    }

    //console.log(tipoAlerta);

    toastr.options = {
        "closeButton": showBotonCerrar,
        "progressBar": showProgressBar,
        "positionClass": "toast-bottom-full-width",
        "preventDuplicates": false,
        "onclick": null,
        "showDuration": tiempoDuracion,
        "showEasing": "swing",
        "hideEasing": "linear",
        "showMethod": "fadeIn",
        "hideMethod": "fadeOut"
    }

    toastr[tipoAlerta](contenido + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<button type='button' class='btn btn-excel-white btnAlerta' id='btnSi'>Si</button>&nbsp;&nbsp;<button type='button' class='btn btn-excel-white btnAlerta' id='btnNo'>No</button>", titulo);
    $("#btnSi").on("click", funcionSi);
    $("#btnNo").on("click", funcionNo);
}


/** Inicia una petición Ajax a partir de un formulario dado (id).
* @param {string} url Url del llamado
* @param {string} tipo verbo HTTP
* @param {string} formulario Id del formulario
*/
function PeticionAjax(url, tipo, formulario) {
    $.ajax({
        url: url,
        type: tipo,
        data: $(formulario).serialize(),
        statusCode: {
            // Correcto, mostrar alerta (sin redirección)
            200: function (result) {
                AlertaGenericaToast('advertencia', '', result, true, false, 500);
            },
            // Error en validación, result contiene mensaje de alerta.
            230: function (result) {
                AlertaGenericaToast('advertencia', '', result, true, false, 500);
            },
            // Correcto, redirección
            231: function (result) {
                window.location.href = result.value;
            },
            // Error interno
            500: function (error) {
                AlertaGenericaToast('error', '', `Algo salió mal: ${error.responseText}`, true, false, 500);
            }
        }
    });
}



function PeticionAjaxArray(url, tipo, datos) {
    $.ajax({
        url: url,
        type: tipo,
        data: JSON.stringify(datos),
        contentType: 'application/json',
        statusCode: {
            // Correcto, mostrar alerta (sin redirección)
            200: function (result) {
                AlertaGenericaToast('advertencia', '', result, true, false, 500);
            },
            // Error en validación, result contiene mensaje de alerta.
            230: function (result) {
                AlertaGenericaToast('advertencia', '', result, true, false, 500);
            },
            // Correcto, redirección
            231: function (result) {
                window.location.href = result.value;
            },
            // Error interno
            500: function (error) {
                AlertaGenericaToast('error', '', `Algo salió mal: ${error.responseText}`, true, false, 500);
            }
        }
    });
}


/** Inicia una petición Ajax a partir de un formulario dado (id).
* @param {string} url Url del llamado
* @param {string} tipo verbo HTTP
* @param {string} formulario Id del formulario
* @param {string} encabezadoAlerta Texto a mostrar en el título de la alerta
* @param {string} callback Funcion a ser ejecutada para devolver la data
*/


function PeticionAjaxData(url, tipo, data, callback) {
    $.ajax({
        url: url,
        type: tipo,
        contetnType: "application/json; charset=utf-8",
        data: data,
        statusCode: {
            // Correcto, se realiza callback
            200: function (result) {
                callback(result);
            },
            // Error en validación, result contiene mensaje de alerta.
            230: function (result) {
                AlertaGenericaToast('advertencia', '', result, true, false, 500);
             
            },
            // Correcto, redirección
            231: function (result) {
                // alert(result);
                window.location.replace = result.value;

            },
            500: function (error) {
                AlertaGenericaToast('advertencia', '', `Algo salió mal: ${error.responseText}`, true, false, 500);
               
            }
        }
    });
}

function PeticionAjaxDataWz(url, tipo, data, callback) {
    $.ajax({
        url: url,
        type: tipo,
        data: data,
        statusCode: {
            // Correcto, se realiza callback
            200: function (result) {
                callback(result);
            },
            // Error en validación, result contiene mensaje de alerta.
            230: function (result) {
                AlertaGenericaToast('advertencia', '', result, true, false, 500);
                var wizard = $('#form_wizard_1').bootstrapWizard();
                wizard.bootstrapWizard('previous');
            },
            // Correcto, redirección
            231: function (result) {
                // alert(result);
                window.location.replace = result.value;

            },
            500: function (error) {
                AlertaGenericaToast('advertencia', '', `Algo salió mal: ${error.responseText}`, true, false, 500);

            }
        }
    });
}


/** Inicia una petición Ajax a partir de un formulario dado (id).
* @param {string} url Url del llamado
* @param {string} tipo verbo HTTP
* @param {string} formulario Id del formulario
* @param {string} encabezadoAlerta Texto a mostrar en el título de la alerta
* @param {string} callback Funcion a ser ejecutada para devolver la data
*/
function PeticionAjaxDataError(url, tipo, data, callback, callbackError) {
    $.ajax({
        url: url,
        type: tipo,
        data: data,
        statusCode: {
            // Correcto, se realiza callback
            200: function (result) {
                callback(result);
            },
            // Error en validación, result contiene mensaje de alerta.
            230: function (result) {
                AlertaGenericaToast('advertencia', '', result, true, false, 500);
            },
            // Correcto, redirección
            231: function (result) {
                // alert(result);
                window.location.replace = result.value;
            },
            // Error interno
            500: function (error) {
                callbackError(error);
            }
        }
    });
}

/**
 * Muestra el logo de Excel Automotriz como loader.
 * @param {number} tiempoEsconder Tiempo que tomará el loader antes de cerrarse.
 */
function AnimacionExcelLoader(tiempoEsconder) {
    // Mostrar animación loader
    $.LoadingOverlay("show", {
        background: "rgba(55,51,56,0.8)",
        image: "/img/excel-loader.gif",
        imageAnimation: 'none',
        size: 60, //75
        maxSize: 85, //150
        minSize: 20,
    });

    // Esconder animación loader
    if (tiempoEsconder > 0) {
        EsconderAnimacionExcelLoader(tiempoEsconder);
    }
}


function AnimacionExcelLoaderDiv(tiempoEsconder, nombreDiv){
    // Mostrar animación loader
    console.log('LLegamos');

    $(nombreDiv).LoadingOverlay("show", {
        background: "rgba(55,51,56,0.8)",
        image: "/img/excel-loader.gif",
        imageAnimation: 'none',
        size: 60, //75
        maxSize: 85, //150
        minSize: 20,
    });
}

/**
 * Esconde manualmente el loader de Excel Automotriz
 * @param {number} tiempoEsconder Tiempo que tomará el loader antes de cerrarse.
 */
function EsconderAnimacionExcelLoader(tiempoEsconder) {
    setTimeout(function () {
        $.LoadingOverlay("hide");
    }, tiempoEsconder);
}

function EsconderAnimacionExcelLoaderDiv(tiempoEsconder, nombreDiv) {
    setTimeout(function () {
        $(nombreDiv).LoadingOverlay("hide");
    }, tiempoEsconder);
}

/**
 * Alerta genérica utilizando la libreria de jquery confirm
 * @param {string} titulo Título de alerta en la caja de texto.
 * @param {string} contenido Mensaje a mostrar en la alerta.
 * @param {string} funcionSi Función a ejecutar al hacer clic en Sí.
 * @param {string} funcionNo Función a ejecutar al hacer clic en No.
 * @param {string} tipoAlerta Valores aceptados: error, informacion, advertencia. Valor por defecto es vacío.
 * @param {string} textoSi Texto a mostrar en el botón Rojo, por defecto el botón es SI
 * @param {string} textoNo Texto a mostrar en el botón Dark, por defecto el botón es NO
 */
function AlertaGenericaSiNo(titulo, contenido, funcionSi, funcionNo, tipoAlerta = '', textoSi = 'Sí', textoNo = 'No', mostrarBotonAceptar = false) {
    var borde = '';
    var boton = '';
    var icono = '';/*'fas fa-exclamation-circle';*/
    titulo = titulo == '' ? 'Excel Online' : titulo;
    textoSi = textoSi === '' ? 'Sí' : textoSi;
    textoNo = textoNo === '' ? 'No' : textoNo;

    switch (tipoAlerta) {
        case 'error':
            borde = 'red';
            boton = 'btn-red';
            /*icono = 'fas fa-times';*/
            break;

        case 'informacion':
            borde = 'blue';
            boton = 'btn-blue';
            /*icono = 'fas fa-info-circle';*/
            break;

        case 'advertencia':
            borde = 'orange';
            boton = 'btn-orange';
            /*icono = 'fas fa-exclamation-triangle';*/
            break;

        default:
            break;
    }
    if (!mostrarBotonAceptar) {
        $.alert({
            theme: 'bootstrap',
            icon: icono,
            type: borde,
            title: titulo,
            animation: 'zoom',
            closeAnimation: 'scale',
            content: contenido,
            buttons: {
                botonSi: {
                    text: textoSi,
                    btnClass: boton,
                    action: function () {
                        funcionSi();
                    }
                },
                botonNo: {
                    text: textoNo,
                    //btnClass: boton,
                    action: function () {
                        funcionNo();
                    }
                }
            }
        });
    } else {
        $.alert({
            theme: 'bootstrap',
            icon: icono,
            type: borde,
            title: titulo,
            animation: 'zoom',
            closeAnimation: 'scale',
            content: contenido,
            buttons: {
                botonSi: {
                    text: "Aceptar",
                    btnClass: boton,
                    action: function () {
                        funcionSi();
                    }
                }
            }
        });
    }
    
}
/**
 * Alerta genérica utilizando la libreria de jquery confirm
 * @param {string} campo Campo a verificar si esta vacío
 * @param {string} mensaje Mensaje a mostrar para el campo vacío
 * **/
function validarCampoAlertaToast(campo, mensaje) {
    if (campo == null || campo == undefined || campo == '') {
        AlertaGenericaToast(
            'advertencia',
            ' ',
            mensaje,
            true,
            false,
            500
        );
    }
}
//Funcion para seleccionar primera linea de una grid de forma automatica.
function SelectRowTop(NombreGrid) {
    var grid = $(NombreGrid).data("kendoGrid");
    grid.content.find(".k-scrollbar-vertical").scrollTop(0);

    grid.one("dataBound", function (e) {
        //select the first row
        setTimeout(function () {
            grid.select(e.sender.tbody.find("tr:first"));
        }, 50)
    });

    //change the page to 1 when server operations are used will refresh the data
    grid.dataSource.page(1);
}

function SelectLastRow(gridSelector) {
    var grid = $(gridSelector).data("kendoGrid");
    var dataSource = grid.dataSource;

    // Obtener la última fila del DataSource
    var lastItem = dataSource.at(dataSource.total() - 1);

    if (lastItem) {
        // Buscar la fila del Grid por UID
        var row = grid.table.find("tr[data-uid='" + lastItem.uid + "']");

        // Seleccionar la fila
        grid.select(row);

        // Desplazar si es necesario
        grid.content.scrollTop(row.position().top);
    }
} 

//Funcion para activar/desactivar filtros.
function FiltroGrid(Grid) {
    var grid = $("#" + Grid).data("kendoGrid");
    var options = grid.getOptions();
    if (options.filterable) {
        grid.setOptions({
            filterable: false
        });

        $(".k-pager-sizes").addClass("CentradoPage");
        $(".k-pager-input").addClass("CentradoInput");
    }
    else {
        grid.setOptions({
            filterable: true
        });
        $(".k-pager-sizes").addClass("CentradoPage");
        $(".k-pager-input").addClass("CentradoInput");
    }
}

//Funcion para exportar data de grid a Excel
function ExportarGrid(Grid) {
    var grid = $("#" + Grid).data("kendoGrid");
    grid.saveAsExcel();
}
/**
 * Carga data existente en combobox, este se utiliza para data que se carga en el indez del controlador y se mantiene de manera general en el flujo
 * @param {any} idCombo Id del combo al que se le desea cargar la data existente
 * @param {any} valorCombo Valor que se necesita tenga el combobox de kendo
 * @param {any} textoCombo Texto que se necesita mostrar en el combobox
 * @param {any} dataSource Data (Datasource) existente que se necesita pasar al combobox
 * @param {any} valorDefecto Valor que se colocará por defecto
 */
function cargarDataDtsExistente(idCombo, valorCombo, textoCombo, dataSource, valorDefecto = null, template = null) {

    $(idCombo).kendoComboBox({
        dataTextField: textoCombo,
        dataValueField: valorCombo,
        dataSource: dataSource,
        noDataTemplate: 'No se encontraron datos',
        filter: "contains",
        template: template
    });
  
    if (valorDefecto != null) {
        $(idCombo).data("kendoComboBox").value(valorDefecto);
    }
    else {
        $(idCombo).data("kendoComboBox").value(null);
    }

}

function cargarDataDtsExistenteEstados(idCombo, valorCombo, textoCombo, dataSource, valorDefecto = null, template = null) {

    $(idCombo).kendoComboBox({
        dataTextField: textoCombo,
        dataValueField: valorCombo,
        dataSource: dataSource,
        noDataTemplate: 'No se encontraron datos',
        filter: "contains",
        template: template,
        clearButton: false
    });

    if (valorDefecto != null) {
        $(idCombo).data("kendoComboBox").value(valorDefecto);
    }
    else {
        $(idCombo).data("kendoComboBox").value(null);
    }

}

function cargarDataDtsExistenteDep(idCombo, valorCombo, textoCombo, dataSource, nombreCombo = null, valorDefecto = null, template = null) {

    $(idCombo).kendoComboBox({
        nombre: nombreCombo,
        dataTextField: textoCombo,
        dataValueField: valorCombo,
        dataSource: dataSource,
        noDataTemplate: 'No se encontraron datos',
        filter: "contains",
        template: template
    });

    if (valorDefecto != null) {
        $(idCombo).data("kendoComboBox").value(valorDefecto);
    }
    else {
        $(idCombo).data("kendoComboBox").value(null);
    }

}

var formatter = new Intl.NumberFormat('en-US', {
    style: 'currency',
    currency: 'USD',

    // These options are needed to round to whole numbers if that's what you want.
    //minimumFractionDigits: 0, // (this suffices for whole numbers, but will print 2500.10 as $2,500.1)
    //maximumFractionDigits: 0, // (causes 2500.99 to be printed as $2,501)
});

/**
 * Activa el método change luego de haber iniciado el kendo combobox
 * @param {any} idCombo Id del combo al que se activará el evento change
 * @param {any} funcion Nombre de la función que se va a desencadenar cuando se haga el método change
 */
function activarEventoChange(idCombo, funcion) {
    var combobox = $(idCombo).data("kendoComboBox");
    combobox.bind("change", funcion);
}

/**
 * Activa el método change luego de haber iniciado el kendo combobox
 * @param {any} idCombo Id del combo al que se activará el evento change
 * @param {any} funcion Nombre de la función que se va a desencadenar cuando se haga el método change
 */
function activarEventoSelect(idCombo, funcion) {
    var combobox = $(idCombo).data("kendoComboBox");
    combobox.bind("select", funcion);
}


function activaTab(tab) {
    $('.nav-tabs a[href="#' + tab + '"]').tab('show');
};

/**
 * Activa el método close luego de haber iniciado el kendo combobox
 * @param {any} idCombo Id del combo al que se activará el evento change
 * @param {any} funcion Nombre de la función que se va a desencadenar cuando se haga el método change
 */
function activarEventoClose(idCombo, funcion) {
    var combobox = $(idCombo).data("kendoComboBox");
    combobox.bind("close", funcion);
}

/**
 * Activa el método close luego de haber iniciado el kendo combobox
 * @param {any} idCombo Id del combo al que se activará el evento change
 * @param {any} funcion Nombre de la función que se va a desencadenar cuando se haga el método change
 */
function activarEventoOpen(idCombo, funcion) {
    var combobox = $(idCombo).data("kendoComboBox");
    combobox.bind("open", funcion);
}

/**
 * Actuliza en value de un KendoComboBox a multiple
 * @param {any} idCombo Id del combo al usar
 */


/**
 * Crear kendo Kombo box con template de checkbox
 * @param {any} idCombo Id del combo al usar
 * @param {any} TextField Texto del campo value
 * @param {any} ValueField  Value del option
 * @param {any} DataJson objeto a usar
 */
function CrearKendoComboBox(idCombo, TextField, ValueField, DataJson, IncluirTodos = true, funcionSelect) {
    if (IncluirTodos) {
        //var Todos = { ValueField: 'Todos', TextField: 'Todos' };
        var Todos = {};
        Todos[ValueField] = 'Todos';
        Todos[TextField] = 'Todos';
        DataJson.unshift(Todos);
    }
    $("#" + idCombo + "").kendoComboBox({
        dataTextField: TextField,
        dataValueField: ValueField,
        filter: "contains",
        dataSource: DataJson,
        autoClose: false,
        template: "<div style='width: 100%' onclick=Checked('#=data." + ValueField + "#','" + ValueField + "','" + idCombo + "')  ><input type='checkbox' id='chk_" + ValueField + "#=data." + ValueField + "#'  class='chk" + ValueField + "' value='#=data." + ValueField + " #' name='${ data." + TextField + " }' onclick=Checked('#=data." + ValueField + "#','" + ValueField + "','" + idCombo + "') />" + " &nbsp; &nbsp;" + "${ data." + TextField + " }</div>",
        select: function (e) {
            if (funcionSelect != null) {
                //console.log(e);
                if (e.dataItem != null && e.dataItem != undefined) {
                    setTimeout(funcionSelect(e), 200);
                }
            }
        },
        change: function (e) {
            //console.log(e)

            // Hace la validación si es diferente de Multiselección
            if (e.sender._cascadedValue != '(Multiple Seleccion)' && $('#'+idCombo).data("kendoComboBox").value() != '') {
                if (this.selectedIndex == -1) {
                    AlertaGenericaToast('advertencia', '', 'Debe seleccionar un ' + ValueField + ' válido', true, false, 500);
                    this.value('');
                }
            }
        },
        close: function (e) {
            //if (CerrandoDRopEstados == false) {

            //}
            //else {
            //    CerrarDRopEstados(idCombo, e);
            //}

        }
    });
}
var i = 0;
function Checked(item, ValueField, idCombo) {
    console.log(item);
    console.log(ValueField);
    var checkbo = document.querySelector('input[id="chk_' + ValueField + '' + item + '"]');
    if (!checkbo.checked) {
        checkbo.checked = true;
        LimpiarTodos(item, ValueField)
    }
    else {
        checkbo.checked = false;
        LimpiarTodos(item, ValueField)
    }

    const mytime = setTimeout(SetearMultiple, 100, item, ValueField, idCombo);
}

function LimpiarTodos(id, ValueField) {
    var CheckTodos = true;
    if (id == "Todos") {
        var IsChecked = $('#chk_' + ValueField + 'Todos').is(":checked");
        if (IsChecked == true) {
            const checkboxes = document.querySelectorAll('input[class="chk' + ValueField + '"]');
            checkboxes.forEach((checkbox) => {
                checkbox.checked = true;
            });
        }
        else {
            const checkboxes = document.querySelectorAll('input[class="chk' + ValueField + '"]');
            checkboxes.forEach((checkbox) => {
                checkbox.checked = false;
            });
        }
        return
    }
    else {
        var checkboxe = document.querySelectorAll('input[class="chk' + ValueField + '"]');
        const divsArr = Array.from(checkboxe);
        var ChekedOfElement = [];
        divsArr.forEach((element) => {
            if (element.id != 'chk_' + ValueField + 'Todos') {
                ChekedOfElement.push(element.checked);
            }
        });
        var AllCheked;
        AllCheked = ChekedOfElement.every((val, i, arr) => val === arr[0]);
        if (AllCheked == true) {
            if (ChekedOfElement[0] == true) {
                CheckTodos = true;
            }
            else {
                CheckTodos = false;
            }
        }
        else {
            CheckTodos = false;
        }
        if (CheckTodos == true) {
            var checkbo = document.querySelector('input[id="chk_' + ValueField + "Todos" + '"]');
            checkbo.checked = true;
        }
        else {
            var checkbo = document.querySelector('input[id="chk_' + ValueField + "Todos" + '"]');
            checkbo.checked = false;
            //var checkbo = document.querySelector('input[id="chk_' + ValueField + id + '"]');
            //checkbo.checked = true;
        }
    }
}



function CerrarDRop(idCombo, e, ValueField) {
    if (CerrandoDRopEstados == false) {
        e.preventDefault();
    }
    else {
        var dropdownlist = $("#" + idCombo + "").data("kendoComboBox");
        dropdownlist.close();
    }

}

/**
 * Crear kendo Kombo box con template de checkbox
 * @param {any} idCombo Id del combo al usar
 * @param {any} ValueField  Value del option
 * @param {any} Value  Value del option
 * @param {any} id objeto a usar
 */
function SeleccionandoValue(idCombo, ValueField, Value, id) {

    const checkboxes = document.querySelectorAll('input[class="chk' + ValueField + '"]');
    checkboxes.forEach((checkbox) => {
        if (checkbox.value == Value) {
            checkbox.checked = true;
        }
    });
    var cbx = $("#" + idCombo).data("kendoComboBox");
    cbx.select(id);
}

function GetValuesCheckbox(idListbox, soloCheckeados = true) {
    var valorRetornar;
    var selectedValorRetornar = [];

    if (soloCheckeados) {
        $(idListbox + ' input:checked').each(function () {
            selectedValorRetornar.push($(this).attr('value'));
        });
    }
    else {
        $(idListbox + ' input:checkbox').each(function () {
            selectedValorRetornar.push($(this).attr('value'));
        });
    }

    valorRetornar = selectedValorRetornar.toString();

    return valorRetornar;
}

function GetCantidadCheckbox(idListbox, soloCheckeados = true) {
    var valorRetornar = 0;

    if (soloCheckeados) {
        valorRetornar = $(idListbox + ' input:checked').length;
    }
    else {
        valorRetornar = $(idListbox + ' input:checkbox').length;
    }

    return valorRetornar;
}

//Funcion que selecciona la 1 linea en un grid al moverse en el paginador, metodo de uso
//  .Events(events => events
//.Page("SeleccionarPrimerLineaPaginador")
//     )
function SeleccionarPrimerLineaPaginador(e) {
    var grid = $('#' + e.sender.element[0].id).data("kendoGrid");
    grid.content.find(".k-scrollbar-vertical").scrollTop(0);

    grid.one("dataBound", function (e) {
        //select the first row
        setTimeout(function () {
            grid.select(e.sender.tbody.find("tr:first"));
        }, 50)
    });

    //change the page to 1 when server operations are used will refresh the data
    grid.dataSource.page(1);
}


//Agregar Evento al enter del boton

function AgregarEventEnter(input, funcionEvent) {
    var input = document.getElementById(input);
    input.addEventListener("keyup", function (event) {
        // Number 13 is the "Enter" key on the keyboard
        if (event.keyCode === 13) {
            funcionEvent();
        }
    });
}

function SetearMultiple(item, ValueField, idCombo) {
    if (item != "Todos") {
        var TipoSeleccion = [];
        var Descripcion = [];
        const checkboxes = document.querySelectorAll('input[class="chk' + ValueField + '"]');
        checkboxes.forEach((checkbox) => {
            if (checkbox.checked == true) {
                TipoSeleccion.push(checkbox.value);
                Descripcion.push(checkbox.name);
            }
        });

        // console.log(TipoSeleccion.length);

        //if (TipoSeleccion.length == 0) {
        //    var combobox = $("#" + idCombo).data("kendoComboBox");
        //    combobox.text('');
        //}

        if (TipoSeleccion.length > 1) {
            var combobox = $("#" + idCombo).data("kendoComboBox");
            combobox.text('(Multiple Seleccion)');
        }
        else {
            var combobox = $("#" + idCombo).data("kendoComboBox");
            combobox.text(Descripcion[0]);
        }
    }
}

/**
 * Armar arreglo de Javascript
 * @param {any} arrayRecorrer Arreglo con datos a recorrer
 * @param {any} valor Valor a colocar en el item
 * @param {any} texto Texto a colocar en el item
 * @param {any} arrayLlenar Arreglo que se llenará con los datos del arreglo a recorrer
 */
function armarArregloSiNo(arrayRecorrer, valor, texto, arrayLlenar) {
    for (var i = 0; i < arrayRecorrer.length; i++) {
        var a = {};
        a[valor] = arrayRecorrer[i].Valor;
        a[texto] = arrayRecorrer[i].Texto;
        arrayLlenar.push(a);
    }
}

/**
 * Armar arreglo de Javascript
 * @param {any} arrayEmpresas Arreglo con datos a recorrer
 * @param {any} valor Valor a colocar en el item
 * @param {any} texto Texto a colocar en el item
 * @param {any} arrayLlenar Arreglo que se llenará con los datos del arreglo a recorrer
 */
function armarArregloEmpresas(arrayEmpresas, valor, texto, arrayLlenar) {
    for (var i = 0; i < arrayEmpresas.length; i++) {
        var a = {};
        a[valor] = arrayEmpresas[i].Empresa;
        a[texto] = arrayEmpresas[i].Nombre;
        arrayLlenar.push(a);
    }
}

/**
 * Funcion para validar si todos los element de un array simple son iguales
 * @param {any} array Arreglo con datos a recorrer
 */
function allAreEqual(array) {
    const result = array.every(element => {
        if (element === array[0]) {
            return true;
        }
    });

    return result;
}