var InitApp = function () {
    var datatable = {
        students: {
            object: null,
            options: {
                bInfo: true,
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],
                ajax: {
                    url: "/reporte/estudiantes-adeudos/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#term_select").val();
                        data.type = $("#type_select").val();
                    }
                },
                order: [[1, "asc"]],
                columns: [                   
                    {
                        title: "Código",
                        data: "code",
                        width: "50px"
                    },
                    {
                        title: "Estudiante",
                        data: "name"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career",
                        width: "250px"
                    },
                    {
                        title: "Plan",
                        data: "curriculum"
                    },
                    //{
                    //    title: "Ciclo",
                    //    data: "academicYear"
                    //},
                    //{
                    //    title: "Créditos",
                    //    data: "credits"
                    //},
                    {
                        title: "Deuda",
                        data: "total",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            return `<button class="btn btn-primary m-btn btn-sm m-btn--icon btn-payments" data-object="${data.proto().encode()}"><span><i class="la la-eye"></i><span>Ver pagos</span></span></button>`;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);

                            $.fileDownload(`/reporte/estudiantes-adeudos/reporte-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        termId: $("#term_select").val(),
                                        year: $("#type_select").val(),
                                    },
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    }
                                }
                            ).done(function () {

                            })
                                .fail(function () { alert('Falló la descarga del archivo!'); })

                                .always(function () {
                                    $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                                });
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#students_table").DataTable(this.options);

                $("#students_table").on("click", ".btn-payments", function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();

                    $("#studentId").val(object.id);
                    $("#student-code").text(object.code);
                    $("#student-name").text(object.name);

                    datatable.payments.load();
                });
            },
            load: function () {
                this.object.ajax.reload();
            }
        },
        payments: {
            object: null,
            options: {
                info:false,
                paging: false,
                ordering: false,
                serverSide: false,
                ajax: {
                    url: "/reporte/estudiantes-adeudos/deudas/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#term_select").val();
                        data.studentId = $("#studentId").val();
                        data.type = $("#type_select").val();
                    },
                    dataSrc: ""
                },
                columns: [
                    {
                        title: "Tipo",
                        data: null,
                        //width: "120px",
                        render: function (data) {
                            return `<span class="m-badge m-badge--brand m-badge--wide">${data.type}</span>`;
                        }
                    },
                    {
                        title: "Concepto",
                        data: "description"
                    },
                    //{
                    //    title: "Estado",
                    //    data: "status",
                    //    width: "70px"
                    //},
                    {
                        title: "Monto",
                        data: "total",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    }
                ]
            },
            load: function () {
                if (this.object !== undefined && this.object !== null) {
                    this.object.clear().draw();
                    this.object.columns.adjust().draw();
                    this.object.ajax.reload();
                    //this.object.columns.adjust().draw();
                }
                else this.object = $("#payments-table").DataTable(this.options);

                this.object.columns.adjust();

                $("#payments-modal").modal("show");
            },
        }
    };

    var select = {
        term: {
            init: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (data) {
                    $("#term_select").select2({
                        data: data.items
                    });

                    if (data.selected !== null) {
                        $("#term_select").val(data.selected);
                        $("#term_select").trigger("change.select2");
                    }

                    datatable.students.init();

                    $("#term_select").on("change", function (e) {
                        datatable.students.load();
                    });
                });
            }
        },
        type: {
            init: function () {
                $("#type_select").select2({
                    minimumResultsForSearch: 10
                }).on("change", function () {
                    datatable.students.load();
                });
            }
        },
        init: function () {
            select.term.init();
            select.type.init();
        }
    };

    var events = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.students.load();
            });
        }
    }

    return {
        init: function () {
            select.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});