var InitApp = function () {
    var datatable = {
        medicalAppointmentRequest: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/alumno/solicitud-citas-medicas/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.state = $("#state").val();
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Doctor",
                        data: "doctorFullName"
                    },
                    {
                        title: "Fecha Inicio",
                        data: "startTimeMedicalCare"
                    },
                    {
                        title: "Fecha Fin",
                        data: "endTimeMedicalCare"
                    },
                    {
                        title: "Estado",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";

                            if (data.state == 0) {
                                template += `<span class="m-badge m-badge--info m-badge--wide">${data.stateText}</span>`
                            } else if (data.state == 1) {
                                template += `<span class="m-badge m-badge--success m-badge--wide">${data.stateText}</span>`
                            } else if (data.state == 2) {
                                template += `<span class="m-badge m-badge--danger m-badge--wide">${data.stateText}</span>`
                            }
                            return template;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";

                            if (data.state == 0) {
                                //Edit
                                template += `<button type="button" `;
                                template += "class='btn btn-info ";
                                template += "m-btn btn-sm m-btn--icon btn-edit' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<span><i class='la la-edit'></i><span>Editar</span></span></button> ";
                                //Delete
                                template += `<button type="button" `;
                                template += "class='btn btn-danger btn-delete ";
                                template += "m-btn btn-sm  m-btn--icon-only' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<i class='la la-trash'></i></button>";
                            }

                            return template;
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#data-table").on('click', '.btn-edit', function () {
                    var id = $(this).data("id");
                    modal.edit.show(id);
                });

                $("#data-table").on('click', '.btn-delete', function () {
                    var id = $(this).data("id");
                    modal.delete(id);
                });
            }
        },
        init: function () {
            this.medicalAppointmentRequest.init();
        }
    };

    var modal = {
        create: {
            object: $("#add-form").validate({
                submitHandler: function (form, e) {
                    $("#btnSave").addLoader();
                    e.preventDefault();
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: $(form).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.medicalAppointmentRequest.reload();
                        modal.create.clear();
                    }).fail(function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        $("#btnSave").removeLoader();
                        //if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        //else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        //$("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {

                    });
                }
            }),
            clear: function () {
                $("#btnSave").removeLoader();
                modal.create.object.resetForm();
                $("#add-form select[name=Area]").val(0).trigger("change");
                $("#add-form select[name=DoctorId]").prop("disabled", true);
            },
            events: function () {
                $("#addModal").on("hidden.bs.modal", function () {
                    modal.create.clear();
                });
            }
        },
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (form, e) {
                    $("#btnEdit").addLoader();
                    e.preventDefault();
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: $(form).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.medicalAppointmentRequest.reload();
                        modal.edit.clear();
                    }).fail(function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        $("#btnEdit").removeLoader();
                        //if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        //else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        //$("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {

                    });
                }
            }),
            load: function (id) {
                $.ajax({
                    url: `/alumno/solicitud-citas-medicas/${id}/detalle`.proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#edit-form input[name=Id]").val(result.id);
                    $("#edit-form input[name=StartTimeMedicalCare]").val(result.startTimeMedicalCare);
                    $("#edit-form input[name=StartTimeMedicalCare]").datetimepicker('update', result.startTimeMedicalCare);
                    $("#edit-form select[name='DoctorId']").append(new Option(`${result.doctorFullName}`, `${result.doctorId}`, true, true));
                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                    else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#add_form_msg").removeClass("m--hide").show();
                }).always(function () {

                });
            },
            show: function (id) {
                modal.edit.clear();
                $("#btnEdit").removeLoader();
                modal.edit.load(id);
                $("#editModal").modal("toggle");
            },
            clear: function () {
                modal.edit.object.resetForm();
                $("#edit-form select[name=Area]").val(0).trigger("change");
            },
        },
        delete: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "La solicitud de cita médica será eliminada.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarla",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: ("/alumno/solicitud-citas-medicas/eliminar").proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "La solicitud de cita médica ha sido eliminada con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.medicalAppointmentRequest.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "La solicitud de cita médica presenta información relacionada"
                                });
                            }
                        });
                    });
                },
                allowOutsideClick: () => !swal.isLoading()
            });
        },
        init: function () {
            this.create.events();
        }

    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.medicalAppointmentRequest.reload();
            });
        }
    };
    var select = {
        init: function () {
            this.institutionalWelfareArea.init();
            this.state.init();
            this.users.init();
        },
        state: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $("#state").select2();
            },
            events: function () {
                $("#state").on("change", function () {
                    datatable.medicalAppointmentRequest.reload();
                });
            }
        },
        institutionalWelfareArea: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/bienestar-areas/citas-medicas").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#add-form select[name=Area]").select2({
                        data: result.items,
                        dropdownParent: $("#addModal")
                    });

                    $("#edit-form select[name=Area]").select2({
                        data: result.items,
                        dropdownParent: $("#editModal")
                    });

                });
            },
            events: function () {
                $("#add-form select[name=Area]").on("change", function () {
                    $('#add-form select[name="DoctorId"]').prop("disabled", false);
                    $('#add-form select[name="DoctorId"]').empty();
                });

                $("#edit-form select[name=Area]").on("change", function () {
                    $('#edit-form select[name="DoctorId"]').empty();
                });
            }
        },
        users: {
            init: function () {
                $('#add-form select[name="DoctorId"]').select2({
                    allowClear: true,
                    placeholder: "Buscar..",
                    ajax: {
                        type: 'GET',
                        url: ("/usuarios/bienestar-rol/get").proto().parseURL(),
                        delay: 1000,
                        data: function (params) {
                            return {
                                searchValue: params.term,
                                page: params.page || 1,
                                roleId: $('#add-form select[name="Area"]').val()
                            };
                        },
                        minimumInputLength: 1
                    }
                });

                $('#edit-form select[name="DoctorId"]').select2({
                    allowClear: true,
                    placeholder: "Buscar..",
                    ajax: {
                        type: 'GET',
                        url: ("/usuarios/bienestar-rol/get").proto().parseURL(),
                        delay: 1000,
                        data: function (params) {
                            return {
                                searchValue: params.term,
                                page: params.page || 1,
                                roleId: $('#edit-form select[name="Area"]').val()
                            };
                        },
                        minimumInputLength: 1
                    }
                });
            }
        }
    };

    var datepicker = {
        init: function () {
            var date = new Date();
            date.setDate(date.getDate());
            $("#add-form input[name=StartTimeMedicalCare]").datetimepicker({
                format: _app.constants.formats.datetimepicker,
                showMeridian: true,
                startDate: date
            });

            $("#edit-form input[name=StartTimeMedicalCare]").datetimepicker({
                format: _app.constants.formats.datetimepicker,
                showMeridian: true,
                startDate: date
            });
        }
    };

    return {
        init: function () {
            datepicker.init();
            datatable.init();
            search.init();
            modal.init();
            select.init();
        }
    }
}();

$(function () {
    InitApp.init();
})