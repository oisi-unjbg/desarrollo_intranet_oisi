var InitApp = function () {
    var datatable = {
        academicDepartment: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/departamentos-academicos/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.search = $("#search").val();
                        data.status = $("#search-status").val();
                        data.facultyId = $("#faculty-select-filter").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Facultad",
                        data: "faculty"
                    },
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "Escuela",
                        data: "career"
                    },
                    {
                        title: "Estado",
                        data: null,
                        render: function (data) {
                            return getStatusMessage(data.status);
                        }
                    },
                    {
                        title: "Opciones",
                        orderable: false,
                        data: null,
                        render: function (data) {
                            return `<div class="table-options-section">
                                <button data-id="${data.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit table-options-simple-margin" title="${_app.sharedLocalizer.general.edit}"><i class="la la-edit"></i></button> 
                                <button data-id="${data.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="${_app.sharedLocalizer.general.delete}"><i class="la la-trash"></i></button>
                            </div>`;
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
                    form.show.edit();
                    var id = $(this).data("id");
                    form.edit(id);
                });

                $("#data-table").on('click', '.btn-delete', function () {
                    var id = $(this).data("id");
                    showConfirmSwal({
                        text: _app.localizer.deleteMessage.deleteConfirmMessage,
                        promise: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    type: "POST",
                                    url: `/admin/departamentos-academicos/${id}/eliminar`.proto().parseURL()
                                }).done(function (result) {
                                    showSuccessSwal();
                                    datatable.academicDepartment.reload();
                                }).fail(function (e) {
                                    showErrorSwal(e.responseText);
                                });
                            });
                        }
                    });
                });
            }
        },
        init: function () {
            this.academicDepartment.init();
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.academicDepartment.reload();
            });
        }
    };
    var select2 = {
        init: function () {
            this.status.init();
            this.faculty.init();
            this.career.init();
        },
        status: {
            init: function () {
                $("#search-status").select2({
                    minimumResultsForSearch: -1
                });
                $("#add-form .status-select").select2();
                $("#edit-form .status-select").select2();
                this.events();
            },
            events: function () {
                $("#search-status").on("change", function (e) {
                    datatable.academicDepartment.reload();
                });
            }
        },
        faculty: {
            init: function () {
                $("#add-form .faculty-select").select2();
                $("#edit-form .faculty-select").select2();
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/facultades/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#add-form .faculty-select").select2({
                        data: result
                    });

                    $("#edit-form .faculty-select").select2({
                        data: result
                    });

                    $("#faculty-select-filter").select2({
                        data: result
                    });
                });
            },
            events: function () {
                $("#add-form .faculty-select").on("change", function () {
                    select2.career.create.load();
                });
                $("#edit-form .faculty-select").on("change", function () {
                    select2.career.edit.load();
                });
                $("#faculty-select-filter").on("change", function () {
                    datatable.academicDepartment.reload();
                });
            }            
        },
        career: {
            init: function () {
                this.create.init();
                this.edit.init();
            },
            create:{
                init: function () {
                    $("#add-form .career-select").select2();
                },
                load: function () {
                    $("#add-form .career-select").empty();
                    $("#add-form .career-select").html(`<option value="0" disabled selected>Seleccione una Escuela Profesional</option>`);
                    var facultyId = $("#add-form .faculty-select").val();
                    $.ajax({
                        type: "GET",
                        url: `/carreras/${facultyId}/get`
                    }).done(function (result) {
                        $("#add-form .career-select").select2({
                            data: result
                        });
                    });
                },                
            },
            edit: {
                init: function () {
                    $("#edit-form .career-select").select2();
                    this.load();
                },
                load: function () {
                    var facultyId = $("#edit-form .faculty-select").val();
                    $.ajax({
                        type: "GET",
                        url: `/carreras/${facultyId}/get`,
                    }).done(function (result) {
                        $("#edit-form .career-select").empty();
                        $("#edit-form .career-select").html(`<option value="0" disabled selected>Seleccione una Escuela Profesional</option>`);
                        $("#edit-form .career-select").select2({
                            data: result,
                            allowClear: true
                        });
                        if ($("#EditCareerDefault").val() !== "" && $("#EditCareerDefault").val() !== _app.constants.guid.empty) {
                            $("#edit-form .career-select").val($("#EditCareerDefault").val()).trigger("change");
                        }
                    });
                }
            },
        }
    };

    var form = {
        submit: {
            create: function (formElement) {
                showModalLoaderForSaving();
                var formElements = formElement.elements;
                $.ajax({
                    type: formElement.method,
                    url: formElement.action,
                    data: {
                        Name: formElements["Name"].value,
                        Status: formElements["Status"].value,
                        Faculty: formElements["Faculty"].value,
                        Career: formElements["Career"].value == "0" ? null : formElements["Career"].value
                    }
                }).always(function () {
                    $("#add-form input, select, .btn-submit").attr("disabled", false);
                    hideModalLoader();
                }).done(function () {
                    $("#add-modal").modal("hide");
                    showToastrSuccess();
                    datatable.academicDepartment.reload();
                }).fail(function (e) {
                    showToastrFail(e.responseText);
                });
            },
            edit: function (formElement) {
                showModalLoaderForSaving();
                var formElements = formElement.elements;
                $.ajax({
                    type: formElement.method,
                    url: formElement.action,
                    data: {
                        Id: formElements["Id"].value,
                        Name: formElements["Name"].value,
                        Status: formElements["Status"].value,
                        Faculty: formElements["Faculty"].value,
                        Career: formElements["Career"].value == "0" ? null : formElements["Career"].value
                    }
                }).always(function () {
                    $("#edit-form input, select, .btn-submit").attr("disabled", false);
                    hideModalLoader();
                }).done(function () {
                    $("#edit-modal").modal("hide");
                    showToastrSuccess();
                    datatable.academicDepartment.reload();
                }).fail(function (e) {
                    showToastrFail(e.responseText);
                });
            }
        },
        edit: function (id) {
            $.ajax({
                type: "GET",
                url: `/admin/departamentos-academicos/${id}/detalle`.proto().parseURL()            
            }).done(function (result) {
                var formElements = $("#edit-form").get(0).elements;
                formElements["Id"].value = result.id;
                formElements["Name"].value = result.name;
                $("#EditCareerDefault").val(result.career);
                $("#edit-form .faculty-select").val(result.faculty).trigger("change");
                if (result.career == null) $("#edit-form .career-select").val(0).trigger("change");
                else $("#edit-form .career-select").val(result.career).trigger("change");


                $("#edit-form .status-select").val(result.status).trigger("change");

            }).fail(function (e) {
                showToastrFail(e.responseText);
            });
        },
        show: {
            create : function() {
                $("#add-modal").modal("show");
            },
            edit: function () {
                $("#edit-modal").modal("show");
            }
        }
    };
    var events = {
        init: function(){
            $(".btn-add").on("click",function () {
                form.show.create();
            });
            $("#add-modal").one("hidden.bs.modal", function () {
                $("#add-form").resetForm();
                $("#add-form .faculty-select").val(0).trigger("change");
                $("#add-form .career-select").val(0).trigger("change");
                $("#add-form .status-select").val(0).trigger("change");
            });
            $("#edit-modal").one("hidden.bs.modal", function () {
                $("#edit-form").resetForm();
                $("#edit-form .faculty-select").val(0).trigger("change");
                $("#edit-form .career-select").val(0).trigger("change");
                $("#edit-form .status-select").val(0).trigger("change");
            });
        }
    };

    var validate = {
        init: function () {
            this.create.init();
            this.edit.init();
        },
        create: {
            init: function () {
                $("#add-form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.submit.create(formElement);
                    }
                });
            }
        },
        edit: {
            init: function () {
                $("#edit-form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.submit.edit(formElement);
                    }
                });
            }
        }
    };

    return {
        init: function () {
            events.init();
            search.init();
            select2.init();
            datatable.init();
            validate.init();
        }
    }
}();

$(function () {
    InitApp.init();
});
