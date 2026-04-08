var ServiceTerm = function () {
    var serviceTermId = $("#ServiceTermId").val();

    var datatable = {
        serviceTermStudent: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/admin/tramite-beca-estudiante/get/${serviceTermId}`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    //{ data: "year" },
                    {
                        title: "Usuario",
                        data: "userName"
                    },
                    {
                        title: "Nombre Completo",
                        data: "fullName"
                    },
                    {
                        title: "Carrera",
                        data: "careerName"
                    },
                    {
                        title: "Estado",
                        data: "statusText"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {

                            var template = "";
                            template += "<button type='button' ";
                            template += "class='btn btn-info btn-detail ";
                            template += "m-btn btn-sm  m-btn--icon-only' ";
                            template += " data-object='" + data.proto().encode() + "'>";
                            template += "<i class='la la-eye'></i></button> ";
                            return template;
                        }
                    },
                    {
                        title: "Opciones de gestión",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            if (data.status == 1) {
                                //Edit
                                template += "<button type='button' ";
                                template += "class='btn btn-info btn-approve ";
                                template += "m-btn btn-sm  m-btn--icon-only' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<i class='la la-check'></i>Aprobar</button> ";

                                //Delete
                                template += "<button type='button' ";
                                template += "class='btn btn-danger btn-deny ";
                                template += "m-btn btn-sm  m-btn--icon-only' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<i class='la la-close'></i>Denegar</button> ";
                            }

                            else {
                                template += "-"
                            }
                            return template;
                        }
                    },

                    //{
                    //    data: null,
                    //    render: function (data, type, row, meta) {
                    //        return `<button type="buttom" data-id="${data.id}" class="btn btn-info btn-sm edit"> <i class="fa fa-edit"></i> </button>
                    //                <button type="button" data-id="${data.id}" class="btn btn-danger btn-sm delete"> <i class="fa fa-trash"></i> </button>
                    //                <a data-id="${data.id}" href="/admin/tramite-beca-estudiante/solicitudes/${data.id}"  class="btn btn-primary btn-sm detail"> <i class="fa fa-edit"></i> </a>`;

                    //    }
                    //}
                ]
            },
            reload: function () {
                if (this.object == null) {
                    this.init();
                } else {
                    this.object.ajax.reload();
                }
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {

                $("#data-table").on('click', '.btn-detail', function () {
                    var object = $(this).data("object").proto().decode();


                    modal.detail(object);
                    console.log(object)
                });

                $("#data-table").on('click', '.btn-approve', function () {
                    var id = $(this).data("id");

                    swal({
                        title: "¿Desea continuar?",
                        text: "Se está aprobando el registro",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: `/admin/tramite-beca-estudiante/cambiar-estado/${id}/${2}`.proto().parseURL(),
                                type: "POST",
                                success: function () {
                                    datatable.serviceTermStudent.reload();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function () {
                                    toastr.error("El registro presenta problemas", _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });

                });

                $("#data-table").on('click', '.btn-deny', function () {
                    var id = $(this).data("id");

                    swal({
                        title: "¿Desea continuar?",
                        text: "Se está denegando el registro",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: `/admin/tramite-beca-estudiante/cambiar-estado/${id}/${3}`.proto().parseURL(),
                                type: "POST",
                                success: function () {
                                    datatable.serviceTermStudent.reload();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function () {
                                    toastr.error("El registro presenta problemas", _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });
                });

                //$("#data-table").on('click', '.btn-delete', function () {
                //    var id = $(this).data("id");
                //    modal.delete(id);
                //});
            }
        },
        init: function () {
            this.serviceTermStudent.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.serviceTermStudent.reload();
            });
        }
    };

    var modal = {
        detail: function (object) {

            $("#detail-userName").val(object.userName);
            $("#detail-fullName").val(object.fullName);
            $("#detail-currentAcademicYear").val(object.currentAcademicYear);
            $("#detail-careerName").val(object.careerName);
            $("#detail-phoneNumber").val(object.phoneNumber);
            $("#detail-email").val(object.email);
            //$("#detail-teacher").val(object.teacher);
            //$("#detail-course").val(object.course);
            //$("#detail-class").val(`Clase dictada el ${object.classDate}`);
            //$("#detail-date").val(object.date);
            //$("#detail-status").val(status[object.status].title);
            //$("#detail-description").val(object.description);

            $("#detail_modal").modal("toggle");

        },
    };

    return {
        init: function () {
            datatable.init();
            search.init();
        },
        reloadTable: function () {
            datatable.serviceTermStudent.reload();
        }
    }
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

