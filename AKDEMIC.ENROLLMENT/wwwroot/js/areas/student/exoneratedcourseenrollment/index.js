var InitApp = function () {

    var datatable = {
        payments: {
            object: null,
            options: {
                info:false,
                serverSide: false,
                paging: false,
                ordering: false,
                orderable: false,
                ajax: {
                    url: "/matricula-exonerados/pagos".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                    },
                    dataSrc: ""
                },
                columns: [
                    {
                        data: "name",
                        title: "Compromiso de Pago"
                    },
                    {
                        data: "cost",
                        title: "Costo",
                        width: "70px",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#payments-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        courses: {
            object: null,
            options: {
                info: false,
                serverSide: false,
                filter: false,
                ordering: false,
                ajax: {
                    url: `/matricula-exonerados/cursos`.proto().parseURL(),
                    type: "GET"
                },
                paging: false,
                columns: [
                    //{
                    //    data: "year",
                    //    title: "Ciclo",
                    //    //width: "70px"
                    //},
                    {
                        data: "code",
                        title: "Código",
                        //width: "70px"
                    },
                    {
                        data: "course",
                        title: "Curso"
                    },
                    {
                        data: null,
                        title: "Sección",
                        //width: "70px"
                        render: function (data) {
                            return 'EXONERADO';
                        }
                    },
                    {
                        data: "credits",
                        title: "Créditos",
                        className: "text-center",
                        //width: "70px"
                    },
                    {
                        data: null,
                        title: " ",
                        width: "50px",
                        className: "text-center",
                        render: function (data) {
                            return '<button type="button" class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="' + data.id + '"><i class="la la-trash"></i></button>';
                        }
                    }
                ],
                footerCallback: function (row, data, start, end, display) {
                    var api = this.api();

                    // Remove the formatting to get integer data for summation
                    var intVal = function (i) {
                        return typeof i === 'string' ?
                            i.replace(/[\$,]/g, '') * 1 :
                            typeof i === 'number' ?
                                i : 0;
                    };

                    // Total over all pages
                    total = api
                        .column(3)
                        .data()
                        .reduce(function (a, b) {
                            return intVal(a) + intVal(b);
                        }, 0);

                    // Update footer
                    $(api.column(3).footer()).html(total);

                    if (total > 0) {
                        $("#info-message").removeClass("m--hide");
                    }
                    else
                        $("#info-message").addClass("m--hide");
                }
            },
            init: function () {
                this.object = $("#courses_table").DataTable(this.options);

                $("#courses_table").on("click", ".delete", function () {
                    var id = $(this).data("id");
                    mApp.block(".m-content");

                    $.ajax({
                        url: "/matricula-exonerados/eliminar",
                        type: "POST",
                        data: {
                            evaluationId: id
                        }
                    })
                        .done(function (data) {
                            datatable.courses.reload();
                            datatable.payments.reload();

                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        })
                        .fail(function (e) {
                            if (e.responseText !== null && e.responseText !== "")
                                swal({
                                    title: "Operación fallida",
                                    text: e.responseText,
                                    type: "error",
                                    confirmButtonText: "Entendido"
                                });
                            else {
                                toastr.error(_app.constants.toastr.message.error.task, "Error");
                            }
                        })
                        .always(function () {
                            mApp.unblock(".m-content");
                        });
                });
            },
            reload: function () {
                this.object.ajax.reload();
            },
            count: function () {
                return this.object.data().count();
            }
        }
    };

    var events = {
        init: function () {
            $(".course-term").on("click", function () {
                var id = $(this).data("id");
                console.log(id);
                var messageText = `Realizar la matrícula para la exoneración del curso ${$(this).data("code")}-${$(this).data("name")}`;

                swal({
                    title: "Confirmar matrícula",
                    text: messageText,
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Confirmar matrícula",
                    confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: "/matricula-exonerados/registrar".proto().parseURL(),
                                type: "POST",
                                data: {
                                    courseId: id
                                },
                            }).done(function () {
                                swal({
                                    title: "Matrícula confirmada",
                                    text: "La matrícula se ha registrado satisfactoriamente",
                                    type: "success",
                                    confirmButtonText: "Entendido"
                                });

                                datatable.courses.reload();
                                datatable.payments.reload();
                            }).fail(function (e) {
                                if (e.responseText !== null && e.responseText !== "")
                                    swal({
                                        title: "Matrícula fallida",
                                        text: e.responseText,
                                        type: "error",
                                        confirmButtonText: "Entendido"
                                    });
                                else {
                                    swal.close();
                                    toastr.error(_app.constants.toastr.message.error.task, "Error");
                                }
                            });
                        });
                    },
                    allowOutsideClick: () => !swal.isLoading()
                });
            });
        }
    };

    return {
        init: function () {
            events.init();
            datatable.payments.init();
            datatable.courses.init();
        },
        confirmation: function () {
            confirmation();
        }
    };
}();

$(function () {
    InitApp.init();
});