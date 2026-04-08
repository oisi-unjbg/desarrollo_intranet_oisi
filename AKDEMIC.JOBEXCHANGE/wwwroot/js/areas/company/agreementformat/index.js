var InitApp = function () {
    var datatable = {
        agreementFormat: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/empresa/formato-convenio/solicitudes/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Título",
                        data: "title"
                    },
                    {
                        title: "Estado",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            if (data.state == 0) {
                                return `<span class="text-warning">${data.stateText}</span>`
                            }
                            else if (data.state == 1) {
                                return `<span class="text-danger">${data.stateText}</span>`
                            }
                            else if (data.state == 2) {
                                return `<span class="text-success">${data.stateText}</span>`
                            }
                            else {
                                return `<span></span>`
                            }
                        }
                    },
                    {
                        title: "Archivo",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            template += `<a `;
                            template += `href='/documentos/${data.filePath}' `;
                            template += `class='btn btn-info btn-download `;
                            template += `m-btn btn-sm  m-btn--icon-only' download>`;
                            template += `<i class='la la-download'></i></a>`;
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

                            }
                            else if (data.state == 1) {
                                //Edit
                                template += "<button ";
                                template += "class='btn btn-info ";
                                template += "m-btn btn-sm m-btn--icon btn-edit' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<span><i class='la la-edit'></i><span>Editar</span></span></button> ";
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
            }
        },
        agreementTemplate: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/empresa/formato-convenio/templates/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 10,
                orderable: [],
                columns: [
                    {
                        title: "Título",
                        data: "title"
                    },
                    {
                        title: "Archivo",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            template += `<a `;
                            template += `href='/documentos/${data.filePath}' `;
                            template += `class='btn btn-info btn-download `;
                            template += `m-btn btn-sm  m-btn--icon-only' download>`;
                            template += `<i class='la la-download'></i></a>`;
                            return template;
                        }
                    },
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#template-table").DataTable(this.options);
            },
        },
        init: function () {
            this.agreementFormat.init();
            this.agreementTemplate.init();
        }
    };

    var modal = {
        create: {
            object: $("#add-form").validate({
                submitHandler: function (form, e) {
                    $("#btnSave").addLoader();
                    e.preventDefault();
                    let formData = new FormData(form);
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: formData,
                        processData: false,
                        contentType: false
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.agreementFormat.reload();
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
            show: function () {
                $("#btnSave").removeLoader();
                $("#addModal").modal("toggle");
            },
            clear: function () {
                modal.create.object.resetForm();
                $("#add-form .custom-file-label").html("Seleccione un Documento");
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
                    let formData = new FormData(form);
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: formData,
                        processData: false,
                        contentType: false
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.agreementFormat.reload();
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
                    url: `/empresa/formato-convenio/${id}/detalle`.proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#edit-form input[name=AgreementFormatId]").val(result.id);
                    $("#edit-form input[name=Title]").val(result.title);
                    $("#edit-form textarea[name=Observation]").val(result.observations);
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
                $("#editModal").modal("toggle");
            },
            clear: function () {
                modal.edit.object.resetForm();
                $("#edit-form .custom-file-label").html("Seleccione un Documento");
            },
            events: function () {
                $("#editModal").on("hidden.bs.modal", function () {
                    modal.edit.clear();
                });
            }
        },
        init: function () {
            this.create.events();
            this.edit.events();
        }
    };

    var events = {
        init: function () {
            $("#AddBtn").on('click', function () {
                modal.create.show();
            });
            $("#TemplateBtn").on('click', function () {
                $("#templateModal").modal("toggle");
            });
        }
    }

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.agreementFormat.reload();
            });
        }
    };

    return {
        init: function () {
            datatable.init();
            modal.init();
            search.init();
            events.init();
        }
    };
}();


$(function () {
    InitApp.init();
});