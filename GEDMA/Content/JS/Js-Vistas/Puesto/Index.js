$(document).ready(function () {
    ObtenerPuestos();
});

function ObtenerPuestos() {
    let url = ObtenerUrl("urlObtenerPuestos");

    AjaxCall(url, '', 'POST').done(function (response) {
        $("#divPuestos").dxDataGrid({
            dataSource: response,
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            showBorders: true,
            wordWrapEnabled: true,
            columns: [
                {
                    dataField: "nomPuesto",
                    caption: "Puesto",
                    alignment: "center",
                },
                {
                    dataField: "descPuesto",
                    caption: "Descripción",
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
                                let url = ObtenerUrl('urlEditar');
                                window.location.href = url.replace('__id__', options.data.idPuesto);
                            })
                            .appendTo(container);
                    }
                },
                {
                    width: 100,
                    alignment: 'center',
                    cellTemplate: function (container, options) {
                        $('<a />').addClass('btn btn-danger button-group-item')
                            .text("Eliminar")
                            .width(80)
                            .on('dxclick', function () {
                                Eliminar(options.data.idPuesto);
                            })
                            .appendTo(container);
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

function Eliminar(PuestoID) {
    const result = alertas_mensajes_sweet('¿Está seguro que desea eliminar el puesto seleccionado?', 'confirm', 'warning');

    result.then((result) => {
        if (result.isConfirmed) {
            var url = ObtenerUrl('urlEliminar');
            window.location.href = url.replace('__id__', PuestoID);
        }
    });
}