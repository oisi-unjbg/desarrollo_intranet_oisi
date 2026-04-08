var index = function () {

    var datatable = {
        sanctioned_postulants: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/postulantes-sancionados/get",
                    type: "GET",
                    data: function (data) {
                        data.applicationTermId = $("#asd").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "document",
                        title: "Documento"
                    },
                    {
                        data: "fullName",
                        title : "Nombre completo"
                    },
                    {
                        data: "applicationTerm",
                        title : "Proceso admisión"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        width: "200px",
                        render: function (row) {
                            var tpm = "";
                            tpm += `<button data-id="${row.id}" class="btn-edit btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-edit"></i><span>Editar</span></span></button>`;
                            tpm += ` <button data-id="${row.id}" class="btn btn-delete btn-danger btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>`;
                            return tpm;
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
                            $.fileDownload(`/admin/postulantes-sancionados/reporte-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        applicationTermId: $("#term_select").val(),
                                        search: $("#search").val()
                                    },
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
            events: {
                onEdit: function () {
                    $("#data-table").on("click", ".btn-edit", function () {
                        var id = $(this).data("id");
                        modal.sanctioned_postulant.edit.show(id);
                    });
                },
                onDelete: function () {
                    $("#data-table").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        swal({
                            type: "warning",
                            title: "Eliminará el registro seleccionado.",
                            text: "¿Seguro que desea eliminarlo?.",
                            confirmButtonText: "Aceptar",
                            showCancelButton: true,
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise(() => {
                                    $.ajax({
                                        type: "POST",
                                        url: `/admin/postulantes-sancionados/eliminar/${id}`.proto().parseURL()
                                    })
                                        .done(function (data) {
                                            datatable.sanctioned_postulants.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "Registro eliminado satisfactoriamente.",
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
                                        });
                                });
                            }
                        });
                    });
                },
                init: function () {
                    this.onEdit();
                    this.onDelete();
                }
            },
            reload: function () {
                datatable.sanctioned_postulants.object.ajax.reload();
            },
            init: function () {
                datatable.sanctioned_postulants.object = $("#data-table").DataTable(datatable.sanctioned_postulants.options);
                datatable.sanctioned_postulants.events.init();
            }
        },
        init: function () {
            datatable.sanctioned_postulants.init();
        }
    }

    var modal = {
        sanctioned_postulant: {
            object: $("#sanctioned_postulant_modal"),
            form: {
                object: $("#sanctioned_postulant_form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var formData = new FormData(formElement);
                        $("#sanctioned_postulant_form").find(":input").attr("disabled", true);

                        $.ajax({
                            url: $("#sanctioned_postulant_form").attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (data) {
                                datatable.sanctioned_postulants.reload();
                                modal.sanctioned_postulant.object.modal("hide");
                                swal({
                                    type: "success",
                                    title: "Hecho!",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    text: "Postulante agregado con éxito"
                                });
                            })
                            .fail(function (e) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    allowOutsideClick: false,
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                            })
                            .always(function () {
                                $("#sanctioned_postulant_form").find(":input").attr("disabled", false);
                            });
                    }
                })
            },
            add: {
                show: function () {
                    modal.sanctioned_postulant.object.find(".modal-title").text("Agregar persona sancionado");
                    $("#sanctioned_postulant_form").attr("action", "/admin/postulantes-sancionados/agregar");
                    modal.sanctioned_postulant.object.modal("show");
                }
            },
            edit: {
                show: function (id) {
                    modal.sanctioned_postulant.object.find(".modal-title").text("Editar persona sancionado");
                    $("#sanctioned_postulant_form").attr("action", "/admin/postulantes-sancionados/editar");
                    modal.sanctioned_postulant.object.modal("show");
                    $("#sanctioned_postulant_form").find(":input").attr("disabled", true);

                    $.ajax({
                        url: `/admin/postulantes-sancionados/get-detalle?id=${id}`,
                        type : "GET"
                    })
                        .done(function (e) {
                            $("#sanctioned_postulant_form").find("[name='Name']").val(e.name);
                            $("#sanctioned_postulant_form").find("[name='PaternalSurname']").val(e.paternalSurname);
                            $("#sanctioned_postulant_form").find("[name='MaternalSurname']").val(e.maternalSurname);
                            $("#sanctioned_postulant_form").find("[name='ApplicationTermId']").val(e.applicationTermId).trigger("change");
                            $("#sanctioned_postulant_form").find("[name='DNI']").val(e.dni);
                            $("#sanctioned_postulant_form").find("[name='Reason']").val(e.reason);
                            $("#sanctioned_postulant_form").find("[name='Id']").val(e.id);
                            $("#sanctioned_postulant_form").find(":input").attr("disabled", false);
                        })

                }
            },
            events: {
                onHidden: function () {
                    modal.sanctioned_postulant.object.on('hidden.bs.modal', function (e) {
                        modal.sanctioned_postulant.form.object.resetForm();
                        modal.sanctioned_postulant.object.find(".select2-applicationterm").val(null).trigger("change");
                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            modal.sanctioned_postulant.init();
        }
    };

    var select = {
        applicationTerm: {
            load: function () {
                $.ajax({
                    url: "/periodos-admision/get",
                    type : "GET"
                })
                    .done(function (e) {
                        $(".select2-applicationterm").select2({
                            data: e.items,
                            placeholder: "Seleccionar periodo",
                            allowClear: true,
                            dropdownParent: $("#sanctioned_postulant_modal")
                        });

                        $(".select2-applicationterm").val(null).trigger("change");
                    })
            },
            init: function () {
                this.load(); 
            }
        },
        init: function () {
            select.applicationTerm.init();
        }
    };

    var events = {
        onAdd: function () {
            $("#btn_add").on("click", function () {
                modal.sanctioned_postulant.add.show();
            })
        },
        init: function () {
            this.onAdd();

            $("#search").doneTyping(function () {
                datatable.sanctioned_postulants.reload();
            });
        }
    };


    var form = {
        uploadFormat: {
            object:
                $("#uploadForm").validate({
                    submitHandler: function ( e) {
                        e.preventDefault();
                        mApp.block("#upload_modal .modal-content", {})

                        var formData = new FormData(e);

                        $.ajax({
                            url: $(e).attr("action"),
                            type: "POST",
                            data: formData,
                            contentType: false,
                            processData: false
                        }).done(function (data) {
                            datatable.sanctioned_postulants.reload();

                            if (data.hasError) {
                                toastr.warning("Hay observaciones pendientes", "Advertencia");

                                if (data.observations !== null && data.observations !== "") {
                                    $("#upload-alert-text").html(data.observations);
                                    $("#upload-alert").removeClass("m--hide").show();
                                }
                            } else {
                                $(".modal").modal("hide");
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            }
                        }).fail(function (error) {
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }).always(function () {
                            mApp.unblock("#upload_modal .modal-content", {})
                            $("#fileLabel").html("Buscar archivo...");
                            $("#uploadForm").resetForm();
                        });
                        return false;
                    }
                })
        }
    };

    return {
        init: function () {
            modal.init();
            datatable.init();
            events.init();
            select.init();
        }
    }
}();

$(() => {
    index.init();
});