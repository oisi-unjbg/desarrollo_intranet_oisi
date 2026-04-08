var Student = function () {

    var listStudents = 0;
    var listRestStudents = 0;

    var datatable = {
        student: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/reporte/historico-asistencia/get/datatable`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                columns: [

                    {
                        title: "Nombre Completo",
                        data: "userFullName"
                    },
                    {
                        title: "Carrera",
                        data: "careerName"
                    },

                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
        },
        init: function () {
            this.student.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.student.reload();
            });
        }
    };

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


    return {
        init: function () {
            datatable.init();
            search.init();
            datepicker();
        }
    };
}();

$(function () {
    Student.init();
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

