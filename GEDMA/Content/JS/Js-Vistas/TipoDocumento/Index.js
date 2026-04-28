$(document).ready(function () {
    ObtenerTipoDocumentos();
});

function ObtenerTipoDocumentos() {
    let url = ObtenerUrl("urlObtenerTipoDocumentos");

    AjaxCall(url, '', 'POST').done(function (response) {
        $("#divTipoDocumento").dxDataGrid({
            dataSource: response,
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            showBorders: true,
            wordWrapEnabled: true,
            columns: [
                {
                    dataField: "nomTipoDocumento",
                    caption: "Tipo de documento",
                    alignment: "center",
                },
                {
                    dataField: "descTipoDocumento",
                    caption: "Descripción",
                    alignment: "center"
                },
                {
                    dataField: "activo",
                    caption: "Activo",
                    alignment: "center"
                },
                {
                    width: 100,
                    alignment: 'center',
                    cellTemplate: function (container, options) {
                        $('<a />').addClass('btn btn-primary')
                            .text('Editar')
                            .width(80)
                            .on('dxclick', function () {
                                let url = ObtenerUrl('urlAdministrar');
                                window.location.href = url.replace('__id__', options.data.idTipoDoc);
                            })
                            .appendTo(container);
                    }
                },
                {
                    width: 100,
                    alignment: 'center',
                    cellTemplate: function (container, options) {
                        if (options.data.activo === "No") {
                            $('<a />').addClass('btn btn-danger button-group-item')
                                .text("Eliminar")
                                .width(80)
                                .on('dxclick', function () {
                                    Eliminar(options.data.idTipoDoc);
                                })
                                .appendTo(container);
                        }
                    }
                }
            ],
            showColumnLines: true,
            showRowLines: true,
            paging: {
                pageSize: 10
            }
        });
    });
}

function Eliminar(idTipoDoc) {
    const result = alertas_mensajes_sweet('¿Está seguro que desea eliminar el tipo de documento seleccionado?', 'confirm', 'warning');

    result.then((result) => {
        if (result.isConfirmed) {
            var url = ObtenerUrl('urlEliminar');
            window.location.href = url.replace('__id__', idTipoDoc);
        }
    });
}
