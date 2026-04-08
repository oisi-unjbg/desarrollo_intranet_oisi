
var externalUser = function () {

    var private = {
        objects: {}
    };

    var options = {
        columnDefs: [
            { "orderable": false, "targets": [5] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: ("/mesa-partes/usuarios-externos/listar").proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
            }
        },
        columns: [
            { data: "fullName" },
            { data: "documentNumber" },
            { data: "workPosition" },
            { data: "birthDateString" },
            { data: "phoneNumber" },
            {
                data: null,
                render: function (result) {
                    if (result.hasRelatedUserExternalProcedures) {
                        return `<div class="table-options-section">
                                <button data-id="${result.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit table-options-simple-margin" title="Editar"><i class="la la-edit"></i></button>
                            </div>`;
                    }
                    return `<div class="table-options-section">
                                <button data-id="${result.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit table-options-simple-margin" title="Editar"><i class="la la-edit"></i></button>
                                <button data-id="${result.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><i class="la la-trash"></i></button>
                            </div>`;
                }
            }
        ]
    };

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].ajax.reload();
            });
        }
    };

    var datepicker = {
        init: function (element) {
            $(element).datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker,
                endDate: "now"
            }).one("show", function () {
                if ($(element).val() === "") {
                    $(this).val("01/01/1990").datepicker("update").trigger("change");
                } else {
                    $(this).val($(element).val()).datepicker("update").trigger("change");
                }
            });
        }
    };

    var form = {
        submit: {
            create: function (formElement) {
                $("#create-form input, select, textarea, .btn-submit").attr("disabled", true);
                mApp.block(".modal-content", { type: "loader", message: "Cargando" });

                var formElements = formElement.elements;

                $.ajax({
                    type: formElement.method,
                    url: formElement.action,
                    data: {
                        Name: formElements["Name"].value,
                        PaternalSurname: formElements["PaternalSurname"].value,
                        MaternalSurname: formElements["MaternalSurname"].value,
                        DocumentType: formElements["DocumentType"].value,
                        NroDocument: formElements["NroDocument"].value,
                        WorkPosition: formElements["WorkPosition"].value,
                        PhoneNumber: formElements["PhoneNumber"].value,
                        BirthDate: formElements["BirthDate"].value
                    }
                })
                    .always(function () {
                        $("#create-form input, select, textarea, .btn-submit").attr("disabled", false);
                        mApp.unblock(".modal-content");
                        private.objects["tbl-data"].ajax.reload();
                    })
                    .done(function () {
                        $("#create-modal").modal("hide");
                        toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        var responseText = jqXHR.responseText;

                        if (responseText != "" && jqXHR.status == 400) {
                            toastr.error(responseText, _app.constants.toastr.title.error);
                        } else {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                    });
            },
            edit: function (formElement) {
                $("#edit-form input, select, textarea, .btn-submit").attr("disabled", true);
                mApp.block(".modal-content", { type: "loader", message: "Cargando" });

                var formElements = formElement.elements;

                $.ajax({
                    type: formElement.method,
                    url: formElement.action,
                    data: {
                        Id: formElements["Id"].value,
                        Name: formElements["Name"].value,
                        PaternalSurname: formElements["PaternalSurname"].value,
                        MaternalSurname: formElements["MaternalSurname"].value,
                        DocumentType: formElements["DocumentType"].value,
                        NroDocument: formElements["NroDocument"].value,
                        WorkPosition: formElements["WorkPosition"].value,
                        PhoneNumber: formElements["PhoneNumber"].value,
                        BirthDate: formElements["BirthDate"].value
                    }
                })
                    .always(function () {
                        $("#edit-form input, select, textarea, .btn-submit").attr("disabled", false);
                        mApp.unblock(".modal-content");
                        private.objects["tbl-data"].ajax.reload();
                    })
                    .done(function () {
                        $("#edit-modal").modal("hide");
                        toastr.success(_app.constants.toastr.message.success.update, _app.constants.toastr.title.success);
                    })
                    .fail(function (jqXHR, textStatus, errorThrown) {
                        var responseText = jqXHR.responseText;

                        if (responseText != "" && jqXHR.status == 400) {
                            toastr.error(responseText, _app.constants.toastr.title.error);
                        } else {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                    });
            }
        },
        load: {
            create: function () {
                $("#create-modal").modal("show");
                $("#create-modal").one("hidden.bs.modal", function () {
                    private.objects["create-form"].resetForm();
                    $(".gSearch").hide()
                    document.getElementById('sImg').setAttribute('src', '');
                });

                $(".gSearch").show()
                datepicker.init("#create-form .birth-date-picker");
            },
            edit: function (id) {
                mApp.block(".m-content", { type: "loader", message: "Cargando" });

                $.ajax({
                    type: "GET",
                    url: (`/mesa-partes/usuarios-externos/${id}/detalle`).proto().parseURL()
                })
                    .always(function () {
                        mApp.unblock(".m-content");
                    })
                    .done(function (result) {
                        var formElements = $("#edit-form").get(0).elements;
                        formElements["Id"].value = result.id;
                        formElements["Name"].value = result.name;
                        formElements["PaternalSurname"].value = result.paternalSurname;
                        formElements["MaternalSurname"].value = result.maternalSurname;
                        $(".document-type-select2").val(result.documentType).trigger("change");
                        formElements["NroDocument"].value = result.nroDocument,
                            formElements["WorkPosition"].value = result.workPosition;
                        formElements["PhoneNumber"].value = result.phoneNumber;
                        formElements["BirthDate"].value = result.birthDate;

                        $("#edit-modal").modal("show");
                        $("#edit-modal").one("hidden.bs.modal", function () {
                            private.objects["edit-form"].resetForm();
                            document.getElementById('sImg').setAttribute('src', '');
                        });
                        datepicker.init("#edit-form .birth-date-picker");
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });
            }
        }
    };

    var validateRules = {
        Dni: {
            required: true,
            minlength: 8,
            maxlength: 8,
            digits: true
        },
        PhoneNumber: {
            digits: true
        }
    };

    var validate = {
        init: function () {
            this.create.init();
            this.edit.init();
        },
        create: {
            init: function () {
                private.objects["create-form"] = $("#create-form").validate({
                    rules: validateRules,
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.submit.create(formElement);
                    }
                });
            }
        },
        edit: {
            init: function () {
                private.objects["edit-form"] = $("#edit-form").validate({
                    rules: validateRules,
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        form.submit.edit(formElement);
                    }
                });
            }
        }
    };

    var events = {
        init: function () {
            $(".btn-add").on("click",
                function () {
                    form.load.create();
                });

            $("#sDni").on("click",
                function () {

                    var doc = $("#Dni").val();

                    $.ajax({
                        type: "GET",
                        url: `/mesa-partes/usuarios-externos/reniec/${doc}`.proto().parseURL()
                        //url: `http://sistemas.unam.edu.pe:99/api/reniec/dni/get/` + doc
                    })
                        .always(function () {
                            mApp.unblock(".m-content");
                        })
                        .done(function (result) {
                            var formElements = $("#create-form").get(0).elements;

                            //formElements["Name"].value = result.datosPersona.prenombres;
                            //formElements["PaternalSurname"].value = result.datosPersona.apPrimer;
                            //formElements["MaternalSurname"].value = result.datosPersona.apSegundo;

                            formElements["Name"].value = result.name;
                            formElements["PaternalSurname"].value = result.paternalSurname;
                            formElements["MaternalSurname"].value = result.maternalSurname;

                            //document.getElementById('sImg').setAttribute('src', 'data:image/png;base64,' + result.datosPersona.foto);
                            document.getElementById('sImg').setAttribute('src', 'data:image/png;base64,' + result.picture);

                            //result.datosPersona.foto
                            datepicker.init("#create-form .birth-date-picker");
                        })
                        .fail(function (e) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        });
                });

            $("#Dni").change(function () {
                if ($(this).val().length == 8) {
                    $("#sDni").attr("disabled", false)
                } else {
                    $("#sDni").attr("disabled", true)
                }
            });

            $("#Dni").keypress(function () {
                if ($(this).val().length == 7) {
                    $("#sDni").attr("disabled", false)
                }
            });


            private.objects["tbl-data"].on("click", ".btn-edit",
                function () {
                    var id = $(this).data("id");
                    form.load.edit(id);
                });

            private.objects["tbl-data"].on("click", ".btn-delete", function () {
                var id = $(this).data("id");
                swal({
                    type: "warning",
                    title: _app.constants.swal.title.delete,
                    showCancelButton: true,
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                type: "POST",
                                url: (`/mesa-partes/usuarios-externos/${id}/eliminar`).proto().parseURL()
                            })
                                .always(function () {
                                    swal.close();
                                    private.objects["tbl-data"].ajax.reload();
                                })
                                .done(function (result) {
                                    toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                                })
                                .fail(function (jqXHR, textStatus, errorThrown) {
                                    var responseText = jqXHR.responseText;

                                    if (responseText != "" && jqXHR.status == 400) {
                                        toastr.error(responseText, _app.constants.toastr.title.error);
                                    } else {
                                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                    }
                                });
                        });
                    }
                });
            });
        }
    };

    var select = {
        init: function () {
            this.documenttype.init();
        },
        documenttype: {
            init: function () {
                $(".document-type-select2")
                    .select2({});

                $(".document-type-select2").on("change", function (e) {

                    if ($(".document-type-select2").val() == 10) {
                        $("#lbName").empty();
                        $("#lbName").append("Razón Social");
                    } else {
                        $("#lbName").empty();
                        $("#lbName").append("Nombres");
                    }
                });
            }
        },
    }

    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            events.init();
        }
    };

    return {
        init: function () {
            dataTable.init();
            inputs.init();
            validate.init();
            select.init();
        }
    };

}();

