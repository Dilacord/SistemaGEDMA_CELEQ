$(document).ready(function () {
    cargarDocumentosPapelera();

    $('#btnVaciarPapelera').click(function () {
        Swal.fire({
            title: '¿Vaciar papelera?',
            text: 'Esta acción eliminará definitivamente todos los documentos que cumplan el período de retención de 5 años. ¿Desea continuar?',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#d33',
            cancelButtonColor: '#3085d6',
            confirmButtonText: 'Sí, vaciar',
            cancelButtonText: 'Cancelar'
        }).then((result) => {
            if (result.isConfirmed) {
                vaciarPapelera();
            }
        });
    });
});

function confirmarRestaurar(id, titulo) {
    const result = alertas_mensajes_sweet(`¿Está seguro que desea restaurar el documento "${titulo}"?`, 'confirm', 'warning');

    result.then((result) => {
        if (result.isConfirmed) {
            restaurarDocumento(id);
        }
    });
}

function confirmarEliminarDef(id, titulo) {
    const result = alertas_mensajes_sweet(`¿Está seguro que desea eliminar permanentemente el documento "${titulo}"? Esta acción no se puede deshacer.`, 'confirm', 'warning');

    result.then((result) => {
        if (result.isConfirmed) {
            eliminarDefinitivamente(id);
        }
    });
}

function cargarDocumentosPapelera() {
    $.ajax({
        url: ObtenerUrl('urlObtenerDocumentosEliminados'),
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            if (response.error) {
                mostrarError(response.mensaje);
                return;
            }
            renderizarTablaDocumentos(response);
        },
        error: function (xhr, status, error) {
            mostrarError('Error al cargar los documentos: ' + error);
        }
    });
}

function renderizarTablaDocumentos(documentos) {
    documentos = documentos.map(function (x) {
        x.FechaEliminacion = new Date(parseInt(x.FechaEliminacion.replace("/Date(", "").replace(")/", ""), 10));
        return x;
    });

    let mostrarAccionEliminar = documentos.some(x => x && x.DiasRestantesRetencion === 0);

    let columnas = [
        {
            dataField: "TituloDoc",
            caption: "Título",
            alignment: "center",
        },
        {
            dataField: "FormatoDoc",
            caption: "Formato",
            alignment: "center"
        },
        {
            dataField: "FechaEliminacion",
            caption: "Fecha de eliminación",
            alignment: "center"
        },
        {
            dataField: "MotivoEliminacion",
            caption: "Motivo de eliminación",
            alignment: "center"
        },
        {
            width: 100,
            alignment: 'center',
            cellTemplate: function (container, options) {
                $('<a />').addClass('btn btn-primary')
                    .text('Restaurar')
                    .width(80)
                    .on('dxclick', function () {
                        confirmarRestaurar(options.data.DocumentoID, options.data.TituloDoc);
                    })
                    .appendTo(container);
            }
        }
    ]

    if (mostrarAccionEliminar) {
        columnas.push({
            width: 100,
            alignment: 'center',
            cellTemplate: function (container, options) {
                if (options.data.DiasRestantesRetencion == 0) {
                    $('<a />').addClass('btn btn-danger button-group-item')
                        .text("Eliminar")
                        .width(80)
                        .on('dxclick', function () {
                            confirmarEliminarDef(options.data.DocumentoID, options.data.TituloDoc);
                        })
                        .appendTo(container);
                }
            }
        });
    }

    $("#divDocumentosPapelera").dxDataGrid({
        dataSource: documentos,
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
}

function restaurarDocumento(id) {
    let url = ObtenerUrl('urlRestaurarDocumento');
    window.location.href = url.replace('__id__', id);
}

function eliminarDefinitivamente(id) {
    var url = ObtenerUrl('urlEliminarDefinitivamente');
    window.location.href = url.replace('__id__', id);
}

function vaciarPapelera() {
    AjaxCall(ObtenerUrl('urlVaciarPapelera'), '', 'POST').done(function (response) {
        if (typeof window.parent.actualizarPapelera === 'function') {
            window.parent.actualizarPapelera();
        } else if (typeof window.actualizarPapelera === 'function') {
            window.actualizarPapelera();
        } else {
            // Si no existe la función, recargar el sidebar via AJAX
            actualizarSidebarPapelera();
        }

        window.location.reload();
    });
}


function formatDate(dateString) {
    if (!dateString) return 'N/A';
    var date = new Date(dateString);
    return date.toLocaleDateString('es-ES', {
        year: 'numeric',
        month: '2-digit',
        day: '2-digit',
        hour: '2-digit',
        minute: '2-digit'
    });
}

function escapeHtml(text) {
    if (!text) return '';
    return text.replace(/[&<>]/g, function (m) {
        if (m === '&') return '&amp;';
        if (m === '<') return '&lt;';
        if (m === '>') return '&gt;';
        return m;
    });
}

function mostrarError(mensaje) {
    Swal.fire('Error', mensaje, 'error');
}