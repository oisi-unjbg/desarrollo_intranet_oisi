var InitApp = function () {

    var weekId = $("#Id").val();
    var DaysTable = {
        datatable: null,
        dataTableId: "#days-datatable",
        options: getSimpleDataTableConfiguration({
            url: `/admin/horario-semanal/getdaystable/${$("#Id").val()}`.proto().parseURL(),
            data: function (data) {
                //data.search = $("#search").val();
            },
            pageLength: 10,
            orderable: [],
            objects: {},
            columns: [
                {
                    data: "formatedDayOfWeek",
                    title: "Día",
                },
                //{
                //    data: null,
                //    title: "Tipo",
                //    render: function (row) {
                //        return (row.type == 1 ? "Desayuno" : (row.type == 2 ? "Almuerzo" : "Cena"));
                //    }
                //},
                //{
                //    data: "menuPlate.name",
                //    title: "Menú"
                //},
                //{
                //    data: "formatedStartTime",
                //    title: "Hora Inicio"
                //},
                //{
                //    data: "formatedEndTime",
                //    title: "Hora Fin"
                //},
                {
                    data: null,
                    title: "Opciones",
                    sortable: false,
                    filterable: false,
                    render: function (row) {
                        return `<button data-id="${row.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" ><i class="la la-edit"></i></button> ` +
                            `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-management" ><span><i class="la la-eye"></i><span>Gestionar turnos</span></span></button> `+
                            `<button data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" ><i class="la la-trash"></i></button> `;
                    }
                },
            ]
        }),
        reload: function () {
            DaysTable.datatable.ajax.reload();
        },
        loadTable: function () {
            DaysTable.datatable = $(DaysTable.dataTableId).DataTable(DaysTable.options);
        },
        events: {
            onDelete: function () {
                $(DaysTable.dataTableId).on("click", '.btn-delete', function () {
                    var id = $(this).data("id");

                    swal({
                        title: _app.constants.swal.title.delete,
                        type: "warning",
                        showCancelButton: true,
                        showLoaderOnConfirm: true
                    })
                        .then(function (result) {
                            if (result.value) {
                                $.ajax({
                                    type: "POST",
                                    url: `/admin/horario-semanal/eliminar-dia/${id}`.proto().parseURL()
                                })
                                    .always(function (data, textStatus, jqXHR) {
                                        swal.close();
                                    })
                                    .done(function (data, textStatus, jqXHR) {
                                        //reload table
                                        DaysTable.reload();
                                        toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                                    })
                                    .fail(function (jqXHR, textStatus, errorThrown) {
                                        toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
                                    });
                            }
                        });
                });
            },
            onEdit: function () {
                $(DaysTable.dataTableId).on("click", '.btn-edit', function () {
                    var id = $(this).data("id");
                    $.ajax({
                        type: "GET",
                        url: `/admin/horario-semanal/obtener-datos/${id}`.proto().parseURL(),
                        success: function (data) {
                            $("#edit_day_form").find("input[name='Id']").val(data.id);
                            $("#edit_day_form").find("select[name='Day']").val(data.day).trigger('change');
                            
                        },
                        complete: function () {
                            $("#edit_day_modal").modal('show');
                        }
                    });                      
                   
                });
            },
            onManagement: function () {
                $(DaysTable.dataTableId).on("click", '.btn-management', function () {
                    var id = $(this).data("id");                    
                    window.location.href = `/admin/horario-semanal/gestion-de-turnos/${weekId}/${id}`.proto().parseURL();
                });
            },
            init: function () {
                this.onDelete();
                this.onEdit();
                this.onManagement();
            }
        },
        init: function () {
            this.loadTable();
            this.events.init();
            $("#search").doneTyping(function () {
                DaysTable.reload();
            });
        }
    };

    var datepicker = function () {
        $("input[name='StartTime']").timepicker({
            timeFormat: 'h:mm p',
            interval: 60,
            minTime: '7:00',
            maxTime: '20:00',
            defaultTime: '7',
            startTime: '10:00',
            dynamic: true,
            dropdown: true,
            scrollbar: true
        });
       $("input[name='EndTime']").timepicker({
            timeFormat: 'h:mm p',
            interval: 60,
            minTime: '7:00',
            maxTime: '20:00',
            defaultTime: '7',
            startTime: '10:00',
            dynamic: true,
            dropdown: true,
            scrollbar: true
        });
    };
    //var modal = {
    //    add: {
    //        object: $("#add_day_modal"),
    //        events: {
    //            initSelect2: function () {
    //                //$.ajax({
    //                //    url: (`/admin/horario-semanal/obtener-dias`).proto().parseURL()
    //                //}).done(function (data) {
    //                //    modal.add.object.find("input[name='Day']").select2({
    //                //        dropdownParent: modal.add.object,
    //                //        placeholder: "Seleccione un día",
    //                //        data: data.items
    //                //    });
    //                //});
    //                $.ajax({
    //                    url: (`/admin/horario-semanal/obtener-tipos`).proto().parseURL()
    //                }).done(function (data) {
    //                    modal.add.object.find("input[name='Type']").select2({
    //                        dropdownParent: modal.add.object,
    //                        placeholder: "Seleccione un Tipo",
    //                        data: data.items
    //                    });
    //                });
    //                $.ajax({
    //                    url: (`/admin/horario-semanal/obtener-menus`).proto().parseURL()
    //                }).done(function (data) {
    //                    modal.add.object.find("input[name='Menu']").select2({
    //                        dropdownParent: modal.add.object,
    //                        placeholder: "Seleccione un Menú",
    //                        data: data.items
    //                    });
    //                });
    //            },
    //            validate: function () {
    //                $("#add_day_form").validate({
    //                    rules: {
    //                        Day: {
    //                            required: true,
    //                            maxlength: 50
    //                        },
    //                        Menu: {
    //                            required: true,
    //                            maxlength: 50
    //                        },
    //                        Type: {
    //                            required: true,
    //                            maxlength: 50
    //                        },
    //                        StartTime: {
    //                            required: true,
    //                        },
    //                        EndTime: {
    //                            required: true,
    //                        }
    //                    },
    //                    submitHandler: function (formElement, e) {
    //                        modal.add.events.submit(formElement);
    //                    }
    //                });
    //            },
    //            submit: function (formElement) {
    //                var formData = new FormData($(formElement)[0]);
    //                modal.add.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

    //                $.ajax({
    //                    url: "/admin/horario-semanal/agregarDia",
    //                    type: "POST",
    //                    data: formData,
    //                    contentType: false,
    //                    processData: false
    //                })
    //                    .done(function (data) {
    //                        $('#add_day_modal').modal('hide');
    //                        swal({
    //                            type: "success",
    //                            title: "Completado",
    //                            text: "Día creado satisfactoriamente.",
    //                            confirmButtonText: "Aceptar"
    //                        });
    //                        DaysTable.reload();
    //                    })
    //                    .fail(function (e) {
    //                        swal({
    //                            type: "error",
    //                            title: "Error",
    //                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
    //                            confirmButtonText: "Aceptar",
    //                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
    //                        });
    //                    })
    //                    .always(function () {
    //                        modal.add.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
    //                    });
    //            },
    //            onHide: function () {
    //                modal.add.object.on('hidden.bs.modal', function (e) {
    //                    modal.add.events.initSelect2();
    //                    $("#add_day_form").trigger("reset");
    //                });                 
    //            },
    //            onShow: function () {
    //                    modal.add.events.initSelect2();
    //                $('#add_day_modal').on('shown.bs.modal', function (e) {
    //                    modal.add.object.find("input[name='StartTime']").timepicker({
    //                        timeFormat: 'h:mm p',
    //                        interval: 60,
    //                        minTime: '7:00',
    //                        maxTime: '20:00',
    //                        defaultTime: '7',
    //                        startTime: '10:00',
    //                        dynamic: true,
    //                        dropdown: true,
    //                        scrollbar: true
    //                    });
    //                    modal.add.object.find("input[name='EndTime']").timepicker({
    //                        timeFormat: 'h:mm p',
    //                        interval: 60,
    //                        minTime: '7:00',
    //                        maxTime: '20:00',
    //                        defaultTime: '7',
    //                        startTime: '10:00',
    //                        dynamic: true,
    //                        dropdown: true,
    //                        scrollbar: true
    //                    });
    //                })
    //            },
    //            init: function () {
    //                this.validate();
    //                this.onHide();
    //                this.onShow();
    //                //this.initSelect2();
    //                modal.add.object.find("input[name='WeekId']").val($("#Id").val());
    //            }
    //        },
    //        init: function () {
    //            this.events.init();
    //        }
    //    },
    //    edit: {
    //        object: $("#edit_day_modal"),
    //        events: {
    //            getData: function (id) {
    //                modal.edit.object.find("[name='Id']").val(id);
    //                $.ajax({
    //                    type: "get",
    //                    url: "/admin/horario-semanal/obtener-datos/" + id
    //                })
    //                    .done(function (data) {
    //                        modal.edit.object.find("input[name='Id']").val(data.id);
    //                        modal.edit.object.find("input[name='Day']").val(data.day).trigger('change');
    //                        modal.edit.object.find("input[name='Type']").val(data.type).trigger('change');
    //                        modal.edit.object.find("input[name='Menu']").val(data.menu).trigger('change');
    //                        modal.edit.object.find("input[name='StartTime']").val(data.startTime);
    //                        modal.edit.object.find("input[name='EndTime']").val(data.endTime);
    //                        modal.edit.events.initSelect2();
    //                        modal.edit.object.modal('toggle');
    //                    })
    //                    .fail(function (e) {
    //                        swal({
    //                            type: "error",
    //                            title: "Error",
    //                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
    //                            confirmButtonText: "Aceptar",
    //                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
    //                        });
    //                    })
    //            },
    //            initSelect2: function () {
    //                //$.ajax({
    //                //    url: (`/admin/horario-semanal/obtener-dias`).proto().parseURL()
    //                //}).done(function (data) {
    //                //    modal.edit.object.find("input[name='Day']").select2({
    //                //        dropdownParent: modal.edit.object,
    //                //        placeholder: "Seleccione un día",
    //                //        data: data.items
    //                //    });
    //                //});
    //                $.ajax({
    //                    url: (`/admin/horario-semanal/obtener-tipos`).proto().parseURL()
    //                }).done(function (data) {
    //                    modal.edit.object.find("input[name='Type']").select2({
    //                        dropdownParent: modal.edit.object,
    //                        placeholder: "Seleccione un Tipo",
    //                        data: data.items
    //                    });
    //                });
    //                $.ajax({
    //                    url: (`/admin/horario-semanal/obtener-menus`).proto().parseURL()
    //                }).done(function (data) {
    //                    modal.edit.object.find("input[name='Menu']").select2({
    //                        dropdownParent: modal.edit.object,
    //                        placeholder: "Seleccione un Menú",
    //                        data: data.items
    //                    });
    //                });
    //            },
    //            validate: function () {
    //                $("#edit_day_form").validate({
    //                    rules: {
    //                        Day: {
    //                            required: true,
    //                            maxlength: 50
    //                        },
    //                        Menu: {
    //                            required: true,
    //                            maxlength: 50
    //                        },
    //                        Type: {
    //                            required: true,
    //                            maxlength: 50
    //                        },
    //                        StartTime: {
    //                            required: true,
    //                        },
    //                        EndTime: {
    //                            required: true,
    //                        }
    //                    },
    //                    submitHandler: function (formElement, e) {
    //                        modal.edit.events.submit(formElement);
    //                    }
    //                });
    //            },
    //            submit: function (formElement) {
    //                var formData = new FormData($(formElement)[0]);
    //                modal.edit.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

    //                $.ajax({
    //                    url: "/admin/horario-semanal/editarDia",
    //                    type: "POST",
    //                    data: formData,
    //                    contentType: false,
    //                    processData: false
    //                })
    //                    .done(function (data) {
    //                        $('#edit_day_modal').modal('hide');
    //                        swal({
    //                            type: "success",
    //                            title: "Completado",
    //                            text: "Día creado satisfactoriamente.",
    //                            confirmButtonText: "Aceptar"
    //                        });
    //                        DaysTable.reload();
    //                    })
    //                    .fail(function (e) {
    //                        swal({
    //                            type: "error",
    //                            title: "Error",
    //                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
    //                            confirmButtonText: "Aceptar",
    //                            text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
    //                        });
    //                    })
    //                    .always(function () {
    //                        modal.edit.object.find("button[type='submit']").removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
    //                    });

    //            },
    //            onHide: function () {
    //                modal.edit.object.on('hidden.bs.modal', function (e) {
    //                    modal.edit.events.initSelect2();
    //                    $("#edit_day_form").trigger("reset");
    //                });
    //            },
    //            onShow: function () {
    //                $('#edit_day_modal').on('shown.bs.modal', function (e) {
    //                    modal.edit.object.find("input[name='StartTime']").timepicker({
    //                        timeFormat: 'h:mm p',
    //                        interval: 60,
    //                        minTime: '7:00',
    //                        maxTime: '20:00',
    //                        defaultTime: '7',
    //                        startTime: '10:00',
    //                        dynamic: true,
    //                        dropdown: true,
    //                        scrollbar: true
    //                    });
    //                    modal.edit.object.find("input[name='EndTime']").timepicker({
    //                        timeFormat: 'h:mm p',
    //                        interval: 60,
    //                        minTime: '7:00',
    //                        maxTime: '20:00',
    //                        defaultTime: '7',
    //                        startTime: '10:00',
    //                        dynamic: true,
    //                        dropdown: true,
    //                        scrollbar: true
    //                    });
    //                })
    //            },
    //            init: function () {
    //                this.validate();
    //                this.onHide();
    //                this.onShow();
    //                //this.initSelect2();
    //                modal.edit.object.find("input[name='WeekId']").val($("#Id").val());
    //            }
    //        },
    //        init: function () {
    //            this.events.init();
    //        }
    //    },
    //    init: function () {
    //        this.add.init();
    //        this.edit.init();
    //    }
    //};
    var modal = {
        add: function () {
            $("#add-days").on('click', function () {
                $("#add_day_modal").modal('show');
            });
        }    
    };


    var validate = function () {
        //Modal to add
        $("#add_day_form").validate({
            submitHandler: function (form) {
                var buttonSubmit = $(form).find(':submit');
                buttonSubmit.addLoader();
                var vals = $(form).serializeArray();
                vals.push({ name: 'WeekId', value: weekId });
                $.ajax({
                    type: "POST",
                    url: `/admin/horario-semanal/agregarDia`.proto().parseURL(),
                    data: $.param(vals),
                    success: function () {
                        $("#add_day_modal").modal('hide');
                        //$(form).reset();
                        DaysTable.reload();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function (err) {
                        toastr.error(err.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        buttonSubmit.removeLoader();
                    }
                });                
            }
        });

        $("#edit_day_form").validate({
            submitHandler: function (form) {
                var buttonSubmit = $(form).find(':submit');
                buttonSubmit.addLoader();
                var vals = $(form).serializeArray();
                vals.push({ name: 'WeekId', value: weekId });
                $.ajax({
                    type: "POST",
                    url: `/admin/horario-semanal/editarDia`.proto().parseURL(),
                    data: $.param(vals),
                    //data: $(form).serialize(),
                    success: function () {
                        $("#edit_day_modal").modal('hide');
                        //$(form).reset();
                        DaysTable.reload();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function (err) {
                        toastr.error(err.responseText, _app.constants.toastr.title.error);
                    },
                    complete: function () {
                        buttonSubmit.removeLoader();
                    }
                });
            }
        });
    };


    var Dates_Form = {
        submit: function (formElement) {
            var formData = new FormData($(formElement)[0]);
            $.ajax({
                url: "/admin/horario-semanal/guardar-fechas",
                type: "POST",
                data: formData,
                contentType: false,
                processData: false
            })
                .done(function (data) {
                    swal({
                        type: "success",
                        title: "Completado",
                        text: "Fechas editadas satisfactoriamente.",
                        confirmButtonText: "Aceptar"
                    });
                })
                .fail(function (e) {
                    swal({
                        type: "error",
                        title: "Error",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        confirmButtonText: "Aceptar",
                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                    });
                })
                .always(function () {
                });
        },
        init: function () {
            $("#StartDate").datepicker({
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });
            $("#EndDate").datepicker({
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });
            $("#dates-form").validate({
                rules: {
                    StartDate: {
                        required: true,
                    },
                    EndDate: {
                        required: true,
                    },
                    Description: {
                        required: true,
                        maxlength: 100
                    }
                },
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    Dates_Form.submit(formElement);
                }
            });
        }
    };
    return {
        init: function () {
            DaysTable.init();
            Dates_Form.init();
            modal.add();
            validate();
            datepicker();
        }
    };
}();


$(function () {
    InitApp.init();
});