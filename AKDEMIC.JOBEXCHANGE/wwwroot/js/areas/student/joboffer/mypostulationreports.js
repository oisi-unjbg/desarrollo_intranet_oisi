(function(){
    const id = "#table";
    const options = {
        sPaginationType: "full_numbers",
        ordering: false,
        responsive: true,
        paging: true,
        processing: true,
        serverSide: true,
        language: {
            "lengthMenu": "Mostrar _MENU_ Entradas",
            "zeroRecords": "No se encontraron registros",
            "info": "Mostrando la página _PAGE_ de _PAGES_",
            "infoEmpty": "No hay registros disponibles",
            "infoFiltered": "(filtrado de _MAX_ registros totales)",
            "search": "Buscar: "
        },
        "bProcessing": true,
        ajax: {
            url: "../ofertas-laborales/mi-reporte-de-postulaciones/get",
            type: "POST"
        },
        columns: [
                { title: "Nombre Empresa", data: "company" },
                { title: "Puesto", data: "position" },
                { title: "Estado", data: "status" },
                { title: "Fecha Postulación", data: "postulation" }
        ],
        "aLengthMenu": [[10, 25, 50, 100, -1], [10, 20, 50, 100, "Todos"]],
        dom: 'Blfrtip',
        buttons: [
            {
                extend: 'excel',
                title: 'Mi reporte de postulaciones'
            },
            {
                extend: 'pdf',
                title: 'Mi reporte de postulaciones',
                customize: function (doc) {
                    var colCount = new Array();
                    $("#table").find('tbody tr:first-child td').each(function () {
                        if ($(this).attr('colspan')) {
                            for (var i = 1; i <= $(this).attr('colspan'); i++) {
                                colCount.push('*');
                            }
                        } else { colCount.push('*'); }
                    });
                    doc.content[1].table.widths = colCount;
                }
            }
        ]
    };
    $(id).DataTable(options);
})();