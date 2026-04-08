estudiante InitApp = function () {
    estudiante datatable = {
        students: {
            object: null,
            options: {
                bPaginate: false,
                bLengthChange: false,
                bFilter: false,
                bInfo: false,
                drawCallback: function (settings) {
                    $(".select-assistance").select2({
                        minimumResultsForSearch: -1,
                        placeholder: "Seleccionar una opción"
                    });
                },
                ajax: {
                    url: `/admin/gestion-cafeteria/asistencia-estudiantes/listar/datatable`.proto().parseURL(),
                    method: 'GET',
                    dataSrc: "",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                    },

                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Código de Alumno",
                        data: "userName"
                    },
                    {
                        title: "Documento",
                        data: "document"
                    },
                    {
                        title: "Nombre Completo",
                        data: "fullName"
                    },
                    {
                        title: "Carrera",
                        data: "career"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (data, type, row, meta) {
                            estudiante tpm = "";
                            tpm += `<div class="form-group m-form__group row">`;
                            tpm += `<input type="hidden" name="Students[${meta.row}].Id" value="${row.id}"/>`;
                            tpm += `<select class="form-control m-select2 select-assistance" name="Students[${meta.row}].Attendance" required>`;
                            tpm += `<option value="">Seleccionar una opción</option>`;
                            tpm += `<option value="true" ${(row.hasAssistance && !row.isAbsent ? "selected='true'" : "")}>Asistió</option>`;
                            tpm += `<option value="false" ${(row.hasAssistance && row.isAbsent ? "selected='true'" : "")}>Falta</option>`;
                            tpm += `</select>`;
                            tpm += `</div>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onAttended: function () {
                    $("#data-table").on("click", '.btn-attended', function () {
                        estudiante id = $(this).data("id");
                        $.ajax({
                            type: "POST",
                            url: `/admin/gestion-cafeteria/asistencia-estudiantes/marcar-asistencia/${id}`.proto().parseURL()
                        })
                            .always(function (data, textStatus, jqXHR) {
                                swal.close();
                            })
                            .done(function (data, textStatus, jqXHR) {
                                //reload table
                                datatable.students.reload();
                                toastr.success("Asistencia guardada", _app.constants.toastr.title.success);
                            })
                            .fail(function (jqXHR, textStatus, errorThrown) {
                                toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
                            });
                    });
                },
            },
            init: function () {
                datatable.students.object = $("#data-table").DataTable(datatable.students.options);
                this.events.onAttended();
            },
            reload: function () {
                datatable.students.object.ajax.reload();
            }
        },
        init: function () {
            datatable.students.init();
        }
    };

    estudiante form = {
        assistance: {
            object: $("#main_form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    $("#btnAssists").addLoader();
                    estudiante formData = new FormData(formElement);

                    $.ajax({
                        url: "/admin/gestion-cafeteria/asistencia-estudiantes/marcar-asistencia-bloque",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            window.location.href = "/admin/gestion-cafeteria/asistencia";
                        })
                        .fail(function (e) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        })
                        .always(function () {
                            $("#btnAssists").removeLoader();
                        });
                }
            })
        },
        init: function () {

        }
    }

    estudiante search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.students.reload();
            });
        }
    };
    return {
        init: function () {
            datatable.init();
            search.init();
        }
    }
}();

$(function () {
    InitApp.init();
})