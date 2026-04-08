var InitApp = function () {

    var datatable = {
        careers: {
            object: null,
            options: {
                ajax: {
                    url: `/reporte/matricula-alumnos/detallado/get`.proto().parseURL(),
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#select_term").val();
                    },
                    dataSrc: ""
                },
                filter: true,
                serverSide: false,
                columns: [
                    {
                        data: "faculty",
                        title: "Facultad"
                    },
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "enrolled",
                        title: "N° matriculados"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            var url = `/reporte/matricula-alumnos/detallado/pdf/${$("#select_term").val()}/${data.id}`;
                            var excelUrl = `/reporte/matricula-alumnos/detallado/excel/${$("#select_term").val()}/${data.id}`;

                            var html = `<a href="${url}" target="_blank" class="btn btn-brand btn-sm m-btn m-btn--icon"><span><i class="la la-file-text-o"></i><span> PDF Detallado </span></span></a> `;
                            html += ` <a href="${excelUrl}" target="_blank" class="btn btn-info btn-sm m-btn m-btn--icon"><span><i class="la la-file-text-o"></i><span> Excel </span></span></a> `;

                            return html;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $('#search').on('keyup', function () {
                    datatable.careers.object.search(this.value).draw();
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var select = {
        terms: {
            init: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (data) {
                    $("#select_term").select2({
                        data: data.items
                    });

                    if (data.selected !== null) {
                        $("#select_term").val(data.selected);
                        $("#select_term").trigger("change.select2");
                    }

                    datatable.careers.init();

                    $("#select_term").on("change", function (e) {
                        datatable.careers.reload();
                    });

                });
            }
        }
    };

    return {
        init: function () {
            select.terms.init();
        },
        table: function () {
            return datatable.careers.object;
        }
    };
}();

$(function () {
    InitApp.init();
});