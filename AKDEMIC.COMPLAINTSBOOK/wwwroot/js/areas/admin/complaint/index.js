var index = function () {
    var datatable = {
        object: null,
        options: {
            ajax: {
                url: "/admin/reclamos/get-datatable".proto().parseURL(),
                data: function (data) {
                    data.search = $("#search").val();
                    data.dependencyId = $("#dependency_select").val();
                    data.startdate = $("#start_createdat").val();
                    data.enddate = $("#end_createdat").val();
                }
            },
            columns: [
                {
                    data: "code",
                    title: "Código",
                },
                {
                    data: "createdAt",
                    title: "Fec. Creación"
                },
                {
                    data: "documentNumber",
                    title: "Documento"
                },
                {
                    data: "fullName",
                    title: "Usuario"
                },
                {
                    data: "complaintType",
                    title: "Tipo"
                },
                {
                    data: "dependency",
                    title: "Dependencia"
                },
                {
                    data: "status",
                    title: "Estado"
                },
                {
                    data: null,
                    title: "Opciones",
                    render: function (row) {
                        var tmp = "";
                        tmp += `<a title="Editar" href="/admin/reclamos/editar/${row.id}" class="btn btn-primary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-edit"></i></a> `;
                        tmp += `<a title="Descargar" target="_blank" href="/admin/reclamos/pdf?id=${row.id}" class="btn btn-secondary m-btn m-btn--icon btn-sm m-btn--icon-only"><i class="la la-download"></i></a>`;
                        return tmp;
                    }
                }
            ],
            dom: 'Bfrtip',
            buttons: [
                'excel', 'pdf'
            ]
        },
        reload: function () {
            datatable.object.ajax.reload();
        },
        init: function () {
            datatable.object = $("#datatable_complaints").DataTable(datatable.options);
        }
    };

    var select = {
        dependency: {
            init: function () {
                $.ajax({
                    url: "/get-dependencias/select",
                    type: "GET"
                })
                    .done(function (e) {
                        $("#dependency_select").select2({
                            data: e
                        });

                        $("#dependency_select").on("change", function () {
                            datatable.reload();
                        })
                    })
            }
        },
        init: function () {
            select.dependency.init();
        }
    }

    var datepicker = {
        init: function () {
            $("#start_createdat").datepicker();
            $("#end_createdat").datepicker();

            $("#start_createdat").on("change", function () {
                datatable.reload();
            })

            $("#end_createdat").on("change", function () {
                datatable.reload();
            })
        }
    }

    return {
        init: function () {
            select.init();
            datepicker.init();
            datatable.init();
        }
    };
}();

$(function () {
    index.init();
}); 