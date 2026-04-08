var index = function () {

    var datatable = {
        requests: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/correccion-aplazados/get-datatable".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#select_term").val();
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: null,
                        title: "Código",
                        render: function (row) {
                            return `${row.courseCode} - ${row.courseName}`;
                        }
                    },
                    {
                        data: "userName",
                        title: "Usuario"
                    },
                    {
                        data: "fullName",
                        title: "Estudiante"
                    },
                    {
                        data: "newGrade",
                        title: "Nueva Nota"
                    },
                    {
                        data: null,
                        title: "Estado",
                        orderable: false,
                        render: function (row) {
                            if (row.termActive) {
                                switch (row.status) {
                                    case 1:
                                        return `<span class="m-badge m-badge--metal m-badge--wide">Pendiente</span>`;
                                    case 2:
                                        return `<span class="m-badge m-badge--primary m-badge--wide">Aprobado</span>`;
                                    case 3:
                                        return `<span class="m-badge m-badge--danger m-badge--wide">Rechazado</span>`;
                                    default:
                                        return "-";
                                }
                            } else {
                                switch (row.status) {
                                    case 2:
                                        return "<span class='m-badge m-badge--success m-badge--wide'> Aprobado </span>";
                                    case 3:
                                        return "<span class='m-badge m-badge--danger m-badge--wide'> Rechazado </span>";
                                    default:
                                        return "<span class='m-badge m-badge--metal m-badge--wide'> Vencido </span>";
                                }
                            }

                        }
                    },
                    {
                        data: null,
                        title: " ",
                        width: 100,
                        orderable: false,
                        render: function (row) {
                            var html = `<button class="btn btn-info m-btn btn-sm m-btn--icon m-btn--icon-only btn-detail" data-object="${row.proto().encode()}" title="Ver detalle"><i class="la la-eye"></i></button> `;

                            if (row.status == 1 && row.termActive) {
                                html += `<button class="btn btn-success m-btn btn-sm m-btn--icon m-btn--icon-only approve" data-id="${row.id}" title="Aprobar"><i class="la la-check"></i></button> `;
                                html += `<button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only disapprove" data-id="${row.id}" title="Rechazar"><i class="la la-remove"></i></button>`;
                            }

                            return html;
                        }
                    }
                ]
            },
            init: function () {
                $("#ajax_data").on("click", ".approve", function () {
                    var id = $(this).data("id");
                    form.approve.load(id, this);
                });
                $("#ajax_data").on("click", ".disapprove", function () {
                    var id = $(this).data("id");
                    form.disapprove.load(id, this);
                });
                $("#ajax_data").on("click", ".btn-detail", function () {
                    var object = $(this).data("object");
                    object = object.proto().decode();


                    $("#observations").val(object.observations);

                    $("#prev-grade").val(object.oldGrade);
                    $("#new-grade").val(object.newGrade);
                    $("#date").val(object.createdAt);
                    $("#teacher").val(object.teacher);

                    if (object.state == 2 || object.state == 3) {
                        $("#updatedby").val(object.updatedBy);
                    } else {
                        $("#updatedby").val("");
                    }

                    if (object.file != null && object.file != "") {
                        var url = `/file/${object.file}`.proto().parseURL();
                        $("#file-url").prop("href", url);
                        $("#file-container").show();
                    }
                    else {
                        $("#file-container").hide();
                    }

                    $("#request_modal").modal("show");
                });
            },
            reload: function () {
                if (datatable.requests.object == null) {
                    datatable.requests.object = $("#ajax_data").DataTable(this.options);
                } else {
                    datatable.requests.object.ajax.reload();
                }
            }
        },
        init: function () {
            datatable.requests.init();
        }
    };

    var select = {
        term: {
            init: function () {
                $("#select_term").on("change", function () {
                    datatable.requests.reload();
                });

                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (data) {
                    $("#select_term").select2({
                        data: data.items
                    });

                    if (data.selected !== null) {
                        $("#select_term").val(data.selected);
                        $("#select_term").trigger("change");
                    }
                }).fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            }
        },
        init: function () {
            select.term.init();
        }
    };

    var form = {
        approve: {
            load: function (id, element) {
                swal({
                    title: "Confirmar aprobación de la solicitud",
                    text: "Se aprobará la solicitud indicada y se cambiará la nota de manera automática",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, aprobarla",
                    confirmButtonClass: "btn btn-success",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: "/admin/correccion-aplazados/actualizar-estado",
                                type: "POST",
                                data: {
                                    Id: id,
                                    Approved: true
                                },
                                success: function () {
                                    datatable.requests.reload();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function (e) {
                                    toastr.error(e.responseText, _app.constants.toastr.title.error);
                                },
                                complete: function () {
                                    swal.close();
                                }
                            });
                        });
                    }
                });
            }
        },
        disapprove: {
            load: function (id, element) {
                swal({
                    title: "Rechazar la solicitud",
                    text: "Se rechazará la solicitud indicada ¿Desea continuar?",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, rechazar",
                    confirmButtonClass: "btn btn-danger",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: "/admin/correccion-aplazados/actualizar-estado",
                                type: "POST",
                                data: {
                                    Id: id,
                                    Approved: false
                                },
                                success: function () {
                                    datatable.requests.reload();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function () {
                                    toastr.error(e.responseText, _app.constants.toastr.title.error);
                                },
                                complete: function () {
                                    swal.close();
                                }
                            });
                        });
                    }
                });
            }
        }
    };


    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.requests.reload();
            });
        }
    }

    return {
        init: function () {
            search.init();
            datatable.init();
            select.init();
        }
    }
}();

$(function () {
    index.init();
});

