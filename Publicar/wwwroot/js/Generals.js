const maxAllowedSizeImage = 10 * 1024 * 1024;
const maxAllowedSizeFile = 50 * 1024 * 1024;

function Func_DataTable(Tabla, Paginado = true, Info = true, Buscador = true, Order = 0, Order2 = "asc", Menu = 10, Columnas = "_all", Visible = true) {
    $("#" + Tabla).DataTable({
        "paging": Paginado,
        "info": Info,
        "searching": Buscador,
        "order": [[Order, Order2]],
        "lengthMenu": [[(Menu * 1), (Menu * 2), (Menu * 3), (Menu * 4), (Menu * 5), -1], [(Menu * 1), (Menu * 2), (Menu * 3), (Menu * 4), (Menu * 5), "Todos"]],
        "language": {
            "decimal": "",
            "emptyTable": "No hay elementos disponibles",
            "info": "Mostrando _START_ a _END_ de _TOTAL_ filas.",
            "infoEmpty": "Mostrando 0 a 0 de 0 filas.",
            "infoFiltered": "(filtrado de _MAX_ entradas)",
            "infoPostFix": "",
            "thousands": ",",
            "lengthMenu": "Mostrar _MENU_ filas",
            "loadingRecords": "Cargando...",
            "processing": "Procesando...",
            "search": "Buscar",
            "zeroRecords": "No hay coincidencias.",
            "paginate": {
                "first": "Primero",
                "last": "Último",
                "next": "Siguiente",
                "previous": "Anterior"
            },
            "aria": {
                "sortAscending": ": activar para ordenar ascendentemente",
                "sortDescending": ": activar para ordenar descendentemente"
            }
        },
        "columnDefs": [
            {
                "targets": Columnas,
                "visible": Visible
            }
        ],
        "sPaginationType": "full_numbers"
    });
}

function Func_SearchDataTable(Tabla, Search) {
    $("#" + Tabla).DataTable().search(Search).draw();
}

function DestroyDataTable(Tabla) {
    $("#" + Tabla).DataTable().destroy();
}

function BorrarFilasTabla(Fila) {
    $("." + Fila).remove();
}

function Func_ModalNotificaciones(titulo, cuerpo, pie) {
    $("#TituloNotificacion").html("");
    $("#CuerpoNotificacion").html("");
    $("#PieNotificacion").html("");
    $("#TituloNotificacion").html(titulo);
    $("#CuerpoNotificacion").html(cuerpo);
    $("#PieNotificacion").html(pie);
    $("#ModalNotificaciones").modal("show");
}

function Func_SoloNumeros(e) {
    var keynum = window.event ? window.event.keyCode : e.which;
    if ((keynum == 8) || (keynum == 46)) {
        return true;
    }

    return /\d/.test(String.fromCharCode(keynum));
}

function Func_FormatoMoneda(amount, decimals) {
    amount += '';
    Monto = amount;
    amount = parseFloat(amount.replace(/[^0-9\.]/g, ''));
    decimals = decimals || 0;

    if (isNaN(amount) || amount === 0)
        return parseFloat(0).toFixed(decimals);

    amount = '' + amount.toFixed(decimals);
    var amount_parts = amount.split('.'),
        regexp = /(\d+)(\d{3})/;
    while (regexp.test(amount_parts[0]))
        amount_parts[0] = amount_parts[0].replace(regexp, '$1' + ',' + '$2');

    if (Monto.includes("-")) {
        return "-" + amount_parts.join('.');
    } else {
        return amount_parts.join('.');
    }
}

function Func_LimpiarMoneda(numero) {
    if (numero == 0 || numero == "0") {
        return numero;
    } else {
        if (numero.includes('$')) {
            while (numero.includes('$')) {
                numero = numero.replace("$", "");
            }
        }
        if (numero.includes(',')) {
            while (numero.includes(',')) {
                numero = numero.replace(",", "");
            }
        }
    }

    return numero.trim().replace(/\s+/g, '');
}

function Func_DespliegaConfirmacion(title, text, type, btnConfirm, btnCancel, next) {
    swal.fire({
        title: title,
        text: text,
        icon: type,
        showCancelButton: true,
        confirmButtonColor: '#3085d6',
        cancelButtonColor: '#d33',
        cancelButtonText: btnCancel,
        confirmButtonText: btnConfirm,
        allowOutsideClick: false,
        allowEscapeKey: false,
        reverseButtons: true
    }).then((function (result) {
        next(result.value)
    }));
}

function Func_Aviso(title, text, type) {
    swal.fire({
        title: title,
        text: text,
        icon: type,
        allowOutsideClick: false,
        allowEscapeKey: false,
        reverseButtons: true
    });
}

function Func_Cargando(title = "Cargando...") {
    swal.fire({
        title: title,
        allowOutsideClick: false,
        didOpen: function () {
            swal.showLoading()
        }
    });
}

function Datepicker() {
    $(".Fecha").datepicker({
        format: 'dd-mm-yyyy',
        language: 'es'
    });
}

function Datepicker_Month() {
    $(".FechaMes").datepicker({
        format: "mm-yyyy",
        viewMode: "months",
        minViewMode: "months",
        language: 'es'
    });
}

function Datepicker_Year() {
    $(".FechaAnyo").datepicker({
        format: "yyyy",
        viewMode: "years",
        minViewMode: "years",
        language: 'es'
    });
}

function GetFileData(path) {
    return new Promise((resolve, reject) => {
        if (path) {
            const reader = new FileReader();
            reader.onload = function (response) {
                const buffer = new Uint8Array(response.target.result);
                resolve(Array.from(buffer));
            }

            reader.onerror = reject;
            reader.readAsArrayBuffer(path);
        } else {
            resolve(null);
        }
    });
}

