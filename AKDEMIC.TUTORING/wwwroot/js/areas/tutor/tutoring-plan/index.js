var InitApp = function () {
    var datatable = {
        workingPlan: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/tutor/plan/plan-trabajo/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Periodo Acacdémico",
                        data: "termName"
                    },
                    {
                        title: "Plan de trabajo",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            if (!(data.workingPlanPath == undefined || data.workingPlanPath == "" || data.workingPlanPath == null)) {
                                template += `<div class="table-options-section"> `;
                                template += `<a href="/api/archivos/descargar/${data.workingPlanPath}" `;
                                template += `class ="btn btn-success m-btn btn-sm  m-btn--icon-only" title="Descarga" download><span><i class='la la-download'></i><span></span></span></a> `;
                                template += `</div>`;
                            }
                            return template;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function(data) {
                            var template = "";
                            ////Edit
                            template += `<button type="button" `;
                            template += "class='btn btn-info ";
                            template += "m-btn btn-sm m-btn--icon btn-edit' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<span><i class='la la-edit'></i><span>Editar</span></span></button> ";

                            return template;
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#workingPlan-datatable").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#workingPlan-datatable").on('click', '.btn-edit', function () {
                    var id = $(this).data("id");
                    modal.edit.show(id);
                });

                //$("#workingPlan-datatable").on('click', '.btn-delete', function () {
                //    var id = $(this).data("id");
                //    modal.delete(id);
                //});
            }
        },
        init: function () {
            this.workingPlan.init();
        }
    };

    var modal = {
        create: {
            object: $("#add-form").validate({
                submitHandler: function(formElement, e) {
                    $("#btnSave").addLoader();
                    e.preventDefault();
                    let formData = new FormData(formElement);
                    $.ajax({
                        url: $(formElement).attr("action"),
                        type: "POST",
                        data: formData,
                        processData: false,
                        contentType: false
                    }).done(function() {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.workingPlan.reload();
                        modal.create.clear();
                    }).fail(function(error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        $("#btnSave").removeLoader();
                    }).always(function() {

                    });
                }
            }),
            clear: function() {
                $("#btnSave").removeLoader();
                modal.create.object.resetForm();
                $("#WorkingPlanFileLabel").html('Seleccione un Documento Pdf o Word');
            },
            events: function() {
                $("#addModal").on("hidden.bs.modal", function() {
                    modal.create.clear();
                });
            }
        },
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function(formElement, e) {
                    $("#btnEdit").addLoader();
                    e.preventDefault();
                    let formData = new FormData(formElement);
                    $.ajax({
                        url: $(formElement).attr("action"),
                        type: "POST",
                        data: formData,
                        processData: false,
                        contentType: false
                    }).done(function() {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.workingPlan.reload();
                        modal.edit.clear();
                    }).fail(function(error) {
                        toastr.error(error.responseText, _app.constants.toastr.title.error);
                        $("#btnEdit").removeLoader();
                    }).always(function() {

                    });
                }
            }),
            load: function(id) {
                $.ajax({
                    url: `/tutor/plan/plan-trabajo/${id}/obtener-info`.proto().parseURL(),
                    type: "GET"
                }).done(function(result) {
                    $("#edit-form input[name=Id]").val(result.id);
                    $("#edit-form input[name=TermName").val(result.termName);

                }).fail(function(error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                    else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#add_form_msg").removeClass("m--hide").show();
                }).always(function() {

                });
            },
            show: function(id) {
                $("#btnEdit").removeLoader();
                modal.edit.load(id);
                $("#editModal").modal("toggle");
            },
            clear: function() {
                modal.edit.object.resetForm();
                $("#EditWorkingPlanFileLabel").html('Seleccione un Documento Pdf o Word');
            },
            events: function () {
                $("#editModal").on("hidden.bs.modal", function () {
                    modal.edit.clear();
                });
            }
        },
        init: function() {
            this.create.events();
            this.edit.events();
        }
    };

    var events = {
        init: function () {
            $("#btn_download_template").on("click", function () {
                $.fileDownload(`/tutor/plan/descargar-plantilla`.proto().parseURL())
                        .done(function () {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        }).fail(function () {
                            toastr.error("No se pudo descargar el archivo", "Error");
                        });
            });
            $("#btn_download_plan").on("click", function () {
                $.fileDownload(`/tutor/plan/descargar-plan`.proto().parseURL())
                        .done(function () {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        }).fail(function () {
                            toastr.error("No se pudo descargar el archivo", "Error");
                        });
            });
        }
    }

    return {
        init: function () {
            events.init();
            datatable.init();
            modal.init();
        }
    }
}();

$(function () {
    InitApp.init();
});