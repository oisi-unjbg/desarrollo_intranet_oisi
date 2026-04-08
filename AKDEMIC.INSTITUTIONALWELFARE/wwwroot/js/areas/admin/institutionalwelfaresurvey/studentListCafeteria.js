var InitApp = function () {



    var private = {
        objects: {}
    };
    var table = {
        options: {
            ajax: {
                url: "/admin/ficha-evaluacion/listado-estudiantes-comedor-dt".proto().parseURL(),
                type: "GET",
                data: function (data) {
                    delete data.columns;
                    data.search = $("#search").val();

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
                    data: "sum",
                    title: "Puntaje"
                },
                {
                    data: null,
                    title: "Opciones",
                    orderable: false,
                    render: function (data) {
                        var template = "";

                        if (!data.existAssistance) {
                            if (data.enableCafeteria) {
                                template += `<button data-id='${data.id}' class="btn btn-danger btn-sm m-btn btn-disable-comedor"><i class=\"la la-coffee\"></i> Deshabilitar Comedor</button> `;
                            }
                            else {
                                template += `<button data-id='${data.id}' class="btn btn-primary btn-sm m-btn btn-enable-comedor"><i class=\"la la-coffee\"></i> Habilitar Comedor</button> `;
                            }
                        }
                        //template += `<button  data-id='${data.studentId}' class="btn btn-brand btn-sm m-btn btn-download"><i class=\"la la-download\"></i></button> `;
                        //template += `<button data-id='${data.studentId}' data-recordid = '${$("#recordId").val()}' class="btn btn-info btn-sm m-btn btn-detail"><i class=\"la la-eye\"></i></button> `;
                        //template += `<button data-id='${data.studentId}' class="btn btn-primary btn-sm m-btn btn-download-2"><i class=\"la la-download\"></i></button> `;
                        return template;
                    }
                }
            ]
        },
        reload: function () {
            this.objects.ajax.reload();
        },
        init: function () {
            //$("#search").doneTyping(function () {
            //    private.objects["tbl-data"].draw();
            //});
            private.objects["datatable"] = $("#data-table").DataTable(this.options);
            private.objects["datatable"].on("click", ".btn-enable-comedor",
                function () {
                    var btn = $(this);
                    btn.addLoader();
                    var id = $(this).data("id");
                    $.ajax(
                        {
                            url: `/admin/ficha-evaluacion/gestion-estudiantes-comedor/${id}`.proto().parseURL(),
                            type: "POST",
                            success: function (result) {
                                toastr.success("Alumno habilitado con exito", "Éxito");
                                private.objects["datatable"].draw();
                                btn.removeLoader();
                            },
                            error: function (errormessage) {
                            }
                        }
                    );
                }
            );
            private.objects["datatable"].on("click", ".btn-disable-comedor",
                function () {
                    var btn = $(this);
                    btn.addLoader();
                    var id = $(this).data("id");
                    $.ajax(
                        {
                            url: `/admin/ficha-evaluacion/gestion-estudiantes-comedor/${id}`.proto().parseURL(),
                            type: "POST",
                            success: function (result) {
                                toastr.success("Alumno deshabilitado con exito", "Éxito");
                                private.objects["datatable"].draw();
                                btn.removeLoader();
                            },
                            error: function (errormessage) {
                            }
                        }
                    );
                }
            );

            $("#select-term").on('change', function () {
                private.objects["datatable"].draw();
            });
            $("#search").doneTyping(function () {
                private.objects["datatable"].draw();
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