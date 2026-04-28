let idsUsuariosAgregados = [];
// Globals for search pagination/state used by buscar bar
var page = 1, pageSize = 10, loading = false, totalCount = 0;

// Helper: use global AjaxCall if defined, otherwise fallback to $.ajax
function safeAjax(url, data, method) {
    if (typeof AjaxCall === 'function') {
        return AjaxCall(url, data, method);
    }
    // Normalize parameters for $.ajax
    var ajaxOptions = {
        url: url,
        type: (method || 'GET').toUpperCase(),
        data: data
    };
    // If data looks like JSON string, set contentType
    if (typeof data === 'string' && data.trim().startsWith('{')) {
        ajaxOptions.contentType = 'application/json; charset=utf-8';
        ajaxOptions.dataType = 'json';
    }
    return $.ajax(ajaxOptions);
}

$(document).ready(function () {
    console.log('RedactarDocumento Index.js ready');
    try { CargarSelect2('ddlUsuarios'); } catch (e) { /* ignore if helper missing */ }
    try {
        $("#ddlPermisos").select2({
            placeholder: "Seleccione los permisos",
            allowClear: false
        });
    } catch (e) { }
    ObtenerDocumentos();

    // Ensure single binding: remove previous handlers then bind
    $(document).off('click', '#btnBuscar_bar');
    $(document).on('click', '#btnBuscar_bar', function (e) {
        console.log('btnBuscar_bar clicked');
        e.preventDefault();
        page = 1;
        doSearch(true, false);
    });

    // Also allow Enter inside search input (delegated)
    $(document).off('keypress', '#q_buscar');
    $(document).on('keypress', '#q_buscar', function (e) {
        if (e.which === 13) {
            e.preventDefault();
            console.log('Enter pressed in q_buscar');
            $('#btnBuscar_bar').trigger('click');
        }
    });
});

