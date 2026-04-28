var page = 1, pageSize = 10, loading = false;



function safeAjax(url, data, method) {
    if (typeof AjaxCall === 'function') {
        return AjaxCall(url, data, method);
    }

    return $.ajax({
        url: url,
        type: (method || 'GET').toUpperCase(),
        data: data
    });
}


$(document).ready(function () {
    console.log('AprobarDocumento Index.js ready');

    ObtenerDocumentos();

    $(document).off('click', '#btnBuscar_bar');
    $(document).on('click', '#btnBuscar_bar', function (e) {
        e.preventDefault();
        page = 1;
        doSearch(true);
    });

    $(document).off('keypress', '#q_buscar');
    $(document).on('keypress', '#q_buscar', function (e) {
        if (e.which === 13) {
            e.preventDefault();
            $('#btnBuscar_bar').trigger('click');
        }
    });
});

function ObtenerDocumentos() {

    let url = ObtenerUrl("urlObtenerDocumentos");

    safeAjax(url, '', 'GET').done(function (response) {

        let dataSource = response || [];

        dataSource = dataSource.map(function (x) {


            if (x.FechaCreacion && typeof x.FechaCreacion === 'string' && x.FechaCreacion.includes('/Date(')) {
                x.FechaCreacion = new Date(parseInt(x.FechaCreacion.replace("/Date(", "").replace(")/", ""), 10));
            }

            x.UsuarioAutorID = x.UsuarioAutorID ? Number(x.UsuarioAutorID) : 0;

            return x;
        });

        renderizarDocumentos(dataSource);

    }).fail(function () {
        $('#divDocumentos').html('<div class="alert alert-danger">Error al cargar documentos</div>');
    });
}

function renderizarDocumentos(dataSource) {

    let currentUserId = Number(window.usuarioActualId || 0);

    let columnas = [

        { dataField: "TituloDoc", caption: "Título", alignment: "center" },
        { dataField: "CuerpoDoc", caption: "Descripción", alignment: "center" },
        { dataField: "FormatoDoc", caption: "Formato", alignment: "center" },
        { dataField: "Autor", caption: "Autor", alignment: "center" },

        {
            dataField: "FechaCreacion",
            caption: "Fecha",
            alignment: "center",
            customizeText: function (cellInfo) {
                return cellInfo.value
                    ? new Date(cellInfo.value).toLocaleDateString()
                    : "-";
            }
        },


        {
            caption: "Acciones",
            alignment: "center",
            cellTemplate: function (container, options) {

                let esAutor = (options.data.UsuarioAutorID === currentUserId);

                $('<button>')
                    .addClass('btn btn-success btn-sm')
                    .text('Aprobar')
                    .prop('disabled', esAutor)
                    .on('dxclick', function () {

                        if (esAutor) {
                            alert("No puede aprobar su propio documento");
                            return;
                        }

                        aprobarDocumento(options.data.DocumentoID);
                    })
                    .appendTo(container);
            }
        }
    ];


    if ($.fn.dxDataGrid) {
        try {
            $("#divDocumentos").dxDataGrid({
                dataSource: dataSource,
                showBorders: true,
                wordWrapEnabled: true,
                columns: columnas,
                paging: { pageSize: 10 }
            });
        } catch (e) {
            console.error("Error en dxDataGrid", e);
            renderizarDocumentosFallback(dataSource);
        }
    } else {
        renderizarDocumentosFallback(dataSource);
    }
}

function renderizarDocumentosFallback(data) {

    let currentUserId = Number(window.usuarioActualId || 0);

    let html = `
        <table class="table table-bordered">
            <thead>
                <tr>
                    <th>Título</th>
                    <th>Descripción</th>
                    <th>Formato</th>
                    <th>Autor</th>
                    <th>Fecha</th>
                    <th>Acción</th>
                </tr>
            </thead>
            <tbody>
    `;

    if (data.length === 0) {
        html += `<tr><td colspan="6" class="text-center">No hay documentos</td></tr>`;
    } else {
        data.forEach(d => {

            let esAutor = (d.UsuarioAutorID === currentUserId);

            html += `
                <tr>
                    <td>${d.TituloDoc || ''}</td>
                    <td>${d.CuerpoDoc || ''}</td>
                    <td>${d.FormatoDoc || ''}</td>
                    <td>${d.Autor || '-'}</td>
                    <td>${d.FechaCreacion ? new Date(d.FechaCreacion).toLocaleDateString() : ''}</td>
                    <td>
                        <button class="btn btn-success btn-sm"
                            onclick="aprobarDocumento(${d.DocumentoID})"
                            ${esAutor ? 'disabled' : ''}>
                            Aprobar
                        </button>
                    </td>
                </tr>
            `;
        });
    }

    html += "</tbody></table>";

    $("#divDocumentos").html(html);
}

function aprobarDocumento(id) {

    let url = ObtenerUrl("urlAprobarDocumento").replace("__id__", id);

    if (confirm("¿Desea aprobar este documento?")) {
        window.location.href = url;
    }
}

function doSearch(reset) {

    if (loading) return;

    let texto = $('#q_buscar').val();

    if (!texto) {
        alert("Ingrese un término de búsqueda");
        return;
    }

    if (reset) page = 1;

    loading = true;

    $.ajax({
        url: '/BuscarDoc/ConsultarDocumentos',
        method: 'POST',
        data: {
            value: texto,
            page: page,
            pageSize: pageSize
        },
        success: function (res) {

            let items = (res && res.Results) ? res.Results : (res || []);

            let mapped = items.map(function (it) {
                return {
                    DocumentoID: it.DocumentoID,
                    TituloDoc: it.Titulo || it.TituloDoc,
                    CuerpoDoc: it.Descripcion || it.CuerpoDoc,
                    FormatoDoc: it.Formato || it.FormatoDoc,
                    FechaCreacion: it.FechaCreacion ? new Date(it.FechaCreacion) : null,
                    Autor: it.Autor || '',
                    UsuarioAutorID: it.UsuarioAutorID || 0
                };
            });

            renderizarDocumentos(mapped);
        },
        complete: function () {
            loading = false;
        }
    });
}