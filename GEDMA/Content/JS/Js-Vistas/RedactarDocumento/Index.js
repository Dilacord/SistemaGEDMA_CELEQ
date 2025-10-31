$(document).ready(function () {
    ObtenerDocumentos();
});

function ObtenerDocumentos() {
    let url = ObtenerUrl("urlObtenerDocumentos");

    AjaxCall(url, '', 'POST').done(function (response) {
        let dataSource;

        dataSource = response;

        dataSource = response.map(function (x) {
            x.FechaCreacion = new Date(parseInt(x.FechaCreacion.replace("/Date(", "").replace(")/", ""), 10));
            x.FechaModificacion = x.FechaModificacion === null ? null : new Date(parseInt(x.FechaModificacion.replace("/Date(", "").replace(")/", ""), 10));
            return x;
        });

        let mostrarFechaModificacion = dataSource.some(x => x.FechaModificacion !== null);

        let columnas = [
            {
                width: 50,
                alignment: "center",
                cellTemplate: function (container, options) {
                    $('<input />', {
                        type: 'checkbox',
                        class: 'chk-despachar',
                        value: options.data.DocumentoID
                    }).appendTo(container);
                }
            },
            {
                dataField: "TituloDoc",
                caption: "Título",
                alignment: "center",
            },
            {
                dataField: "CuerpoDoc",
                caption: "Descripción",
                alignment: "center"
            },
            {
                dataField: "FormatoDoc",
                caption: "Formato",
                alignment: "center"
            },
            {
                dataField: "FechaCreacion",
                caption: "Fecha de creación",
                alignment: "center",
                customizeText: function (cellInfo) {
                    // Siempre hay valor, pero igual formateamos
                    return cellInfo.value
                        ? cellInfo.value.toLocaleDateString()
                        : "-";
                }
            },
            //COLUMNA FECHA MODIFICACION
            //{
            //    width: 100,
            //    alignment: 'center',
            //    cellTemplate: function (container, options) {
            //        $('<a />').addClass('btn btn-primary')
            //            .text('Editar')
            //            .width(80)
            //            .on('dxclick', function () {
            //                let url = ObtenerUrl('urlAdministrar');
            //                window.location.href = url.replace('__id__', options.data.RolID);
            //            })
            //            .appendTo(container);
            //    }
            //},
            //{
            //    width: 100,
            //    alignment: 'center',
            //    cellTemplate: function (container, options) {
            //        $('<a />').addClass('btn btn-danger button-group-item')
            //            .text("Eliminar")
            //            .width(80)
            //            .on('dxclick', function () {
            //                Eliminar(options.data.RolID);
            //            })
            //            .appendTo(container);
            //    }
            //}
        ];

        if (mostrarFechaModificacion) {
            columnas.push({
                dataField: "FechaModificacion",
                caption: "Fecha de modificación",
                alignment: "center",
                customizeText: function (cellInfo) {
                    // Si es null, mostramos guion
                    return cellInfo.value
                        ? cellInfo.value
                        : "-";
                }
            });
        }

        $("#divDocumentos").dxDataGrid({
            dataSource: dataSource,
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            showBorders: true,
            wordWrapEnabled: true,
            columns: columnas,
            showColumnLines: true,
            showRowLines: true,
            paging: {
                pageSize: 10
            }
        });
    });
}


$(document).on('click', '#btn-despachar-documentos', function () {
    let seleccionados = [];
    $('.chk-despachar:checked').each(function () {
        seleccionados.push($(this).val());
    });

    if (seleccionados.length === 0) {
        alert('Debe seleccionar al menos un documento para despachar.');
        return;
    }

    // Redirige a la página de despacho con los IDs seleccionados
    window.location.href = '/Despacho/Despachar?documentoId=' + seleccionados.join(';');
});

function filtrarDocumentos() {
    var datos = {
        texto: $('#filtroTexto').val(),
        tipoId: $('#filtroTipo').val(),
        fechaDesde: $('#filtroFechaDesde').val(),
        fechaHasta: $('#filtroFechaHasta').val(),
        estadoId: $('#filtroEstado').val()
    };

    $.ajax({
        url: '/Documento/ConsultarDocumentos',
        type: 'POST',
        data: datos,
        success: function (response) {
            renderizarDocumentos(response); 
        },
        error: function () {
            alert('Error al consultar documentos.');
        }
    });
}

function renderizarDocumentos(documentos) {
    // Si el grid ya está inicializado, actualiza el dataSource
    if ($("#divDocumentos").dxDataGrid("instance")) {
        $("#divDocumentos").dxDataGrid("instance").option("dataSource", documentos);
    } else {
        // Si no está inicializado, crea el grid
        $("#divDocumentos").dxDataGrid({
            dataSource: documentos,
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            showBorders: true,
            wordWrapEnabled: true,
            columns: [
                {
                    width: 50,
                    alignment: "center",
                    cellTemplate: function (container, options) {
                        $('<input />', {
                            type: 'checkbox',
                            class: 'chk-despachar',
                            value: options.data.DocumentoID
                        }).appendTo(container);
                    }
                },
                {
                    dataField: "TituloDoc",
                    caption: "Título",
                    alignment: "center",
                },
                {
                    dataField: "CuerpoDoc",
                    caption: "Descripción",
                    alignment: "center"
                },
                {
                    dataField: "Tipo",
                    caption: "Tipo",
                    alignment: "center"
                },
                {
                    dataField: "Estado",
                    caption: "Estado",
                    alignment: "center"
                },
                {
                    dataField: "FechaCreacion",
                    caption: "Fecha de creación",
                    alignment: "center",
                    customizeText: function (cellInfo) {
                        return cellInfo.value
                            ? new Date(cellInfo.value).toLocaleDateString()
                            : "-";
                    }
                }
            ],
            showColumnLines: true,
            showRowLines: true,
            paging: {
                pageSize: 10
            }
        });
    }
}

// Evento para el botón de buscar
$(document).on('click', '#btnFiltrar', function () {
    filtrarDocumentos();
});