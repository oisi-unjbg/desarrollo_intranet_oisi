var InitApp = function () {

    var activityid = $("#financialId").val();

    var datatable = {
        report: {
            object: null,
            options: {
                responsive: true,
                processing: true,
                serverSide: false,
                filter: false,
                lengthChange: false,
                paging: true,
                pageLength: 50,
                ordering: true,
                orderMulti: false,
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],
                language: {
                    "processing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>",
                    "lengthMenu": "",
                    "infoEmpty": "",
                    "zeroRecords": "No existen registros",
                    "info": "",
                    "infoFiltered": "_MAX_ / _TOTAL_",
                    "paginate": {
                        "next": ">>",
                        "previous": "<<"
                    }
                },
                ajax: {
                    url: `/administrador/actividades/editar/${activityid}/archivos/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON"
                },
                columns: [
                    {
                        title: "Archivo",
                        data: "name"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var tpm = "";
                            if (data.isLink) {
                                tpm += `<a href="${data.url}" target='_blank' class="btn btn-info m-btn btn-sm m-btn--icon"><i class="la la-file-o"></i> Enlace</a>`;
                            } else {
                                tpm += `<a href="/documentos/${data.url}" target='_blank' class="btn btn-info m-btn btn-sm m-btn--icon"><i class="la la-download"></i> Descargar</a>`;
                            }
                            tpm += ` <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                            return tpm;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $("#data-table")
                    .on("click", ".delete", function () {
                        var id = $(this).data("id");
                        form.files.delete.confirmation(id);
                    });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var form = {
        files: {
            create: function () {
                $("#createForm").validate({
                    rules: {
                        Url: {
                            url: true
                        }
                    },
                    submitHandler: function (e, f) {
                        f.preventDefault();
                        $(".m-alert").addClass("m--hide");

                        mApp.block("#createForm");

                        var formData = new FormData($(e)[0]);
                        var isLink = $('input[name="type_filter"]:checked').val() === "1" ? false : true;
                        formData.append("IsLink", isLink);
                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function () {
                            $(".modal").modal("hide");
                            $(".m-alert").addClass("m--hide");

                            datatable.report.reload();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function (error) {
                            if (error.responseText !== null && error.responseText !== "") $("#createAlertText").html(error.responseText);
                            else $("#createAlertText").html(_app.constants.ajax.message.error);

                            $("#createAlert").removeClass("m--hide").show();
                        }).always(function () {
                            mApp.unblock("#createForm");
                        });
                    }
                });
            },
            delete: {
                confirmation: function (id) {
                    swal({
                        title: "¿Está seguro?",
                        text: "Se eliminará el archivo adjunto seleccionado",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Si",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: "/administrador/actividades/archivos/eliminar".proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function () {
                                    datatable.report.reload();
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                },
                                error: function () {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }
                            });
                        }
                    });
                }
            }
        },
        execution: {
            edit: function () {
                $("#editForm").validate({
                    submitHandler: function (e) {
                        mApp.block("#editForm");
                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: $(e).serialize()
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        }).fail(function () {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }).always(function () {
                            mApp.unblock("#editForm");
                        });

                        return false;
                    }
                });
            }
        },   
        init: function() {
            this.execution.edit();
            this.files.create();
        }
    };

    var summernote = {
        init: function () {
            $(".mv_summernote").summernote({
                lang: "es-ES",
                //airMode: false,
                height: 250,
                toolbar: [
                    ['style', ['style']],
                    ['font', ['bold', 'italic', 'underline', 'strikethrough', 'superscript', 'subscript', 'clear']],
                    ['fontname', ['fontname']],
                    ['fontsize', ['fontsize']],
                    ['color', ['color']],
                    ['para', ['ol', 'ul', 'paragraph', 'height']],
                    ['table', ['table']],
                    ['insert', ['link', 'video', 'hr']],
                    ['view', ['undo', 'redo', 'fullscreen', 'codeview']]
                ]
            });
        }
    };

    var events = {
        init: function () {
            $("#createModal").on("hidden.bs.modal",
                function (e) {
                    $("#div_url").addClass("d-none");
                    $("#div_file").removeClass("d-none");
                    $("#last_file").attr("href", "");
                    $("#createForm").find(".custom-file-label").text("Seleccionar archivo");
                    $("#createForm").validate().resetForm();;
            });


            $("[name='type_filter']").on("change", function () {
                var selected = $('input[name="type_filter"]:checked').val();

                if (selected === "1") {
                    $("#div_url").addClass("d-none");
                    $("#div_file").removeClass("d-none");
                } else {
                    $("#div_url").removeClass("d-none");
                    $("#div_file").addClass("d-none");
                }
            })
        }
    };

    return {
        init: function () {
            events.init();
            datatable.report.init();
            form.init();
            summernote.init();

        }
    };
}();

$(function () {
    InitApp.init();
});