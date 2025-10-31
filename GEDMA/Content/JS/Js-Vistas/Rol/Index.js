$(document).ready(function () {
    ObtenerRoles();
});

function ObtenerRoles() {
    let url = ObtenerUrl("urlObtenerRoles");

    AjaxCall(url, '', 'POST').done(function (response) {
        $("#divRoles").dxDataGrid({
            dataSource: response,
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            showBorders: true,
            wordWrapEnabled: true,
            columns: [
                {
                    dataField: "NombreRol",
                    caption: "Rol",
                    alignment: "center",
                },
                {
                    dataField: "DescRol",
                    caption: "Descripción",
                    alignment: "center"
                },
                {
                    dataField: "Unidad",
                    caption: "Unidad",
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
                                window.location.href = url.replace('__id__', options.data.RolID);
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
                                Eliminar(options.data.RolID);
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

function Eliminar(RolID) {
    const result = alertas_mensajes_sweet('¿Está seguro que desea eliminar el rol seleccionado?', 'confirm', 'warning');

    result.then((result) => {
        if (result.isConfirmed) {
            var url = ObtenerUrl('urlEliminar');
            window.location.href = url.replace('__id__', RolID);
        }
    });
}
