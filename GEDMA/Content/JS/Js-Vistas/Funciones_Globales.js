DevExpress.localization.locale('es');

let recurso = 0;
let contador = 0;

// Esta funcion realiza el formato de dos digitos de un numero decimal(sea cadena o numero)
// sin redondear el numero, acepta strings con ',' o '.', retorna el decimal con ','.
function convert2Decimals(value) {
    value = value.toString().replace(',', '.')
    var num = value, rounded = value.rounded
    var with2Decimals = num.toString().match(/^-?\d+(?:\.\d{0,2})?/)[0]
    with2Decimals = with2Decimals.toString().replace('.', ',')
    return with2Decimals
}

function JSON2CSV(objArray) {
    var array = typeof objArray != 'object' ? JSON.parse(objArray) : objArray;

    var str = '';
    var line = '';

    if ($("#labels").is(':checked')) {
        var head = array[0];
        if ($("#quote").is(':checked')) {
            for (var index in array[0]) {
                var value = index + "";
                line += '"' + value.replace(/"/g, '""') + '",';
            }
        } else {
            for (var index in array[0]) {
                line += index + ',';
            }
        }

        line = line.slice(0, -1);
        str += line + '\r\n';
    }

    for (var i = 0; i < array.length; i++) {
        var line = '';

        if ($("#quote").is(':checked')) {
            for (var index in array[i]) {
                var value = array[i][index] + "";
                line += '"' + value.replace(/"/g, '""') + '",';
            }
        } else {
            for (var index in array[i]) {
                line += "\"" + array[i][index] + "\"" + ',';
            }
        }

        line = line.slice(0, -1);
        str += line + '\r\n';
    }
    return str;

}

function Cargando(habilidar)
{
    switch (habilidar) {
        case true:
            $("#divCargando").show();
            $("#contenedor").hide();          
            break;
        case false:
            $("#divCargando").hide();
            $("#contenedor").show();            
            break;
    }
}

//Animacion de cargando para paginacion o cambiar en el combo box

function CargandoVisual(habilitar) {
    switch (habilitar) {
        case true:
            $("#divCargando").show();
            $("#contenedor").hide();
            setTimeout(function () {
                $("#divCargando").hide();
                $("#contenedor").show();
            }, 3000); // Mostrar durante 3000 milisegundos (3 segundos)
            break;
        case false:
            $("#divCargando").hide();
            $("#contenedor").show();
    }
}


function Cargando_Campo(deshabilidar, campo) {
    switch (deshabilidar) {
        case true:
            document.getElementById("btn" + campo).disabled = deshabilidar;
            $("#" + campo).show();            
            break;
        case false:
            document.getElementById("btn" + campo).disabled = deshabilidar;
            $("#" + campo).hide();
            break;
    }
}

// texto = Mensaje a mostrarse en el Pop Up.
// tipo = alert / confirm.
// icon = success / warning / error.
function alertas_mensajes_sweet(texto, tipo, icon) {
    switch (tipo) {  
        case 'alert':
            Swal.fire({
                    position: 'center',
                    icon: icon,
                    html: texto,
                });
            break;
        case 'confirm':
            return Swal.fire({                        
                        html: texto,
                        icon: icon,
                        showCancelButton: true,
                        confirmButtonColor: '#3085d6',
                        cancelButtonColor: '#d33',
                        confirmButtonText: 'Aceptar',
                        cancelButtonText: 'Cancelar'
            });
            break;
    }
}

function CargarFecha(objeto) {
    $('#' + objeto).datetimepicker({
        format: 'DD/MM/YYYY HH:mm',
        locale: 'es'
    });
}

function CargarFecha(objeto, fecha) {
    $('#' + objeto).datetimepicker({
        format: 'DD/MM/YYYY HH:mm',
        locale: 'es',
        date: fecha
    });
}

// Carga el select2 ya creado y llenado.
function CargarSelect2(objeto) {
    let $select = $('#' + objeto).select2({
        allowClear: false,      
        maximumInputLength: 20, // only allow terms up to 20 characters long
        closeOnSelect: true,   
        selectionCssClass: 'select2-custom-height form-control',
        language: "es"
    });
    return $select;
}

//  Carga el select2, estableciendo por parametro la data.
function CargarSelect2DataSource(objeto, datasource) {
    let $select = $('#' + objeto).select2({
        data: datasource,
        maximumInputLength: 20, // only allow terms up to 20 characters long
        closeOnSelect: true,
        theme: "bootstrap-5",
        language: "es"
    });
    return $select;
}

function validarTipo() {
    var fileName = document.getElementById("file").value;
    var idxDot = fileName.lastIndexOf(".") + 1;
    var extFile = fileName.substr(idxDot, fileName.length).toLowerCase();
    if (extFile == "jpg" || extFile == "jpeg" || extFile == "png") {
    } else {
        alertas_mensajes_sweet("Solo se aceptan imagenes.", "alert", "error");
        document.getElementById("file").value = "";
    }
}

function validarTipoExcel(fileName) {    
    var idxDot = fileName.lastIndexOf(".") + 1;
    var extFile = fileName.substr(idxDot, fileName.length).toLowerCase();
    if (extFile == "xlsx" || extFile == "xls" || extFile == "csv") {
    } else {
        alertas_mensajes_sweet("Solo se aceptan archivos excel.", "alert", "error");
        $('#UploadedFile').filestyle('clear');       
        document.getElementById("file").value = "";
    }
}

function CargarFechas_Reporte() {
    let fechaInicio = new Date();
    fechaInicio.setHours(6, 0, 0, 0);
    let fechaFin = new Date(fechaInicio);
    fechaFin.setDate(fechaFin.getDate() + 1);

    CargarFecha('datetimeInicio', fechaInicio);
    CargarFecha('datetimeFin', fechaFin);
}

function BloquearCaracteres(event, permiteComa, valor) {
    const tecla = event.key;

    const esNumero = /^[0-9]$/.test(tecla);
    const esComa = tecla === ",";
    const teclasControl = [
        "Backspace", "Delete", "ArrowLeft", "ArrowRight"
    ];

    if (permiteComa && esComa) {
        const cantidadComas = valor.split(",").length - 1;
        if (cantidadComas >= 1)
            event.preventDefault();
        return;
    }

    if (esNumero || teclasControl.includes(tecla))
        return;
    else
        event.preventDefault();
}

function CargandoSpiner(deshabilitar) {
    switch (deshabilitar) {
        case true:
            document.getElementById("btnCargando").disabled = deshabilitar;
            $("#cargando").show();
            break;
        case false:
            document.getElementById("btnCargando").disabled = deshabilitar;
            $("#cargando").hide();
            break;
    }
}

function CreeFecha(fechaTexto) {
    const [fecha, hora] = fechaTexto.split(" ");
    const [day, month, year] = fecha.split("/").map(Number);
    const [hours, minutes] = hora.split(":").map(Number);

    return new Date(year, month - 1, day, hours, minutes);
}

function ElimineEspaciosTotal(texto) {
    return texto.split('(')[0]
        .normalize("NFD") // Descompone caracteres con acentos
        .replace(/[\u0300-\u036f]/g, '') // Elimina los diacríticos (tildes)
        .replace(/\s+/g, ''); // Elimina todos los espacios
}

function ExportarReporte(tabla, nombreDoc) {
    let dataGrid = $("#" + tabla).dxDataGrid("instance");
    let cantidadColumnas = dataGrid.getVisibleRows();

    if (cantidadColumnas.length > 0) {
        let columnasVisibles = dataGrid.getVisibleColumns().map(col => col.dataField); // Obtiene el orden de las columnas

        dataGrid.getDataSource().store().load().done((res) => {
            let listado = res.map(x => ({
                ...x,
                Fecha: x.Fecha ? `${x.Fecha.getDate()}/${x.Fecha.getMonth() + 1}/${x.Fecha.getFullYear()}` : ""
            }));

            // Reordenar los datos según el orden de columnas visibles
            let listadoOrdenado = listado.map(item => {
                let obj = {};
                columnasVisibles.forEach(col => {
                    obj[col] = item[col]; // Asigna los valores en el orden correcto
                });
                return obj;
            });

            GenereExcel(listadoOrdenado, nombreDoc);
        });
    } else
        alertas_mensajes_sweet("No hay datos para exportar.", "alert", "warning");
}

function GenereExcel(data, nombreDoc) {
    let ws = XLSX.utils.json_to_sheet(data);
    let wb = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, "Reporte");

    let excelBuffer = XLSX.write(wb, { bookType: 'xlsx', type: 'array' });
    let blob = new Blob([excelBuffer], { type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" });

    let url = URL.createObjectURL(blob);
    let a = document.createElement("a");
    a.href = url;
    a.download = nombreDoc + ".xlsx";
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
}