function ObtenerDocumentos() {
    let url = ObtenerUrl("urlObtenerDocumentos");

    safeAjax(url, '', 'POST').done(function (response) {
        let dataSource = response || [];

        dataSource = dataSource.map(function (x) {
            try {
                if (x && x.FechaCreacion && typeof x.FechaCreacion === 'string' && x.FechaCreacion.indexOf('/Date(') >= 0) {
                    x.FechaCreacion = new Date(parseInt(x.FechaCreacion.replace("/Date(", "").replace(")/", ""), 10));
                }
                if (x && x.FechaModificacion && typeof x.FechaModificacion === 'string' && x.FechaModificacion.indexOf('/Date(') >= 0) {
                    x.FechaModificacion = new Date(parseInt(x.FechaModificacion.replace("/Date(", "").replace(")/", ""), 10));
                }
            } catch (ex) { }

            // normalize ownership fields
            x.UsuarioAutorID = x.UsuarioAutorID ? Number(x.UsuarioAutorID) : 0;
            if (typeof x.EsPropietario !== 'undefined') x.EsPropietario = Boolean(x.EsPropietario);
            return x;
        });

        // current logged user id exposed from view
        var currentUserIdNum = Number(window.usuarioActualId || 0) || 0;

        let mostrarFechaModificacion = dataSource.some(x => x && x.FechaModificacion !== null && x.FechaModificacion !== undefined);
        let mostrarColumnaAnular = dataSource.some(x => x && x.Estado !== "Despachado" && x.Estado !== "Anulado");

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
            //-------------------------------------------------------------
            {
                dataField: "DocumentoID",
                width: 50,
                alignment: "center",
                caption: "★",
                allowFiltering: false,
                allowSorting: false,
                cellTemplate: function (container, options) {
                    console.log("Fila actual:", options.data);

                    var docId = options.data.DocumentoID;

                    if (!docId) {
                        $('<span>')
                            .text('—')
                            .css({ color: 'gray' })
                            .appendTo(container);
                        return;
                    }

                    var span = $('<span>')
                        .attr('id', 'fav-' + docId)
                        .css({
                            cursor: 'pointer',
                            fontSize: '20px',
                            color: '',
                            userSelect: 'none'
                        })
                        .text('☆')
                        .on('click', function () {
                            toggleFavorito(docId, span);
                        });

                    $.ajax({
                        url: ObtenerUrl('urlEsFavorito'),
                        type: 'GET',
                        data: { documentoId: docId },
                        success: function (res) {
                            if (res.ok && res.esFavorito) {
                                span.text('★').css('color', '#f0ad4e');
                            } else {
                                span.text('☆').css('color', '');
                            }
                        },
                        error: function (xhr, status, error) {
                            console.log("Error consultando favorito:", error);
                            console.log(xhr.responseText);
                        }
                    });

                    span.appendTo(container);
                }
            },
            //-------------------------------------------------------------------
            {
                dataField: "TituloDoc",
                caption: "Título",
                alignment: "center"
            },
            {
                dataField: "CuerpoDoc",
                caption: "Descripción",
                alignment: "center"
            },
            {
                width: 100,
                dataField: "FormatoDoc",
                caption: "Formato",
                alignment: "center"
            },
            {
                width: 140,
                dataField: "FechaCreacion",
                caption: "Fecha de creación",
                alignment: "center",
                customizeText: function (cellInfo) {
                    return cellInfo.value
                        ? (cellInfo.value.toLocaleDateString ? cellInfo.value.toLocaleDateString() : new Date(cellInfo.value).toLocaleDateString())
                        : "-";
                }
            }
        ];

        // Always add action columns (buttons render per-row only if owner)
        columnas.push({
            width: 180,
            alignment: 'center',
            cellTemplate: function (container, options) {
                var isOwner = (typeof options.data.EsPropietario !== 'undefined') ? options.data.EsPropietario : (Number(options.data.UsuarioAutorID) === currentUserIdNum);
                var puedeAsignar = Boolean(options.data.PuedeAsignar);
                if (isOwner || puedeAsignar) {
                    $('<a />').addClass('btn btn-info button-group-item')
                        .text("Asignar documento")
                        .width(140)
                        .on('dxclick', function () {
                            AsignarDocumento(options.data.DocumentoID);
                        })
                        .appendTo(container);
                } else {
                    $('<span />').addClass('text-muted').text(' ').appendTo(container);
                }
            }
        });

        columnas.push({
            width: 120,
            alignment: 'center',
            cellTemplate: function (container, options) {
                $('<a />')
                    .addClass('btn btn-primary')
                    .attr('href', 'javascript:void(0)')
                    .attr('data-preview', '1')
                    .attr('data-id', options.data.DocumentoID)
                    .text('Previsualizar')
                    .on('click', function () {
                        console.log('CLICK PREVIEW', options.data.DocumentoID);

                        var formato = options.data && options.data.FormatoDoc ? options.data.FormatoDoc : '';
                        if (window.showPreview) {
                            showPreview(options.data.DocumentoID, options.data.TituloDoc, formato);
                        } else {
                            var fallbackUrl = '/DocumentoPreview/PreviewFile/' + options.data.DocumentoID;
                            if (options.data.TituloDoc) {
                                var safeName = options.data.TituloDoc.replace(/[\\/\?%\*:|"<>]/g, '_').trim();
                                if (formato) {
                                    var ext = formato.toString().trim().toLowerCase();
                                    if (ext && ext[0] !== '.') ext = '.' + ext;
                                    if (ext && safeName.toLowerCase().indexOf(ext) !== safeName.toLowerCase().length - ext.length) {
                                        safeName += ext;
                                    }
                                }
                                safeName = safeName.replace(/\s+/g, '-');
                                fallbackUrl += '/' + encodeURIComponent(safeName);
                            }
                            window.open(fallbackUrl, '_blank');
                        }
                    })
                    .appendTo(container);
            }
        });

        columnas.push({
            width: 100,
            alignment: 'center',
            cellTemplate: function (container, options) {
                var isOwner = (typeof options.data.EsPropietario !== 'undefined') ? options.data.EsPropietario : (Number(options.data.UsuarioAutorID) === currentUserIdNum);
                var puedeEliminar = Boolean(options.data.PuedeEliminar);
                if (isOwner || puedeEliminar) {
                    var estado = options.data.Estado || '';
                    if (estado !== 'Despachado' && estado !== 'Aprobado') {
                        $('<a />').addClass('btn btn-danger button-group-item')
                            .text("Eliminar")
                            .width(80)
                            .on('dxclick', function () {
                                Eliminar(options.data.DocumentoID);
                            })
                            .appendTo(container);
                    } else {
                        $('<span />').addClass('text-muted').text(' ').appendTo(container);
                    }
                } else {
                    $('<span />').addClass('text-muted').text(' ').appendTo(container);
                }
            }
        });



        if (mostrarFechaModificacion) {
            columnas.push({
                dataField: "FechaModificacion",
                caption: "Fecha de modificación",
                alignment: "center",
                customizeText: function (cellInfo) {
                    return cellInfo.value
                        ? (cellInfo.value.toLocaleDateString ? cellInfo.value.toLocaleDateString() : new Date(cellInfo.value).toLocaleDateString())
                        : "-";
                }
            });
        }

        if (mostrarColumnaAnular) {
            columnas.push({
                width: 100,
                alignment: 'center',
                cellTemplate: function (container, options) {
                    var isOwner = (typeof options.data.EsPropietario !== 'undefined') ? options.data.EsPropietario : (Number(options.data.UsuarioAutorID) === currentUserIdNum);
                    var puedeAnular = Boolean(options.data.PuedeAnular);
                    if ((isOwner || puedeAnular) && options.data.Estado !== "Despachado" && options.data.Estado !== "Anulado" && options.data.Estado !== "Aprobado") {
                        $('<a />').addClass('btn btn-danger button-group-item')
                            .text("Anular")
                            .width(80)
                            .on('dxclick', function () {
                                Anular(options.data.DocumentoID);
                            })
                            .appendTo(container);
                    } else {
                        $('<span />').addClass('text-muted').text(' ').appendTo(container);
                    }
                }
            });
        }

        // Initialize DevExtreme grid if available, otherwise fallback to simple table
        if ($.fn.dxDataGrid) {
            try {
                $("#divDocumentos").dxDataGrid({
                    dataSource: dataSource,
                    // hide all built-in search/filter UI and icons
                    filterRow: { visible: false },
                    headerFilter: { visible: false },
                    filterPanel: { visible: false },
                    searchPanel: { visible: false },
                    showBorders: true,
                    wordWrapEnabled: true,
                    allowColumnReordering: false,
                    allowColumnResizing: false,
                    columns: columnas,
                    showColumnLines: true,
                    showRowLines: true,
                    paging: { pageSize: 10 }
                });
            } catch (e) {
                console.error('Error inicializando dxDataGrid', e);
                renderizarDocumentosFallback(dataSource);
            }
        } else {
            renderizarDocumentosFallback(dataSource);
        }
    }).fail(function (err) {
        console.error('Error obteniendo documentos', err);
        $('#divDocumentos').empty().append('<div class="alert alert-warning">No se pudieron cargar los documentos.</div>');
    });
}

function renderizarDocumentosFallback(documentos) {
    var html = '<table class="table table-striped"><thead><tr><th></th><th>Título</th><th>Descripción</th><th>Tipo</th><th>Estado</th><th>Fecha creación</th><th>Acciones</th></tr></thead><tbody>';
    documentos.forEach(function (d) {
        var isOwner = (typeof d.EsPropietario !== 'undefined') ? d.EsPropietario : (Number(d.UsuarioAutorID) === Number(window.usuarioActualId || 0));
        var acciones = '';
        if (isOwner) {
            acciones = '<a href="#" onclick="AsignarDocumento(' + d.DocumentoID + ')">Asignar</a> | <a href="#" onclick="Eliminar(' + d.DocumentoID + ')">Eliminar</a>';
            var titulo = d.TituloDoc || '';
            var formato = d.FormatoDoc || '';
            acciones += ' | <a href="javascript:void(0)" onclick="showPreview(' + d.DocumentoID + ', \'' + titulo.replace(/'/g, "\\'") + '\', \'' + formato.replace(/'/g, "\\'") + '\')">Previsualizar</a>';
            if (d.Estado !== 'Despachado' && d.Estado !== 'Anulado') acciones += ' | <a href="#" onclick="Anular(' + d.DocumentoID + ')">Anular</a>';
        }

        html += '<tr>' +
            '<td><input type="checkbox" class="chk-despachar" value="' + (d.DocumentoID || '') + '" /></td>' +
            '<td>' + (d.TituloDoc || '') + '</td>' +
            '<td>' + (d.CuerpoDoc || '') + '</td>' +
            '<td>' + (d.Tipo || '') + '</td>' +
            '<td>' + (d.Estado || '') + '</td>' +
            '<td>' + (d.FechaCreacion ? (new Date(d.FechaCreacion)).toLocaleDateString() : '') + '</td>' +
            '<td>' + acciones + '</td>' +
            '</tr>';
    });
    html += '</tbody></table>';
    $('#divDocumentos').empty().append(html);
}

// Remainder of file: keep other event handlers and functions unchanged

$(document).on('click', '#btn-despachar-documentos', function () {
    let seleccionados = [];
    $('.chk-despachar:checked').each(function () {
        seleccionados.push($(this).val());
    });

    if (seleccionados.length === 0) {
        alert('Debe seleccionar al menos un documento para despachar.');
        return;
    }

    window.location.href = '/Despacho/Despachar?documentoId=' + seleccionados.join(';');
});

//------------------------Descargar----------------------------------------------------
$(document).on('click', '#btn-descargar-documento', function (e) {
    e.preventDefault();

    var seleccionados = $('.chk-despachar:checked');

    if (seleccionados.length === 0) {
        alert('Debe seleccionar un documento para descargar.');
        return false;
    }

    if (seleccionados.length > 1) {
        alert('Seleccione solo un documento para descargar.');
        return false;
    }

    var documentoId = seleccionados.first().val();
    if (!documentoId || documentoId === "on") { alert('No se encontró el ID del documento seleccionado.'); return; }

    if (documentoId === undefined || documentoId === null || documentoId === "" || documentoId === "on") {
        alert('No se encontró el ID del documento seleccionado.');
        return false;
    }

    window.location.href = ObtenerUrl("urlDescargarDocumento") + '?id=' + documentoId;
    return false;
});

function filtrarDocumentos() {
    var datos = {
        texto: $('#filtroTexto').val(),
        tipoId: $('#filtroTipo').val(),
        fechaDesde: $('#filtroFechaDesde').val(),
        fechaHasta: $('#filtroFechaHasta').val(),
        estadoId: $('#filtroEstado').val()
    };

    $.ajax({ url: '/Documento/ConsultarDocumentos', type: 'POST', data: datos, success: function (response) { renderizarDocumentos(response); }, error: function () { alert('Error al consultar documentos.'); } });
}

function renderizarDocumentos(documentos) {
    if ($("#divDocumentos").dxDataGrid && $("#divDocumentos").dxDataGrid("instance")) {
        $("#divDocumentos").dxDataGrid("instance").option("dataSource", documentos);
    } else {
        renderizarDocumentosFallback(documentos);
    }
}

function Anular(documentoId) {
    const result = alertas_mensajes_sweet('¿Está seguro que desea anular el documento seleccionado?', 'confirm', 'warning');
    result.then((result) => { if (result.isConfirmed) { var url = ObtenerUrl('urlAnular'); window.location.href = url.replace('__id__', documentoId); } });
}

//function Eliminar(documentoId) {
//    Swal.fire({ title: 'Eliminar documento', text: 'Ingrese el motivo de eliminación', input: 'text', inputPlaceholder: 'Motivo de eliminación', showCancelButton: true, confirmButtonText: 'Eliminar', cancelButtonText: 'Cancelar', icon: 'warning' }).then((result) => {
//        if (result.isConfirmed) {
//            let motivo = result.value;
//            if (!motivo) { Swal.fire("Debe ingresar un motivo", "", "warning"); return; }
//            var url = ObtenerUrl('urlEliminar');
//            window.location.href = url.replace('__id__', documentoId).replace('__motivo__', encodeURIComponent(motivo));
//        }
//    });
//}

//-------------------------------------Papelera
function Eliminar(documentoId) {
    Swal.fire({
        title: 'Eliminar documento',
        text: 'Ingrese el motivo de eliminación',
        input: 'text',
        inputPlaceholder: 'Motivo de eliminación',
        showCancelButton: true,
        confirmButtonText: 'Eliminar',
        cancelButtonText: 'Cancelar',
        icon: 'warning',
        preConfirm: (motivo) => {
            if (!motivo) {
                Swal.showValidationMessage('Debe ingresar un motivo de eliminación');
                return false;
            }
            return motivo;
        }
    }).then((result) => {
        if (result.isConfirmed) {
            let motivo = result.value;
            var url = ObtenerUrl('urlEliminar');
            var urlCompleta = url.replace('&amp;', '&').replace('__id__', documentoId).replace('__motivo__', encodeURIComponent(motivo));
            // Usar AJAX en lugar de redirección directa
            AjaxCall(urlCompleta, '', 'POST').done(function (response) {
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
    });
}

// Función auxiliar para actualizar el SideBar
function actualizarSidebarPapelera() {
    $.ajax({
        url: '/Papelera/VerificarDocumentosEnPapelera',
        type: 'GET',
        dataType: 'json',
        success: function(response) {
            // Intentar actualizar el SideBar en el padre (si existe)
            if (window.parent && window.parent.$) {
                if (response.tieneDocumentos) {
                    window.parent.$('#papeleraMenuItem').show();
                    if (response.cantidad > 0) {
                        window.parent.$('#papeleraCount').text(response.cantidad).show();
                    }
                } else {
                    window.parent.$('#papeleraMenuItem').hide();
                }
            }
            // También actualizar localmente si existe
            if ($('#papeleraMenuItem').length) {
                if (response.tieneDocumentos) {
                    $('#papeleraMenuItem').show();
                    if (response.cantidad > 0) {
                        $('#papeleraCount').text(response.cantidad).show();
                    }
                } else {
                    $('#papeleraMenuItem').hide();
                }
            }
        },
        error: function() {
            console.log('No se pudo actualizar el SideBar');
        }
    });
}

//--------------------------------------Papelera

$(document).on('click', '#btnFiltrar', function () { filtrarDocumentos(); });

function AsignarDocumento(idDocumento) {
    idsUsuariosAgregados = [];
    $('#tablaUsuariosPermisos tbody').html('');

    $("#idDocumento").val(idDocumento)

    var url = ObtenerUrl('urlObtengaUsuariosPermisosDocumento');

    let datos = { documentoID: idDocumento }

    safeAjax(url, JSON.stringify(datos), 'POST').done(function (response) { setTimeout(() => { CargarUsuariosPermisos(response) }, 0) });

    safeAjax(ObtenerUrl('urlObtengaDdlUsuarios'), '', 'POST').done(function (response) { let ddlUsuarios = $("#ddlUsuarios"); ddlUsuarios.empty(); $.each(response, function (index, item) { ddlUsuarios.append($("<option></option>").attr("value", item.Value).text(item.Text)); }); });

    safeAjax(ObtenerUrl('urlObtengaDdlPermisosDocumentos'), '', 'POST').done(function (response) { let ddlPermisos = $("#ddlPermisos"); ddlPermisos.empty(); $.each(response, function (index, item) { ddlPermisos.append($("<option></option>").attr("value", item.Value).text(item.Text)); }); });

    $("#btnAbrirModal").click()
}
//----------------Colaborar-----------------------------------------

$(document).on('click', '#btn-colaborar-documento', function () {
    var seleccionados = $('#divDocumentos input[type="checkbox"]:checked');
    console.log('Cantidad:', seleccionados.length);
    console.log('Valor:', seleccionados.first().val());
    console.log('URL:', ObtenerUrl('urlColaborar') + '?id=' + seleccionados.first().val());

    if (seleccionados.length === 0) {
        alert('Debe seleccionar un documento para colaborar.');
        return;
    }
    if (seleccionados.length > 1) {
        alert('Seleccione solo un documento para colaborar.');
        return;
    }
    var documentoId = seleccionados.first().val();
    if (!documentoId || documentoId === "on") {
        alert('No se encontró el ID del documento seleccionado.');
        return;
    }
    window.location.href = ObtenerUrl('urlColaborar') + '?id=' + documentoId;
});

function CargarUsuariosPermisos(datos) {
    datos.forEach(function (item) {
        let fila = '<tr>' + '<td style="display: none;">' + item.IdUsuario + '</td>' +
            '<td style="display: none;">' + item.IdsPermiso + '</td>' +
            '<td><input type="text" class="form-control" disabled value="' + item.Usuario + '"/></td>' +
            '<td><input type="text" class="form-control" disabled value="' + item.Permisos + '"/></td>' +
            '<td><button class="btnEliminar btn btn-danger" onclick="eliminarUsuario(' + item.IdUsuario + ')">-</button></td>' + '</tr>';
        $('#tablaUsuariosPermisos tbody').append(fila); idsUsuariosAgregados.push(item.IdUsuario);
    });
}

function agregarUsuario() {
    const idUsuario = Number($("#ddlUsuarios").val());
    const usuario = $("#ddlUsuarios option:selected").text();
    const idsPermiso = $("#ddlPermisos option:selected").map(function () { return $(this).val(); }).get();
    const permisos = $("#ddlPermisos option:selected").map(function () { return $(this).text(); }).get();

    if (idUsuario != 0) {
        let existe = idsUsuariosAgregados.includes(idUsuario);
        if (existe) alertas_mensajes_sweet("El usuario al que desea asignar el documento ya se encuentra en la lista, por favor seleccione otro.", "alert", "warning");
        else {
            if (idsPermiso.length > 0) {
                let fila = '<tr>' + '<td style="display: none;">' + idUsuario + '</td>' + '<td style="display: none;">' + idsPermiso + '</td>' + '<td><input type="text" class="form-control" disabled value="' + usuario + '"/></td>' + '<td><input type="text" class="form-control" disabled value="' + permisos + '"/></td>' + '<td><button class="btnEliminar btn btn-danger" onclick="eliminarUsuario(' + idUsuario + ')">-</button></td>' + '</tr>';
                $('#tablaUsuariosPermisos tbody').append(fila);
                idsUsuariosAgregados.push(idUsuario);
            }
            else alertas_mensajes_sweet("Debe seleccionar al menos un permiso.", "alert", "warning");
        }
    }
    else alertas_mensajes_sweet("Seleccione un usuario válido.", "alert", "warning");

    $('#ddlUsuarios option[value="0"]').prop('selected', true);
    $("#ddlUsuarios").trigger('change');
    $('#ddlPermisos option').prop('selected', false);
    $('#ddlPermisos').trigger('change');
}

function eliminarUsuario(idUsuario) {
    $('#tablaUsuariosPermisos tbody tr').each(function () {
        let fila = $(this);
        if (fila.find('button').attr('onclick').includes(idUsuario)) {
            fila.remove();
            const index = idsUsuariosAgregados.indexOf(idUsuario);
            idsUsuariosAgregados.splice(index, 1);
        }
    });
}

function GuardarAsignacionDocumento() {
    let tabla = document.getElementById("tablaUsuariosPermisos");
    let asignarDocumento = {};
    asignarDocumento.idDocumento = $("#idDocumento").val();

    let usuariosPermisos = [];

    for (let i = 1; i < tabla.rows.length; i++) {
        let fila = tabla.rows[i];
        let idUsuario = fila.cells[0].innerText;
        let idsPermiso = fila.cells[1].innerText;
        let usuarioPermisos = { idUsuario: idUsuario, idsPermiso: idsPermiso.split(',') }
        usuariosPermisos.push(usuarioPermisos);
    }

    asignarDocumento.usuariosPermisos = usuariosPermisos;

    let url = ObtenerUrl("urlAsigneUsuariosDocumentos");

    safeAjax(url, JSON.stringify(asignarDocumento), 'POST').done(function (response) { idsUsuariosAgregados = []; window.location.href = ObtenerUrl("urlIndex"); });
}

function buildPayload() {
    var q = $('#q_buscar').val();
    var mode = $('#searchMode').val();
    // Require a filter selection
    return { filter: mode || '', value: q || '', page: page, pageSize: pageSize, sort: 'date' };
}

function doSearch(reset, append) {
    if (loading) return;
    var payload = buildPayload();
    var mode = payload.filter || '';

    // allow 'asignados' and 'propios' to run without a text term
    if (!payload.filter) {
        if (typeof Swal !== 'undefined') {
            Swal.fire({ icon: 'warning', title: 'Atención', text: 'Por favor elija un filtro antes de buscar.' });
        } else {
            alert('Por favor elija un filtro antes de buscar.');
        }
        return;
    }

    // if mode is not a view-only filter, require a search term
    if (mode !== 'asignados' && mode !== 'propios') {
        if (!payload.value || !payload.value.toString().trim()) {
            if (typeof Swal !== 'undefined') {
                Swal.fire({ icon: 'warning', title: 'Atención', text: 'Por favor ingrese un término de búsqueda.' });
            } else {
                alert('Por favor ingrese un término de búsqueda.');
            }
            return;
        }
    }

    if (reset) page = 1;
    loading = true;
    console.log('doSearch payload', payload);
    $.ajax({
        url: '/BuscarDoc/ConsultarDocumentos',
        method: 'POST',
        data: payload,
        success: function (res) {
            var items = (res && res.Results) ? res.Results : (res || []);
            var mapped = (items || []).map(function (it) {
                return {
                    DocumentoID: it.DocumentoID,
                    TituloDoc: it.Titulo || it.TituloDoc,
                    CuerpoDoc: it.Descripcion || it.CuerpoDoc || it.DescripcionCorta,
                    FormatoDoc: it.Formato || it.FormatoDoc,
                    FechaCreacion: it.FechaCreacion ? new Date(it.FechaCreacion) : null,
                    FechaModificacion: it.FechaModificacion ? new Date(it.FechaModificacion) : null,
                    Estado: it.Estado,
                    UsuarioAutorID: it.UsuarioAutorID || 0,
                    EsPropietario: (typeof it.EsPropietario !== 'undefined') ? it.EsPropietario : (Number(it.UsuarioAutorID) === Number(window.usuarioActualId || 0)),
                    PuedeEliminar: Boolean(it.PuedeEliminar),
                    PuedeAnular: Boolean(it.PuedeAnular)
                };
            });

            renderizarDocumentos(mapped);
            if (res && res.TotalCount !== undefined) {
                $('#buscar-resultados-info').text('Resultados: ' + res.TotalCount);
            }
        },
        error: function (xhr) {
            console.error('Error en búsqueda', xhr);
            if (!append) $('#buscar-resultados').empty().append('<div>Error al buscar documentos.</div>');
        },
        complete: function () { loading = false; }
    });
}

//-------------------Favorito--------------------------
function toggleFavorito(documentoId, span) {
    $.ajax({
        url: ObtenerUrl('urlToggleFavorito'),
        type: 'POST',
        data: { documentoId: documentoId },
        success: function (res) {
            if (res.ok) {
                if (res.marcado) {
                    span.text('★').css('color', '#f0ad4e');
                } else {
                    span.text('☆').css('color', '');
                }

                mostrarToastFav(res.mensaje, res.marcado ? 'success' : 'warning');
            } else {
                mostrarToastFav(res.mensaje || 'No se pudo actualizar favorito.', 'danger');
            }
        },
        error: function (xhr, status, error) {
            console.log("Error al cambiar favorito:", error);
            console.log(xhr.responseText);
            mostrarToastFav('Ocurrió un error al actualizar favorito.', 'danger');
        }
    });
}

function mostrarToastFav(mensaje, tipo) {
    var toast = $('<div>')
        .addClass('alert alert-' + tipo)
        .css({
            position: 'fixed',
            bottom: '20px',
            right: '20px',
            zIndex: 9999,
            minWidth: '250px',
            boxShadow: '0 2px 8px rgba(0,0,0,0.2)'
        })
        .text(mensaje);

    $('body').append(toast);

    setTimeout(function () {
        toast.fadeOut(300, function () {
            $(this).remove();
        });
    }, 2500);
}
//----------------------------------------------------------------


// Expose a safe global function as fallback for onclick attribute
window.BuscarDocs = function () {
    try {
        page = 1;
        if (typeof doSearch === 'function') doSearch(true, false);
        else console.warn('doSearch is not available');
    } catch (ex) { console.error('BuscarDocs error', ex); }
};

// Global handler used by _BuscarDocBar to render search results into main grid
window.HandleSearchResults = function (res) {
    try {
        console.log('HandleSearchResults called', res);
        var items = (res && res.Results) ? res.Results : (res || []);
        var mapped = (items || []).map(function (it) {
            // try multiple possible field names for author id
            var authorId = it.UsuarioAutorID || it.UsuarioID || it.AutorID || it.usuarioAutorID || it.usuarioID || 0;
            authorId = authorId ? Number(authorId) : 0;
            var esProp = (typeof it.EsPropietario !== 'undefined') ? Boolean(it.EsPropietario) : (authorId !== 0 ? (authorId === Number(window.usuarioActualId || 0)) : undefined);

            return {
                DocumentoID: it.DocumentoID,
                TituloDoc: it.Titulo || it.TituloDoc,
                CuerpoDoc: it.Descripcion || it.CuerpoDoc || it.DescripcionCorta,
                FormatoDoc: it.Formato || it.FormatoDoc,
                FechaCreacion: it.FechaCreacion ? new Date(it.FechaCreacion) : null,
                FechaModificacion: it.FechaModificacion ? new Date(it.FechaModificacion) : null,
                Estado: it.Estado,
                UsuarioAutorID: authorId,
                EsPropietario: esProp,
            };
        });

        console.log('Mapped search items sample', mapped.slice(0,5));

        // ensure main documents container visible and inline results cleared
        var buscarContainer = document.getElementById('buscar-resultados');
        if (buscarContainer) buscarContainer.innerHTML = '';
        var info = document.getElementById('buscar-resultados-info');
        if (info && res && res.TotalCount !== undefined) info.textContent = 'Resultados: ' + res.TotalCount;

        // render in main grid
        renderizarDocumentos(mapped);
        // ensure divDocumentos visible
        var divDocs = document.getElementById('divDocumentos');
        if (divDocs) divDocs.style.display = '';
    } catch (ex) { console.error('HandleSearchResults render error', ex); }
};

window.showPreview = function (id, filename, format) {
    console.log('showPreview ejecutado con id:', id);

    if (!id) {
        console.warn('ID inválido para preview');
        return;
    }

    var url = '/DocumentoPreview/PreviewFile/' + id;
    if (filename) {
        var safeName = filename.toString().replace(/[\\/\?%\*:|"<>]/g, '_').trim();
        if (format) {
            var ext = format.toString().trim().toLowerCase();
            if (ext && ext[0] !== '.') ext = '.' + ext;
            if (ext && safeName.toLowerCase().indexOf(ext) !== safeName.toLowerCase().length - ext.length) {
                safeName += ext;
            }
        }
        safeName = safeName.replace(/\s+/g, '-');
        url += '/' + encodeURIComponent(safeName);
    }

    // abre en nueva pestaña
    window.open(url, '_blank');
};
