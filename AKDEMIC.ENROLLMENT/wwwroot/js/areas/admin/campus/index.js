var InitApp = function () {

    var isInEdit = false;

    var datatable = {
        campus: {
            object: null,
            options: {
                serverSide: false,
                ajax: {
                    url: "/admin/campus/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();

                        //for (var i = 0; i < data.columns.length; i++) {
                        //    delete data.columns[i].name;
                        //    delete data.columns[i].search;
                        //}
                    }
                },
                columns: [
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "department",
                        title: "Departamento"
                    },
                    {
                        data: "province",
                        title: "Provincia"
                    },
                    {
                        data: "district",
                        title: "Distrito"
                    },
                    {
                        data: "address",
                        title: "Dirección"
                    },
                    {
                        data: null,
                        title: "Principal",
                        render: function (data) {
                            return data.isPrincipal ? "Sí" : "No";
                        }
                    },
                    {
                        data: null,
                        title: "Vigencia",
                        render: function (data) {
                            return data.isValid ? "Sí" : "No";
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        width: 180,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            template += `<button class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" data-id="${data.id}"><span><i class="la la-edit"></i><span> Editar</span></span></button> `;
                            template += `<button class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" data-object="${data.proto().encode()}"><span><i class="la la-trash"></i><span> Eliminar</span></span></button>`;
                            return template;
                        }
                    },
                    {
                        data: null,
                        title: "Pabellones",
                        width: "110px",
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            template += `<button class=\"btn btn-brand btn-sm m-btn m-btn--icon btn-detail\" data-object=\"${data.proto().encode()}\"><span><i class="la la-building"></i><span> Pabellones</span></span></button> `;
                            return template;
                        }
                    },
                    {
                        data: null,
                        title: "Escuelas",
                        width: "95px",
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            template += `<button class=\"btn btn-primary btn-sm m-btn m-btn--icon btn-careers\" data-object=\"${data.proto().encode()}\"><span><i class="la la-building"></i><span> Escuelas</span></span></button> `;
                            return template;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'excelHtml5',
                        title: 'Reporte de Sedes',
                        exportOptions: {
                            columns: [0, 1, 2, 3, 4, 5, 6, 7]
                        }
                    },
                    {
                        extend: 'pdfHtml5',
                        orientation: 'landscape',
                        title: 'Reporte de Sedes',
                        exportOptions: {
                            columns: [0, 1, 2, 3, 4, 5, 6, 7]
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#campus-datatable").DataTable(this.options);

                this.object.on("click", ".btn-edit", function () {
                    var id = $(this).data("id");
                    window.open(`/admin/campus/editar/${id}`, "_self");
                });

                this.object.on("click", ".btn-delete", function () {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    swal({
                        title: "¿Está seguro?",
                        text: `La sede ${object.name} será eliminada permanentemente`,
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarla",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: "/admin/campus/eliminar/post".proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: object.id
                                    },
                                    success: function (result) {
                                        datatable.campus.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: `La sede ${object.name} ha sido eliminada con éxito`,
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function (errormessage) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "Ocurrió un error al intentar eliminar la sede"
                                        });
                                    }
                                });
                            });
                        }
                    });
                });

                this.object.on("click", ".btn-detail", function () {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    form.load.buildings(object);
                });

                this.object.on("click", ".btn-careers", function () {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    form.load.careers(object);
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        buildings: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/campus/pabellones/get`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.campus = $("#Building_CampusId").val();
                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            template += `<button class=\"btn btn-info btn-sm m-btn m-btn--icon btn-edit\" data-object=\"${data.proto().encode()}\"><span><i class="la la-edit"></i><span> Editar</span></span></button> `;
                            template += `<button class=\"btn btn-danger btn-sm m-btn m-btn--icon btn-delete\" data-object=\"${data.proto().encode()}\"><i class="la la-trash"></i></button>`;
                            return template;
                        }
                    }
                ]
            },
            init: function () {
                if (this.object !== null && this.object !== undefined) {
                    this.object.ajax.reload();
                }
                else {
                    this.object = $("#buildings-datatable").DataTable(this.options);

                    this.object.on("click", ".btn-edit", function () {
                        var object = $(this).data("object");
                        object = object.proto().decode();
                        var formElements = $("#building-form").get(0).elements;
                        formElements["Building_Id"].value = object.id;
                        formElements["Building_Name"].value = object.name;
                        form.change.buildings.toEdit();
                        datatable.buildings.select($(this).get(0));
                    });

                    this.object.on("click", ".btn-delete", function () {
                        var object = $(this).data("object");
                        object = object.proto().decode();
                        swal({
                            title: "¿Está seguro?",
                            text: `El pabellón ${object.name} será eliminado permanentemente`,
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Sí, eliminarla",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise((resolve) => {
                                    $.ajax({
                                        url: `/admin/campus/${$("#Building_CampusId").val()}/pabellones/eliminar/post`.proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            id: object.id
                                        },
                                        success: function (result) {
                                            datatable.buildings.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: `El pabellón ${object.name} ha sido eliminado con éxito`,
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function (errormessage) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Entendido",
                                                text: "Ocurrió un error al intentar eliminar el pabellón"
                                            });
                                        }
                                    });
                                });
                            }
                        });
                    });
                }
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        careers: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/campus/carreras/get`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.campus = $("#Career_CampusId").val();
                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            template += `<button class=\"btn btn-danger btn-sm m-btn m-btn--icon btn-delete\" data-object=\"${data.proto().encode()}\"><i class="la la-trash"></i></button>`;
                            return template;
                        }
                    }
                ]
            },
            init: function () {
                if (this.object !== null && this.object !== undefined) {
                    this.object.ajax.reload();
                }
                else {
                    this.object = $("#careers-datatable").DataTable(this.options);

                    this.object.on("click", ".btn-delete", function () {
                        var object = $(this).data("object");
                        object = object.proto().decode();
                        swal({
                            title: "¿Está seguro?",
                            text: `La escuela ${object.name} será removida de la sede`,
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Sí, removerla",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise((resolve) => {
                                    $.ajax({
                                        url: `/admin/campus/${$("#Career_CampusId").val()}/carreras/eliminar/post`.proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            CareerId: object.id
                                        },
                                        success: function (result) {
                                            datatable.careers.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: `La escuela ${object.name} ha sido removida con éxito`,
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function (errormessage) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Entendido",
                                                text: "Ocurrió un error al intentar eliminar la escuela"
                                            });
                                        }
                                    });
                                });
                            }
                        });
                    });
                }
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        init: function () {
            datatable.campus.init();
        }
    };

    var form = {
        submit: {
            edit: function (form) {
                $("#campus-edit-form .btn-submit").addLoader();
                $("#campus-edit-form input").attr("disabled", true);
                var formElements = $(form).get(0).elements;
                $.ajax({
                    type: "POST",
                    data: {
                        Edit: {
                            Id: formElements["Edit_Id"].value,
                            Name: formElements["Edit_Name"].value,
                            Code: formElements["Edit_Code"].value,
                            Address: formElements["Edit_Address"].value,
                            DistrictId: formElements["Edit_DistrictId"].value,
                            IsPrincipal: formElements["Edit_IsPrincipal"].value,
                            IsValid: formElements["Edit_IsValid"].value,
                        }
                    },
                    url: "/admin/campus/editar/post".proto().parseURL()
                })
                    .always(function () {
                        $("#campus-edit-form .btn-submit").removeLoader();
                        $("#campus-edit-form input").attr("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        $("#campus-edit-modal").modal("hide");
                        datatable.campus.reload();
                    })
                    .fail(function (jqXHR, textStatus, e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#campus_edit_msg_txt").html(e.responseText);
                        else $("#campus_edit_msg_txt").html(_app.constants.ajax.message.error);
                        $("#campus_edit_msg").removeClass("m--hide").show();
                    });
            },
            building: {
                create: function (form) {
                    $("#building-form .btn-submit").addLoader();
                    $("#building-form input").attr("disabled", true);
                    var formElements = $(form).get(0).elements;
                    $.ajax({
                        data: {
                            Add: {
                                Name: formElements["Building_Name"].value,
                                CampusId: formElements["Building_CampusId"].value
                            }
                        },
                        type: "POST",
                        url: `/admin/campus/${formElements["Building_CampusId"].value}/pabellones/crear/post`.proto().parseURL()
                    })
                        .always(function () {
                            $("#building-form .btn-submit").removeLoader();
                            $("#building-form input").attr("disabled", false);
                        })
                        .done(function () {
                            var campusId = $("#Building_CampusId").val();
                            buildingForm.resetForm();
                            $("#Building_CampusId").val(campusId);
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            datatable.buildings.reload();
                        })
                        .fail(function (jqXhr, textStatus, e) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            if (e.responseText != null) $("#building_msg_txt").html(e.responseText);
                            else $("#building_msg_txt").html(_app.constants.ajax.message.error);
                            $("#building_msg").removeClass("m--hide").show();
                        });
                },
                edit: function (objForm) {
                    $("#building-form .btn-submit").addLoader();
                    $("#building-form input").attr("disabled", true);
                    var formElements = $(objForm).get(0).elements;
                    $.ajax({
                        data: {
                            Edit: {
                                Id: formElements["Building_Id"].value,
                                Name: formElements["Building_Name"].value,
                                CampusId: formElements["Building_CampusId"].value
                            }
                        },
                        type: "POST",
                        url: `/admin/campus/${formElements["Building_CampusId"].value}/pabellones/editar/post`.proto().parseURL()
                    })
                        .always(function () {
                            $("#building-form .btn-submit").removeLoader();
                            $("#building-form input").attr("disabled", false);
                        })
                        .done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            datatable.buildings.reload();
                            form.change.buildings.toCreate();
                        })
                        .fail(function (jqXhr, textStatus, e) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            if (e.responseText != null) $("#building_msg_txt").html(e.responseText);
                            else $("#building_msg_txt").html(_app.constants.ajax.message.error);
                            $("#building_msg").removeClass("m--hide").show();
                        });
                }
            },
            career: {
                create: function (form) {
                    $("#career-form .btn-submit").addLoader();
                    $("#career-form input").attr("disabled", true);
                    var formElements = $(form).get(0).elements;
                    $.ajax({
                        data: {
                            CareerId: formElements["CareerId"].value,
                            CampusId: formElements["Career_CampusId"].value
                        },
                        type: "POST",
                        url: `/admin/campus/${formElements["Career_CampusId"].value}/carreras/crear/post`.proto().parseURL()
                    })
                        .always(function () {
                            $("#career-form .btn-submit").removeLoader();
                            $("#career-form input").attr("disabled", false);
                        })
                        .done(function () {
                            var campusId = $("#Career_CampusId").val();
                            careerForm.resetForm();
                            $("#Career_CampusId").val(campusId);
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            datatable.careers.reload();
                        })
                        .fail(function (e) {
                            if (e.responseText !== null) toastr.error(e.responseText, _app.constants.toastr.title.error);
                            else toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        });
                }
            }
        },
        load: {
            buildings: function (campus) {
                var formElements = $("#building-form").get(0).elements;
                formElements["Building_CampusId"].value = campus.id;
                $("#campus-buildings-modal #modal-title").text(`Pabellones | ${campus.name}`);
                $("#campus-buildings-modal").modal("show");
                $("#btnCancelEdit").hide();
                $("#campus-buildings-modal").one("shown.bs.modal", function () {
                    datatable.buildings.init();
                });
                $("#campus-buildings-modal").one("hidden.bs.modal", function () {
                    buildingForm.resetForm();
                    form.change.buildings.toCreate();
                    if (datatable.buildings.object !== null) {
                        datatable.buildings.object.clear().draw();
                    }
                });
            },
            careers: function (campus) {
                var formElements = $("#career-form").get(0).elements;
                formElements["Career_CampusId"].value = campus.id;
                $("#campus-careers-modal #modal-title").text(`Escuelas | ${campus.name}`);
                $("#campus-careers-modal").modal("show");
                $("#btnCancelEdit").hide();
                $("#campus-careers-modal").one("shown.bs.modal", function () {
                    datatable.careers.init();
                });
                $("#campus-careers-modal").one("hidden.bs.modal", function () {
                    buildingForm.resetForm();
                    form.change.buildings.toCreate();
                    if (datatable.buildings.object !== null) {
                        datatable.buildings.object.clear().draw();
                    }
                });
            }
        },
        change: {
            buildings: {
                toEdit: function () {
                    isInEdit = true;
                    $("#btnCancelEdit").show();
                    $("#btnCancelEdit").one("click", function () {
                        form.change.buildings.toCreate();
                    });
                    $("#btnSaveBuilding").html("<span><i class=\"la la-save\"></i><span>Guardar</span></span>");
                },
                toCreate: function () {
                    isInEdit = false;
                    var campusId = $("#Building_CampusId").val();
                    buildingForm.resetForm();
                    $("#Building_CampusId").val(campusId);
                    $("#btnCancelEdit").hide();
                    $("#btnSaveBuilding").html("<span><i class=\"la la-plus\"></i><span>Agregar</span></span>");
                    $("#buildings-datatable tr").find(".btn").attr("disabled", false);
                    var selectedtr = $("#buildings-datatable tr.bg-selected").get(0);
                    if (selectedtr !== undefined) {
                        var iseven = selectedtr.classList.contains("even-selected");
                        $("#buildings-datatable tr.bg-selected").removeClass("bg-selected").addClass(iseven ? "m-datatable__row--even" : "");
                    }
                }
            }
        }
    };

    var validate = {
        init: function () {
            this.building.init();
            this.career.init();
        },
        building: {
            init: function () {
                buildingForm = $("#building-form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        if (!isInEdit)
                            form.submit.building.create(formElement);
                        else
                            form.submit.building.edit(formElement);
                    }
                });
            }
        },
        career: {
            init: function () {
                careerForm = $("#career-form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.submit.career.create(formElement);
                    }
                });
            }
        }
    };

    var select = {
        careers: {
            init: function () {
                $.ajax({
                    url: `/carreras/get`.proto().parseURL()
                }).done(function (data) {
                    $("#CareerId").select2({
                        placeholder: "Seleccione una escuela",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false,
                        dropdownParent: $('#campus-careers-modal')
                    });
                });
            }
        }
    };

    var events = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.campus.reload();
            });

            $(".btn-add").on("click", function () {
                window.open("/admin/campus/agregar", "_self");
            });
        }
    };

    return {
        init: function () {
            datatable.init();
            validate.init();
            select.careers.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});