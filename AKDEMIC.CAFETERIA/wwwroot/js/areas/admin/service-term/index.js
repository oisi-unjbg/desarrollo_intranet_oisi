var ServiceTerm = function () {

    var listStudents = 0;
    var listRestStudents = 0;

    var datatable = {
        serviceTerm: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/admin/periodo-atencion/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                columns: [
                    {
                        title: "Fecha de inicio",
                        data: "dateBegin"
                    },
                    {
                        title: "Fecha de finalización",
                        data: "dateEnd"
                    },
                    {
                        title: "Estado",
                        data: null,
                        render: function (data) {
                            var template = "";
                            //Edit
                            if (data.status == 1) {
                                template = `<span class="m-badge m-badge--danger m-badge--wide">${data.statusText}</span>`;
                            }
                            else if (data.status == 2) {
                                template = `<span class="m-badge m-badge--success m-badge--wide">${data.statusText}</span>`;
                            }
                            else if (data.status == 3) {
                                template = `<span class="m-badge m-badge--primary m-badge--wide">${data.statusText}</span>`;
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



                            if (data.exist == true) {
                                //Generate Rest
                                template += `<button id="btnGenerateRest" type="button" `;
                                template += "class='btn btn-primary ";
                                template += "m-btn btn-sm m-btn--icon btn-generaterest' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<span><i class='la la-edit'></i><span>Generar</span></span></button>";

                            } else if (data.exist == false) {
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
                                template += "<i class='la la-trash'></i></button> ";

                                //Generate
                                template += `<button id="btnGenerate" type="button" `;
                                template += "class='btn btn-primary ";
                                template += "m-btn btn-sm m-btn--icon btn-generate' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<span><i class='la la-edit'></i><span>Generar</span></span></button>";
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

                $("#data-table").on('click', '.btn-generate', function () {
                    var id = $(this).data("id");

                    modal.generate(id);

                });

                $("#data-table").on('click', '.btn-generaterest', function () {
                    var id = $(this).data("id");

                    modal.generaterest(id);

                });
            }
        },
        init: function () {
            this.serviceTerm.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.serviceTerm.reload();
            });
        }
    };

    var getTerm = {
        init: function () {
            $.ajax({
                url: `/admin/periodo-atencion/get/term`.proto().parseURL(),
                type: "GET",
                success: function (data) {
                    $("#service-term-form-add input[name='ActiveTerm']").val(data.name);   
                    $("#service-term-form-add input[name='TermId']").val(data.id);
                }
            });
        }
    }

    var countStudents = {
        init: function () {
            $.ajax({
                url: `/admin/periodo-atencion/get/quantity-students`.proto().parseURL(),
                type: "GET",
                success: function (data) {
                    listStudents = data;
                }
            });
        }
    }

    var countRestStudents = {
        init: function () {
            $.ajax({
                url: `/admin/periodo-atencion/get/quantity-rest-students`.proto().parseURL(),
                type: "GET",
                success: function (data) {
                    listRestStudents = data;
                }
            });
        }
    }

    var datepicker = function () {

        $("#service-term-form-add input[name=DateBegin]").datepicker({
            clearBtn: true,
            orientation: "bottom",
            format: _app.constants.formats.datepicker
        });

        $("#service-term-form-edit input[name=DateBegin]").datepicker({
            clearBtn: true,
            orientation: "bottom",
            format: _app.constants.formats.datepicker
        });

        $("#service-term-form-add input[name=DateEnd]").datepicker({
            clearBtn: true,
            orientation: "bottom",
            format: _app.constants.formats.datepicker
        });

        $("#service-term-form-edit input[name=DateEnd]").datepicker({
            clearBtn: true,
            orientation: "bottom",
            format: _app.constants.formats.datepicker
        });



        $("#service-term-form-add input[name='BreakfastBegin']").timepicker({
            timeFormat: 'h:mm p',
            interval: 30,
            minTime: '07:00:00',
            maxTime: '23:59:00',
            dropdown: true,
            scrollbar: true
        });

        $("#service-term-form-add input[name='BreakfastEnd']").timepicker({
            timeFormat: 'h:mm p',
            interval: 30,
            minTime: '07:00:00',
            maxTime: '23:59:00',
            dropdown: true,
            scrollbar: true
        });

        $("#service-term-form-add input[name='LunchBegin']").timepicker({
            timeFormat: 'h:mm p',
            interval: 30,
            minTime: '07:00:00',
            maxTime: '23:59:00',
            dropdown: true,
            scrollbar: true
        });

        $("#service-term-form-add input[name='LunchEnd']").timepicker({
            timeFormat: 'h:mm p',
            interval: 30,
            minTime: '07:00:00',
            maxTime: '23:59:00',
            dropdown: true,
            scrollbar: true
        });

        $("#service-term-form-add input[name='DinnerBegin']").timepicker({
            timeFormat: 'h:mm p',
            interval: 30,
            minTime: '07:00:00',
            maxTime: '23:59:00',
            dropdown: true,
            scrollbar: true
        });

        $("#service-term-form-add input[name='DinnerEnd']").timepicker({
            timeFormat: 'h:mm p',
            interval: 30,
            minTime: '07:00:00',
            maxTime: '23:59:00',
            dropdown: true,
            scrollbar: true
        });



        $("#service-term-form-edit input[name='BreakfastBegin']").timepicker({
            timeFormat: 'h:mm p',
            interval: 30,
            minTime: '07:00:00',
            maxTime: '23:59:00',
            dropdown: true,
            scrollbar: true
        });

        $("#service-term-form-edit input[name='BreakfastEnd']").timepicker({
            timeFormat: 'h:mm p',
            interval: 30,
            minTime: '07:00:00',
            maxTime: '23:59:00',
            dropdown: true,
            scrollbar: true
        });

        $("#service-term-form-edit input[name='LunchBegin']").timepicker({
            timeFormat: 'h:mm p',
            interval: 30,
            minTime: '07:00:00',
            maxTime: '23:59:00',
            dropdown: true,
            scrollbar: true
        });

        $("#service-term-form-edit input[name='LunchEnd']").timepicker({
            timeFormat: 'h:mm p',
            interval: 30,
            minTime: '07:00:00',
            maxTime: '23:59:00',
            dropdown: true,
            scrollbar: true
        });

        $("#service-term-form-edit input[name='DinnerBegin']").timepicker({
            timeFormat: 'h:mm p',
            interval: 30,
            minTime: '07:00:00',
            maxTime: '23:59:00',
            dropdown: true,
            scrollbar: true
        });

        $("#service-term-form-edit input[name='DinnerEnd']").timepicker({
            timeFormat: 'h:mm p',
            interval: 30,
            minTime: '07:00:00',
            maxTime: '23:59:00',
            dropdown: true,
            scrollbar: true
        });
    }

    var switchInput = {
        init: function () {
            this.isBreakfast.init();
            this.isLunch.init();
            this.isDinner.init();
        },
        isBreakfast: {
            init: function () {
                $(".switch_hasBreakfast").bootstrapSwitch({
                    onText: "Sí",
                    offText: "No",
                    onColor: "success",
                    offColor: "danger"
                });
            }
        },
        isLunch: {
            init: function () {
                $(".switch_hasLunch").bootstrapSwitch({
                    onText: "Sí",
                    offText: "No",
                    onColor: "success",
                    offColor: "danger"
                });
            }
        },
        isDinner: {
            init: function () {
                $(".switch_hasDinner").bootstrapSwitch({
                    onText: "Sí",
                    offText: "No",
                    onColor: "success",
                    offColor: "danger"
                });
            }
        }
    };

    var modal = {
        create: {
            object: $("#service-term-form-add").validate({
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
                        datatable.serviceTerm.reload();
                        modal.create.clear();

                    }).fail(function (error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        $("#btnSave").removeLoader();

                    }).always(function () {
                        
                    });
                }
            }),
            clear: function () {
                $("#btnSave").removeLoader();
                modal.create.object.resetForm();
                getTerm.init();
            },
            events: function () {
                $("#service_term_modal_add").on("hidden.bs.modal", function () {
                    modal.create.clear();

                });
            }
        },
        edit: {
            object: $("#service-term-form-edit").validate({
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

                        datatable.serviceTerm.reload();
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
                    url: `/admin/periodo-atencion/get/${id}`.proto().parseURL(),
                    type: "GET"
                }).done(function (result) {

                    $("#service-term-form-edit input[name=Id]").val(result.id);
                    $("#service-term-form-edit input[name=TermId]").val(result.termId);
                    $("#service-term-form-edit input[name=ActiveTerm]").val(result.termName);
                    $("#service-term-form-edit input[name=DateBegin]").val(result.dateBegin);
                    $("#service-term-form-edit input[name=DateEnd]").val(result.dateEnd);
                    $("#service-term-form-edit input[name=DaysPerWeek]").val(result.daysPerWeek);

                    $("#service-term-form-edit input[name=HasBreakfast]").prop("checked", result.hasBreakfast).trigger("change");
                    $("#service-term-form-edit input[name=BreakfastBegin]").val(result.breakfastBegin);
                    $("#service-term-form-edit input[name=BreakfastEnd]").val(result.breakfastEnd);

                    $("#service-term-form-edit input[name=HasLunch]").prop("checked", result.hasLunch).trigger("change");
                    $("#service-term-form-edit input[name=LunchBegin]").val(result.lunchBegin);
                    $("#service-term-form-edit input[name=LunchEnd]").val(result.lunchEnd);

                    $("#service-term-form-edit input[name=HasDinner]").prop("checked", result.hasDinner).trigger("change");
                    $("#service-term-form-edit input[name=DinnerBegin]").val(result.dinnerBegin);
                    $("#service-term-form-edit input[name=DinnerEnd]").val(result.dinnerEnd);

                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                    else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#add_form_msg").removeClass("m--hide").show();
                }).always(function () {

                });
            },
            show: function (id) {
                $("#btnEdit").removeLoader();
                modal.edit.load(id);
                $("#service_term_modal_edit").modal("toggle");
            },
            clear: function () {
                modal.edit.object.resetForm();
            },
        },
        delete: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "La tabla será eliminada.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarla",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: (`/admin/periodo-atencion/${id}/remove/post`).proto().parseURL(),
                            type: "POST",
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "La tabla ha sido eliminada con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.serviceTerm.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "La tabla presenta información relacionada"
                                });
                            }
                        });
                    });
                },
                allowOutsideClick: () => !swal.isLoading()
            });
        },

        generate: function (id) {
            swal({
                title: "Generacion de turnos",
                text: "Se generarán los turnos de comedor a los estudiantes aceptados por bienestar. Los turnos podrán ser generados nuevamente hasta que acabe el periodo de comedor",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Generar",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: (`/admin/periodo-atencion/generate-schedule/${id}/post`).proto().parseURL(),
                            type: "POST",
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Turnos con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.serviceTerm.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "Ocurrió un errror"
                                });
                            }
                        });
                    });
                },
                allowOutsideClick: () => !swal.isLoading()
            });
        },

        generaterest: function (id) {
            swal({
                title: "Generacion de turnos",
                text: `Se generarán los turnos de comedor a ${listRestStudents} estudiantes aceptados por bienestar`,
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Generar",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: (`/admin/periodo-atencion/generate-schedule/${id}/post`).proto().parseURL(),
                            type: "POST",
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Turnos con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.serviceTerm.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "Ocurrió un errror"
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

    return {
        init: function () {
            datatable.init();
            search.init();
            datepicker();
            getTerm.init();
            switchInput.init();
            modal.init();
            countStudents.init();
            countRestStudents.init();
        }
    };
}();

$(function () {
    ServiceTerm.init();
});



//var EquipmentTable = function () {
//    var datatable;

//    var formRequestValidation = $("#equipment-form").validate();

//    var options = {
//        search: {
//            input: $('#search')
//        },
//        data: {
//            type: 'remote',
//            source: {
//                read: {
//                    method: 'GET',
//                    url: (('/admin/service-term/get/')).proto().parseURL(),
//                },
//            },
//            pageSize: 10,
//            saveState: {
//                cookie: true,
//                webstorage: true
//            }
//        },
//        columns: [
//            {
//                field: 'year',
//                title: 'Año',
//                width: 120
//            },
//            {
//                field: 'description',
//                title: 'Descripción',
//                width: 200
//            },
//            {
//                field: 'dateBegin',
//                title: 'Fecha de Inicio',
//                width: 70
//            },
//            {
//                field: 'dateEnd',
//                title: 'Fecha de Fin',
//                width: 70
//            },
//            {
//                field: 'options',
//                title: 'Opciones',
//                width: 200,
//                sortable: false,
//                filterable: false,
//                template: function (row) {
//                    return '<button data-id="' + row.id + '" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title="Editar"><span><i class="la la-pencil"></i><span>Editar</span></span></button> <button data-id="' + row.id + '" class="btn btn-danger btn-sm m-btn m-btn--icon btn-eliminar" title="Eliminar"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>'

//                }
//            }
//        ]
//    };

//    var events = {
//        init: function () {
//            datatable.on("click",
//                ".btn-edit",
//                function () {
//                    var id = $(this).data("id");
//                    modal.edit(id);
//                });

//            datatable.on("click",
//                ".btn-eliminar",
//                function () {
//                    var id = $(this).data("id");
//                    modal.remove(id);
//                });

//            $(".btn-add").on("click",
//                function () {
//                    modal.add();
//                });
//        }
//    };

//    var modal = {
//        add: function () {
//            $("#equipment_modal").modal("toggle");

//            $("#equipment-form").find("input").prop("disabled", false);
//            $("#equipment-form").find("select").prop("disabled", false);

//            $("#equipment_modal").one("hidden.bs.modal",
//                function (e) {
//                    modal.reset();
//                });
//        },
//        edit: function (id) {
//            $("#equipment_modal").modal("toggle");

//            $("#equipment_modal").one("shown.bs.modal",
//                function (e) {

//                    $("#equipment-form").find("input").prop("disabled", true);
//                    $("#equipment-form").find("select").prop("disabled", true);

//                    mApp.block("#equipment_modal .modal-content", { type: "loader", message: "Cargando..." });

//                    $.ajax({
//                        url: (`/admin/equipos/get/${id}`).proto().parseURL()
//                    }).done(function (result) {

//                        var formElements = $("#equipment-form").get(0).elements;
//                        formElements["Id"].value = id;

//                        $("#equipment-form").find("input").prop("disabled", false);

//                        formElements["Name"].value = result.name;
//                        formElements["Brand"].value = result.brand;
//                        formElements["Serie"].value = result.serie;
//                        formElements["HeritageCode"].value = result.heritage;

//                        mApp.unblock("#equipment_modal .modal-content");
//                    });
//                });
//            $("#equipment_modal").one("hidden.bs.modal",
//                function (e) {
//                    modal.reset();
//                });
//        },
//        remove: function (id) {
//            swal({
//                title: "¿Está seguro?",
//                text: "El equipo será eliminado",
//                type: "warning",
//                showCancelButton: true,
//                confirmButtonText: "Si, eliminar",
//                cancelButtonText: "Cancelar",
//                showLoaderOnConfirm: true,
//                allowOutsideClick: () => !swal.isLoading(),
//                preConfirm: () => {
//                    return new Promise((resolve) => {
//                        $.ajax({
//                            url: `${location.pathname}/${id}/remove/post`
//                                .proto().parseURL(),
//                            type: "POST",
//                            success: function (result) {
//                                swal({
//                                    type: "success",
//                                    title: "Completado",
//                                    text: "El equipo fue eliminado.",
//                                    confirmButtonText: "Excelente"
//                                });
//                                datatable.reload();
//                            },
//                            error: function (errormessage) {
//                                swal({
//                                    type: "error",
//                                    title: "Error",
//                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
//                                    confirmButtonText: "Entendido",
//                                    text: errormessage.responseText
//                                });
//                            }
//                        });
//                    });
//                }
//            });
//        },
//        reset: function () {
//            $("#equipment_form_msg").addClass("m--hide").hide();
//            formRequestValidation.resetForm();
//        },
//        begin: function () {
//            $("#equipment_modal input").attr("disabled", true);
//            $("#equipment_modal select").attr("disabled", true);
//            $("#btnSave").addLoader();
//        },
//        complete: function () {
//            $("#equipment_modal input").attr("disabled", false);
//            $("#equipment_modal select").attr("disabled", false);
//            $("#btnSave").removeLoader();
//        },
//        success: function (e) {
//            $('#equipment_modal').modal("toggle");
//            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
//            datatable.reload();
//        },
//        failure: function (e) {
//            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
//            if (e.responseText != null) $("#equipment_form_msg_txt").html(e.responseText);
//            else $("#equipment_form_msg_txt").html(_app.constants.ajax.message.error);
//            $("#equipment_form_msg").removeClass("m--hide").show();
//        }
//    };

//    return {
//        init: function () {
//            datatable = $(".m-datatable").mDatatable(options);
//            events.init();
//        },
//        submit: {
//            begin: function () {
//                modal.begin();
//            },
//            complete: function () {
//                modal.complete();
//            },
//            success: function (e) {
//                modal.success(e);
//            },
//            failure: function (e) {
//                modal.failure(e);
//            }
//        }
//    };
//}();

//$(function () {
//    EquipmentTable.init();
//});