function SetActiveNav(activeItem, activeForm) {
    $('.navForm').removeClass('active').addClass('text-primary');
    $('.contractForm').addClass('d-none');
    activeItem.addClass('active').removeClass('text-primary');
    activeForm.removeClass('d-none');
}

function convertDate(dateString) {
    if (dateString == null || dateString == "") {
        return "";
    } else {
        var p = dateString.split(/\D/g);
        return [p[2], p[1], p[0]].join("-");
    }
}

function VerifyTypeImage(path) {
    if (path == 'image/jpg') {
        return true;
    }
    if (path == 'image/jpeg') {
        return true;
    }
    if (path == 'image/png') {
        return true;
    }
    return false;
}

function VerifyTypeXml(path) {
    if (path == 'application/xml') {
        return true;
    }
    if (path == 'text/xml') {
        return true;
    }
    return false;
}

function VerifyTypePdf(path) {
    if (path == 'application/pdf') {
        return true;
    }
    return false;
}

function VerifySizeImagen(size) {
    if (parseFloat(size) <= parseFloat(maxAllowedSizeImage)) {
        return true;
    }
    return false;
}

function VerifySizeFile(size) {
    if (parseFloat(size) <= parseFloat(maxAllowedSizeFile)) {
        return true;
    }
    return false;
}

function DateFormat_MMDDYYYY(Fecha) {
    var NuevaFecha = Fecha.split('-').reverse().join('/');
    return NuevaFecha;
}

function DateFormat_YYYYMMDD(Fecha) {
    var NuevaFecha = Fecha.split('-').reverse().join('-');
    return NuevaFecha;
}

function DateFormat_SetMMDDYYYY(Fecha) {
    if (Fecha == "" || Fecha == undefined || Fecha == null) {
        return "";
    } else {
        var NuevaFecha = Fecha.split('-');
        return [NuevaFecha[1], NuevaFecha[0], NuevaFecha[2]].join("-");
    }
}

function MoneyFormat() {
    $('.money').mask('-000,000,000,000,000.00', { reverse: true });
}

function PhoneFormat() {
    $('.phone').mask('(000) 000-00-00');
}

function NumberFormat() {
    $('.number').mask('000000000000000');
}

function PercentFormat() {
    $('.percent').mask('##0.00%', { reverse: true });
}

function GetDateTime() {
    var currentdate = new Date();
    var DateTime = ((currentdate.getDate()) >= 10 ? "" : "0") + (currentdate.getDate()) + ""
        + ((currentdate.getMonth() + 1) >= 10 ? "" : "0") + (currentdate.getMonth() + 1) + ""
        + currentdate.getFullYear() + "T"
        + currentdate.getHours() + ""
        + currentdate.getMinutes() + ""
        + currentdate.getSeconds();
    return DateTime;
}

function GetDate() {
    var currentdate = new Date();
    var DateTime = ((currentdate.getDate()) >= 10 ? "" : "0") + (currentdate.getDate()) + "-"
        + ((currentdate.getMonth() + 1) >= 10 ? "" : "0") + (currentdate.getMonth() + 1) + "-"
        + currentdate.getFullYear();
    return DateTime;
}

function GetNombreArchivo(Archivo) {

    if (Archivo == undefined || Archivo == null || Archivo == "") {
        return "";
    } else {
        Arreglo = Archivo.split(".");
        Contador = Arreglo.length;

        return Arreglo[0] + "_" + GetDateTime() + "." + Arreglo[Contador - 1];
    }
}

function ClearMoneda(numero) {
    if (numero == 0 || numero == "0" || numero == "" || numero == undefined) {
        return numero;
    } else {
        if (numero.includes('$')) {
            while (numero.includes('$')) {
                numero = numero.replace("$", "");
            }
        }

        if (numero.includes(',')) {
            while (numero.includes(',')) {
                numero = numero.replace(",", "");
            }
        }
    }

    return numero.trim().replace(/\s+/g, '');
}

function SetDate(Campo, Fecha) {
    Dia = Fecha.substring(8, 10);
    Mes = Fecha.substring(5, 7);
    Año = Fecha.substring(0, 4);
    Fecha1 = Dia + "-" + Mes + "-" + Año;
    $("#" + Campo).datepicker('setDate', Fecha1);
}

function SetDate2(Campo, Fecha) {
    $("#" + Campo).datepicker('setDate', Fecha);
}

function FechaCompleta() {
    var m = new Date();
    var dateString =
        ("0" + m.getUTCDate()).slice(-2) + "_" +
        ("0" + (m.getUTCMonth() + 1)).slice(-2) + "_" +
        m.getUTCFullYear() + "_" +
        ("0" + m.getUTCDate()).slice(-2) + "T" +
        ("0" + m.getUTCHours()).slice(-2) + "_" +
        ("0" + m.getUTCMinutes()).slice(-2) + "_" +
        ("0" + m.getUTCSeconds()).slice(-2);

    return dateString;
}

function Func_Go(Vista = "Index", Controlador = "Home") {
    window.location.href = "/" + Controlador + "/" + Vista +"";
}

function Func_LimpiarEspacios(texto) {
    if (texto.includes(' ')) {
        while (texto.includes(' ')) {
            texto = texto.replace(" ", "");
        }
    }

    return texto.trim();
}

function DiferenciaMeses(d1, d2) {
    var months;
    months = (d2.getFullYear() - d1.getFullYear()) * 12;
    months -= d1.getMonth();
    months += d2.getMonth();
    return months <= 0 ? 0 : months;
}


