var InitApp = function () {

    var defaultBuildingId = null;

    var datatable = {
        classroom: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/aulas/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#classroom-search").val();
                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "capacity",
                        title: "Capacidad",
                        className: "text-center"
                    },
                    {
                        data: "facultyName",
                        title: "Facultad",
                        className: "text-center"
                    },
                    {
                        data: "building.name",
                        title: "Pabellón",
                        className: "text-center"
                    },
                    {
                        data: "campus.name",
                        title: "Sede"
                    },
                    {
                        data: null,
                        title: "Estado",
                        orderable: false,
                        render: function (data) {
                            return `<span class="m-switch m-switch--outline m-switch--sm m-switch--icon m-switch--primary"><label><input data-id="${data.id}" class="ch-status switch-status" type="checkbox" ${data.status ? "checked" : ""}><span></span></label></span>`;
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            var template = "";

                            template += `<button class="btn btn-primary btn-sm m-btn m-btn--icon btn-classroom-edit" data-object="${data.proto().encode()}"><span><i class="la la-edit"></i><span> Editar </span></span></button> `;
                            template += `<button class="btn btn-danger m-btn btn-sm m-btn--icon btn-classroom-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;

                            return template;
                        }
                    }
                ],
                dom: 'Brtip',
                buttons: [
                    {
                        extend: "excel",
                        title: "Listado de Aulas",
                        exportOptions: {
                            columns: [0, 1, 2, 3, 4]
                        }
                    },
                    {
                        extend: "pdf",
                        title: "Listado de Aulas",
                        exportOptions: {
                            columns: [0, 1, 2, 3, 4]
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#classroom-datatable-get").DataTable(this.options);

                $("#classroom-search").doneTyping(function () {
                    datatable.classroom.reload();
                });

                this.object.on("click",
                    ".btn-classroom-edit",
                    function () {
                        var object = $(this).data("object");
                        modal.classroom.update(object);
                    });

                this.object.on("click",
                    ".btn-classroom-delete",
                    function () {
                        var id = $(this).data("id");
                        alerts.classroom.delete(id)
                    });

                this.object.on("change",
                    ".switch-status",
                    function () {
                        var status = this.checked;
                        var id = $(this).data("id");

                        console.log(status);
                        console.log(id);

                        $.ajax({
                            url: "/admin/aulas/editar/estado/post".proto().parseURL(),
                            type: "POST",
                            data: {
                                Id: id,
                                Status: status
                            }
                        }).done(function () {
                            var msg = status ? "activado" : "desactivado";
                            toastr.success(`El salón ha sido ${msg} con éxito.`, _app.constants.toastr.title.success);
                            datatable.classroom.reload();
                        }).fail(function () {
                            toastr.error(_app.constants.toastr.message.error.update, _app.constants.toastr.title.error);
                        });
                    });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        category: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/aulas/categorias/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.search = $("#category-search").val();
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
                            template += `<button class="btn btn-primary btn-sm m-btn m-btn--icon btn-category-edit" data-object="${data.proto().encode()}"><span><i class="la la-edit"></i><span> Editar </span></span></button> `;
                            template += `<button class="btn btn-danger m-btn btn-sm m-btn--icon btn-category-delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                            return template;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#category-datatable-get").DataTable(this.options);

                $("#category-search").doneTyping(function () {
                    datatable.category.reload();
                });

                this.object.on("click",
                    ".btn-category-edit",
                    function () {
                        var object = $(this).data("object");
                        modal.category.update(object);
                    });

                this.object.on("click",
                    ".btn-category-delete",
                    function () {
                        var id = $(this).data("id");
                        alerts.category.delete(id);
                    });
            },
            reload: function () {
                this.object.ajax.reload();

                select.classroom.categories.load();
            }
        }
    };

    var alerts = {
        classroom: {
            delete: function (id) {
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
                                url: "/admin/aulas/eliminar/post".proto().parseURL(),
                                data: {
                                    id: id
                                }
                            })
                                .done(function () {
                                    datatable.classroom.reload();
                                    toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                                })
                                .fail(function (error) {
                                    if (error.responseText !== null && error.responseText !== "")
                                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                                    else toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);

                                })
                                .always(function () {
                                    swal.close();
                                });
                        }
                    });
            }
        },
        category: {
            delete: function (id) {
                swal({
                    title: _app.constants.swal.title.delete,
                    type: "warning",
                    showCancelButton: true,
                    showLoaderOnConfirm: true
                })
                    .then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: "/admin/aulas/categorias/eliminar/post".proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                }
                            })
                                .always(function () {
                                    swal.close();
                                })
                                .done(function () {
                                    datatable.category.reload();
                                    toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                                })
                                .fail(function () {
                                    toastr.error(_app.constants.toastr.message.error.delete, _app.constants.toastr.title.error);
                                });
                        }
                    });
            }
        }
    };

    var form = {
        classroom: {
            load: {
                create: function () {
                    $("#classroom-modal-create-form").validate({
                        rules: {
                            'Add.IPAddress': {
                                required: true,
                                validIpAddress : true
                            }
                        },
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            var formElements = form.elements;
                            mApp.block("#classroom-modal-create-form");
                            $.ajax({
                                data: {
                                    Add: {
                                        Description: formElements["Add_Description"].value,
                                        CampusId: formElements["Add_CampusId"].value,
                                        BuildingId: formElements["Add_BuildingId"].value,
                                        Capacity: formElements["Add_Capacity"].value,
                                        Status: $("#Add_Status").is(":checked"),
                                        Code: formElements["Add_Code"].value,
                                        Floor: formElements["Add_Floor"].value,
                                        Number: formElements["Add_Number"].value,
                                        ClassroomTypeId: formElements["Add_ClassroomTypeId"].value,
                                        IPAddress: formElements["Add_IPAddress"].value,
                                        FacultyId: formElements["Add_FacultyId"].value == 0 ? null : formElements["Add_FacultyId"].value
                                    }
                                },
                                type: form.method,
                                url: form.action
                            })
                                .always(function () {
                                    mApp.unblock("#classroom-modal-create-form");
                                })
                                .done(function () {
                                    $("#classroom-modal-create").modal("hide");
                                    datatable.classroom.reload();
                                    toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                                })
                                .fail(function (error) {
                                    if (error.responseText !== null && error.responseText !== "")
                                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                                    else toastr.error(_app.constants.toastr.message.error.update, _app.constants.toastr.title.error);
                                });
                        }
                    });
                },
                update: function () {
                    $("#classroom-modal-update-form").validate({
                        rules: {
                            'Edit.IPAddress': {
                                required: true,
                                validIpAddress: true
                            }
                        },
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            var formElements = form.elements;
                            mApp.block("#classroom-modal-update-form");
                            $.ajax({
                                data: {
                                    Edit: {
                                        Id: formElements["Edit_Id"].value,
                                        Description: formElements["Edit_Description"].value,
                                        CampusId: formElements["Edit_CampusId"].value,
                                        BuildingId: formElements["Edit_BuildingId"].value,
                                        Capacity: formElements["Edit_Capacity"].value,
                                        Code: formElements["Edit_Code"].value,
                                        Floor: formElements["Edit_Floor"].value,
                                        Number: formElements["Edit_Number"].value,
                                        Status: $("#Edit_Status").is(":checked"),
                                        ClassroomTypeId: formElements["Edit_ClassroomTypeId"].value,
                                        IPAddress: formElements["Edit_IPAddress"].value,
                                        FacultyId: formElements["Edit_FacultyId"].value == 0 ? null : formElements["Edit_FacultyId"].value,
                                    }
                                },
                                type: form.method,
                                url: form.action
                            })
                                .always(function () {
                                    mApp.unblock("#classroom-modal-update-form");
                                })
                                .done(function () {
                                    $("#classroom-modal-update").modal("hide");
                                    datatable.classroom.reload();
                                    toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.title.success);
                                })
                                .fail(function (error) {
                                    if (error.responseText !== null && error.responseText !== "")
                                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                                    else toastr.error(_app.constants.toastr.message.error.update, _app.constants.toastr.title.error);                                    
                                });
                        }
                    });
                }
            },
            resetForm: {
                create: function () {
                    $("#classroom-modal-create-form").resetForm();
                },
                update: function () {
                    $("#classroom-modal-update-form").resetForm();
                }
            },
            upload: function () {
                $("#upload-classrooms-form").validate({
                    submitHandler: function (e) {
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#upload-classrooms-modal .modal-content");

                        var formData = new FormData($(e)[0]);

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function (data) {
                            datatable.classroom.reload();

                            if (data !== null && data !== "")
                                swal({
                                    title: "Aulas cargadas con observaciones",
                                    html: `<p style="white-space: pre-line;text-align: left;">${data}</p>`,
                                    type: "warning",
                                    confirmButtonText: "Entendido"
                                });
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            $("#upload-classrooms-modal").modal("hide");
                            $("#upload-classrooms-form").resetForm();

                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#upload-alert-text").html(error.responseText);
                            else $("#upload-alert-text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                            $("#upload-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#upload-classrooms-modal .modal-content");
                        });

                        return false;
                    }
                });
            }
        },
        category: {
            load: {
                create: function () {
                    $("#category-modal-create-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            var formElements = form.elements;
                            mApp.block("#category-modal-create-form");

                            $.ajax({
                                url: form.action,
                                type: form.method,
                                data: {
                                    Name: formElements["Name"].value
                                }
                            })
                                .always(function () {
                                    mApp.unblock("#category-modal-create-form");
                                })
                                .done(function () {
                                    $("#category-modal-create").modal("hide");
                                    datatable.category.reload();
                                    toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                                })
                                .fail(function () {
                                    toastr.error(_app.constants.toastr.message.error.create, _app.constants.toastr.title.error);
                                });
                        }
                    });
                },
                update: function () {
                    $("#category-modal-update-form").validate({
                        submitHandler: function (form, event) {
                            event.preventDefault();
                            var formElements = form.elements;
                            mApp.block("#category-modal-update-form");

                            $.ajax({
                                data: {
                                    Id: formElements["Edit_Category_Id"].value,
                                    Name: formElements["Edit_Category_Name"].value
                                },
                                type: form.method,
                                url: form.action
                            })
                                .always(function () {
                                    mApp.unblock("#category-modal-update-form");
                                })
                                .done(function () {
                                    $("#category-modal-update").modal("hide");
                                    datatable.category.reload();
                                    toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.title.success);
                                })
                                .fail(function () {
                                    toastr.error(_app.constants.toastr.message.error.update, _app.constants.toastr.title.error);
                                });
                        }
                    });
                }
            },
            resetForm: {
                create: function () {
                    $("#category-modal-create-form").resetForm();
                },
                update: function () {
                    $("#category-modal-update-form").resetForm();
                }
            },
            upload: function () {
                $("#upload-categories-form").validate({
                    submitHandler: function (e) {
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#upload-categories-modal .modal-content");

                        var formData = new FormData($(e)[0]);

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function (data) {
                            datatable.category.reload();

                            if (data !== null && data !== "")
                                swal({
                                    title: "Categorias cargadas con observaciones",
                                    html: `<p style="white-space: pre-line;text-align: left;">${data}</p>`,
                                    type: "warning",
                                    confirmButtonText: "Entendido"
                                });
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            $("#upload-categories-modal").modal("hide");
                            $("#upload-categories-form").resetForm();

                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#upload-alert-text").html(error.responseText);
                            else $("#upload-alert-text").html("Ocurrió un problema subiendo el documento. Revise el formato.");

                            $("#upload-alert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#upload-categories-modal .modal-content");
                        });

                        return false;
                    }
                });
            }
        }
    };

    var modal = {
        classroom: {
            create: function () {
                form.classroom.resetForm.create();
                $("#classroom-modal-create-form, .select2").val("").trigger("change");
                $("#classroom-modal-create").modal("show");
            },
            update: function (data) {
                data = data.proto().decode();
                form.classroom.resetForm.update();

                defaultBuildingId = data.building.id;

                $("#Edit_Id").val(data.id);
                $("#Edit_Description").val(data.name);
                $("#Edit_ClassroomTypeId").val(data.type.id);
                $("#Edit_Status").val(data.status);
                $("#Edit_BuildingId").val(data.building.id);
                if (data.facultyId != null) {
                    $("#Edit_FacultyId").val(data.facultyId);
                } else {
                    $("#Edit_FacultyId").val(0);
                }
                $("#Edit_CampusId").val(data.campus.id);
                $("#Edit_Capacity").val(data.capacity);

                $("#Edit_Code").val(data.code);
                $("#Edit_Floor").val(data.floor);
                $("#Edit_Number").val(data.number);
                $("#Edit_IPAddress").val(data.iPAddress);

                $("#classroom-modal-update-form select").trigger("change");
                $("#Edit_Status").prop("checked", data.status);

                $("#classroom-modal-update").modal("show");
            }
        },
        category: {
            create: function () {
                form.category.resetForm.create();
                $("#category-modal-create-form, .select2").val("").trigger("change");

                $("#category-modal-create").modal("show");
            },
            update: function (data) {
                data = data.proto().decode();
                form.category.resetForm.update();
              
                $("#Edit_Category_Id").val(data.id);
                $("#Edit_Category_Name").val(data.name);

                $("#category-modal-update").modal("show");
            }
        }
    };

    var select = {
        classroom: {
            events: {
                load: function () {
                    $("#Add_CampusId").on("change", function () {
                        select.classroom.buildings.load($(this).val(), "#Add_BuildingId");
                    });
                    $("#Edit_CampusId").on("change", function () {
                        select.classroom.buildings.load($(this).val(), "#Edit_BuildingId");
                    });
                }
            },
            categories: {
                load: function () {
                    $(".select2-categories").empty();
                    $.ajax({
                        url: "/tiposaulas/get".proto().parseURL()
                    })
                        .done(function (data) {
                            $(".select2-categories").select2({
                                data: data.items,
                                minimumResultsForSearch: 10,
                                placeholder: "Tipo"
                            });
                        });
                }
            },
            campuses: {
                load: function () {
                    $.ajax({
                        url: "/sedes/get".proto().parseURL()
                    })
                        .done(function (data) {
                            $(".select2-campuses").select2({
                                data: data.items,
                                minimumResultsForSearch: 10,
                                placeholder: "Campus"
                            }).trigger("change");
                        });
                }
            },
            buildings: {
                load: function (campusId, selector) {
                    $(selector).attr("disabled", true);

                    $.ajax({
                        url: `/sedes/${campusId}/pabellones/get`.proto().parseURL()
                    })
                        .done(function (data) {
                            $(selector).empty();
                            $(selector).select2({
                                data: data.items,
                                minimumResultsForSearch: 10,
                                placeholder: "Pabellón"
                            });
                            if (defaultBuildingId != null) {
                                $(selector).val(defaultBuildingId).trigger("change");
                                defaultBuildingId = null;
                            }
                            if (data.items.length) {
                                $(selector).attr("disabled", false);
                            }
                        });
                }
            },
            faculties: {
                load: function () {
                    $.ajax({
                        url: "/facultades/get".proto().parseURL()
                    })
                    .done(function (data) {
                        $(".select2-faculties").select2({
                            data: data.items,
                            minimumResultsForSearch: 10,
                            placeholder: "Facultades"
                        });
                    });
                }
            },
            init: function () {
                this.campuses.load();
                this.categories.load();
                this.faculties.load();
                this.events.load();
            }
        }
    };
   

    return {
        init: function () {
            datatable.classroom.init();
            datatable.category.init();
            select.classroom.init();
            form.classroom.load.create();
            form.classroom.load.update();
            form.classroom.upload();

            form.category.load.create();
            form.category.load.update();
            form.category.upload();
        },
        category: {
            create: function () {
                modal.category.create();
            }
        }
    }
}();

$(function () {
    InitApp.init();
});