var initApp = function () {

    var datatable = {
        users: {
            object: null,
            options: {
                bFilter: false,
                bLengthChange: false,
                pageLength: 50,
                ajax: {
                    type: "GET",
                    dataType: "JSON",
                    url: "/mesa-partes/usuarios-externos/get".proto().parseURL(),
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                columns: [
                    {
                        title: "Nombre completo",
                        data: "fullname"
                    },
                    {
                        title: "Documento",
                        data: "document"
                    },
                    {
                        title: "Empresa",
                        data: "bussiness"
                    },
                    {
                        title: "Teléfono",
                        data: "phone"
                    },
                    {
                        title: "Correo",
                        data: "email"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            if (data.hasProcedures) {
                                return `<div class="table-options-section">
                                        <button data-object="${data.proto().encode()}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit table-options-simple-margin" title="Editar"><i class="la la-edit"></i></button>
                                    </div>`;
                            }
                            return `<div class="table-options-section">
                                <button data-object="${data.proto().encode()}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit table-options-simple-margin" title="Editar"><i class="la la-edit"></i></button>
                                <button data-id="${data.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><i class="la la-trash"></i></button>
                            </div>`;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                            $.fileDownload(`/mesa-partes/usuarios-externos/reporte-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    successCallback: function () {
                                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                    }
                                }
                            ).done(function () {
                            })
                                .fail(function () {
                                    toastr.error("Error al descargar el archivo", "Error");
                                })
                                .always(function () {
                                    $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                                });
                        }
                    },
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $("#data-table").on("click", ".btn-edit",
                    function () {
                        var object = $(this).data("object");
                        object = object.proto().decode();

                        var formElements = $("#edit-form").get(0).elements;

                        formElements["Id"].value = object.id;
                        formElements["Name"].value = object.name;
                        formElements["PaternalSurname"].value = object.paternalSurname;
                        formElements["MaternalSurname"].value = object.maternalSurname;

                        $(".document-type-select2").val(object.documentType).trigger("change");

                        formElements["DocumentNumber"].value = object.document;
                        formElements["BussinessName"].value = object.bussiness;
                        formElements["WorkPosition"].value = object.workPosition;
                        formElements["PhoneNumber"].value = object.phone;
                        formElements["Email"].value = object.email;
                        formElements["BirthDate"].value = object.birthDate;
                        $('#edit-form .birth-date-picker').datepicker('update');

                        $("#edit-modal").modal("show");

                        $("#edit-modal").one("hidden.bs.modal", function () {
                            form.edit.clear();
                        });
                    });

                $("#data-table").on("click", ".btn-delete", function () {
                    var id = $(this).data("id");
                    swal({
                        type: "warning",
                        title: _app.constants.swal.title.delete,
                        showCancelButton: true,
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    type: "POST",
                                    url: `/mesa-partes/usuarios-externos/${id}/eliminar`.proto().parseURL()
                                })
                                    .done(function (result) {
                                        toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                                    })
                                    .fail(function (jqXHR, textStatus, errorThrown) {
                                        var responseText = jqXHR.responseText;

                                        if (responseText != "" && jqXHR.status == 400) {
                                            toastr.error(responseText, _app.constants.toastr.title.error);
                                        } else {
                                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                        }
                                    })
                                    .always(function () {
                                        swal.close();
                                        datatable.users.reload();

                                    });
                            });
                        }
                    });
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var form = {
        create: {
            object: $("#create-form").validate({
                submitHandler: function (e) {
                    mApp.block("#create-form");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    })
                        .done(function () {
                            $(".modal").modal("hide");
                            $(".m-alert").addClass("m--hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            datatable.users.reload();
                            form.create.clear();
                        })
                        .fail(function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        })
                        .always(function () {
                            mApp.unblock("#create-form");
                        });
                }
            }),
            clear: function () {
                this.object.resetForm();
            }
        },
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (e) {
                    mApp.block("#edit-form");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    })
                        .done(function () {
                            $(".modal").modal("hide");
                            $(".m-alert").addClass("m--hide");
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                            datatable.users.reload();
                            form.edit.clear();
                        })
                        .fail(function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        })
                        .always(function () {
                            mApp.unblock("#edit-form");
                        });
                }
            }),
            clear: function () {
                this.object.resetForm();
            }
        },

    };

    var select = {
        init: function () {
            this.documenttype.init();
        },
        documenttype: {
            init: function () {
                $(".document-type-select2")
                    .select2({});

                $(".document-type-select2").on("change", function (e) {

                    if ($(".document-type-select2").val() == 10) {
                        $("#lbName").empty();
                        $("#lbName").append("Razón Social");
                    } else {
                        $("#lbName").empty();
                        $("#lbName").append("Nombres");
                    }
                });
            }
        },
    };

    var datepicker = {
        init: function () {
            $(".birth-date-picker").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker,
                endDate: "now"
            });
        }
    };

    var events = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.users.reload();
            });
        }
    }

    return {
        init: function () {
            datatable.users.init();
            select.init();
            datepicker.init();
            events.init();
        }
    }
}();
$(function () {
    //externalUser.init();
    initApp.init();
});
