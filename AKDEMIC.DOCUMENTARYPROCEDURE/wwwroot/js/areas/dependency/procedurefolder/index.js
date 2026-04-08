var index = function () {

    var datatable = {
        procedure_file: {
            object: null,
            options: {
                ajax: {
                    url: `/dependencia/archivadores/get-datatable`,
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "code",
                        title : "Código"
                    },
                    {
                        data: "name",
                        title : "Nombre"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {

                            var tpm = "";
                            tpm += `<button data-code="${row.proto().encode()}" type='button' class="btn-edit btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-edit"></i><span>Editar</span></span></button> `;
                            tpm += `<button type='button' data-id="${row.id}" class="btn btn-danger btn-delete btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-trash"></i><span>Eliminar</span></span></button> `;
                            tpm += `<a href="/dependencia/archivadores/${row.id}/tramites-asignados" class="btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-bar-chart"></i><span>Reporte</span></span></a>`;
                            return tpm;
                        }
                    }
                ]
            },
            events: {
                onEdit: function () {
                    $("#procedure-folder-datatable").on("click", ".btn-edit", function () {
                        var data = $(this).data("code").proto().decode();
                        modal.procedure_file.edit(data);
                    })
                },
                onDelete: function () {
                    $("#procedure-folder-datatable").on("click", ".btn-delete", function () {
                        var id = $(this).data("id");
                        swal({
                            type: "warning",
                            title: "Eliminará el registro selecionada.",
                            text: "¿Seguro que desea eliminarlo?.",
                            confirmButtonText: "Aceptar",
                            showCancelButton: true,
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise(() => {
                                    $.ajax({
                                        type: "POST",
                                        url: `/dependencia/archivadores/eliminar`,
                                        data: {
                                            id: id
                                        }
                                    })
                                        .done(function (data) {
                                            datatable.procedure_file.reload();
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
                    })
                },
                init: function () {
                    this.onEdit();
                    this.onDelete();
                }
            }, 
            reload: function () {
                datatable.procedure_file.object.ajax.reload();
            },
            init: function () {
                datatable.procedure_file.object = $("#procedure-folder-datatable").DataTable(datatable.procedure_file.options);
                datatable.procedure_file.events.init();
            }
        },
        init: function () {
            datatable.procedure_file.init();
        }
    }

    var modal = {
        procedure_file: {
            add: function () {
                $("#form_procedure_folder").attr("action", "/dependencia/archivadores/agregar");
                $("#modal_procedure_folder").find(".modal-title").text("Agregar archivador");
                $("#modal_procedure_folder").modal("show");
            },
            edit: function (data) {
                $("#form_procedure_folder").attr("action", "/dependencia/archivadores/editar");
                $("#modal_procedure_folder").find(".modal-title").text("Editar archivador");
                $("#modal_procedure_folder").find("[name='Id']").val(data.id);
                $("#modal_procedure_folder").find("[name='Code']").val(data.code);
                $("#modal_procedure_folder").find("[name='Name']").val(data.name);
                $("#modal_procedure_folder").modal("show");
            }
        }
    }

    var events = {
        onAddProcedureFile: function () {
            $("#btn_add").on("click", function () {
                modal.procedure_file.add();
            })
        },
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.procedure_file.reload();
            })
        },
        init: function () {
            this.onAddProcedureFile();
            this.onSearch();
        }
    }

    var form = {
        procedure_file: $("#form_procedure_folder").validate({
            submitHandler: function (e) {

                mApp.block("#modal_procedure_folder .modal-content", {
                    message: "Guardando información..."
                });

                $("#btnSave").addLoader();

                $.ajax({
                    url: $("#form_procedure_folder").attr("action"),
                    type: "POST",
                    data: $(e).serialize()
                }).done(function () {
                    datatable.procedure_file.reload();
                    $("#modal_procedure_folder").modal("hide");
                    swal({
                        type: "success",
                        title: "Completado",
                        text: "Tarea realizada satisfactoriamente",
                        confirmButtonText: "Aceptar"
                    });
                }).fail(function (e) {
                    swal({
                        type: "error",
                        title: "Error",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        confirmButtonText: "Entendido",
                        text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                    });
                }).always(function () {
                    mApp.unblock("#modal_procedure_folder .modal-content");
                    $("#btnSave").removeLoader();
                });
            }
        })
    }

    return {
        init: function () {
            datatable.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
});