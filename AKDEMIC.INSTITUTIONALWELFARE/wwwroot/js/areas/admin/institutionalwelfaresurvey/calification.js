var InitApp = function () {
    var table = {
        object: null,
        options: {
            ajax: {
                url: "/admin/ficha-evaluacion/listado-estudiantes-detalle".proto().parseURL(),
                type: "GET",
                data: function (data) {
                    delete data.columns;
                    data.search = $("#search").val();
                    data.recordId = $("#recordId").val();
                    data.termId = $("#select-term").val();
                    data.toEvaluate = true;
                }
            },
            columns: [
                {
                    data: "fullName",
                    title: "Estudiante"
                },
                {
                    data: "userName",
                    title: "Código"
                },
                {
                    data: null,
                    title: "Opciones",
                    orderable: false,
                    width: "150px",
                    render: function (data) {
                        var template = "";
                        var editUrl = `/admin/ficha-evaluacion/${$("#recordId").val()}/${data.studentId}/${$("#select-term").val()}/calificacion`.proto().parseURL();
                        template = `<a class="btn btn-primary btn-sm m-btn" href="${editUrl}"><i class=\"la la-check-square\"></i></a> `;          
                        return template;
                    }
                }
            ]
        },
        reload: function () {
            this.object.ajax.reload();
        },
        init: function () {
            //$("#search").doneTyping(function () {
            //    private.objects["tbl-data"].draw();
            //});
            this.object = $("#data-table").DataTable(this.options);
            $("#select-term").on('change', function () {
                table.reload();
            });
            $("#search").doneTyping(function () {
                table.reload();
            });

        },
    };

    var select = {
        init: function () {
            $.ajax({
                type: 'GET',
                url: '/periodos/get',
                success: function (data) {
                    if (data.selected != null) {
                        $("#select-term").select2({
                            data: data.items
                        }).val(data.selected).trigger('change');
                    } else {

                        $("#select-term").select2({
                            data: data.items
                        });
                    }

                }
            }).done(function () {
                table.init();
            });
        }
    };

    return {
        init: function () {
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});