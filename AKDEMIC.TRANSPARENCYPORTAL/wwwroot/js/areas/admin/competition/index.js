var InitApp = function () {
    var datatable = {
        competitions: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/concursos/lista`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Concurso",
                        data: "title",
                        width: 600
                    },
                    {
                        title: "Tipo",
                        data: "type"
                    },
                    {
                        title: "Enlace Externo",
                        data: "externalLink"
                    },
                    {
                        title: "Estado",
                        data: "state"
                    },
                    {
                        title: "Fecha de Publicación",
                        data: "publishDate"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var template = "";
                                //Edit
                                template += "<button ";
                                template += "class='btn btn-info ";
                                template += "m-btn btn-sm m-btn--icon btn-edit' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<span><i class='la la-edit'></i><span>Editar</span></span></button> ";
                                //Detail
                                template += "<button ";
                                template += "class='btn btn-success ";
                                template += "m-btn btn-sm m-btn--icon btn-detail' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<i class='la la-eye'></i></button> ";
                                //Delete
                                template += "<button ";
                                template += "class='btn btn-danger btn-delete ";
                                template += "m-btn btn-sm  m-btn--icon-only' ";
                                template += " data-id='" + data.id + "'>";
                                template += "<i class='la la-trash'></i></button>";
                            return template;
                        }
                    }

                ]
            },
            init: function () {
                datatable.competitions.object = $("#data-table").DataTable(datatable.competitions.options);
                datatable.competitions.events();
            },
            reload: function () {
                datatable.competitions.object.ajax.reload();
            },
            events: function () {
                $('#data-table').on('click', '.btn-edit', function (e) {
                    var id = $(this).data('id');
                    form.edit.show(id);
                });
                $('#data-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    form.delete(id);
                });
                $('#data-table').on('click', '.btn-detail', function (e) {
                    var id = $(this).data("id");
                    window.location.href = `/concursos/${id}/detalle`
                });
                $('.btn-addCompetition').on('click', function (e) {
                    form.create.show();
                });
            }
        },
        init: function () {
            datatable.competitions.init();
        }
    };
    var form = {
        create: {
            object: $("#add-form").validate({
                rules: {
                    ExternalLink: {
                        url : true
                    }
                },
                submitHandler: function (formElements, e) {
                    e.preventDefault();
                    $("#btn-create").addLoader();
                    mApp.block("#add_competition_modal");
                    $.ajax({
                        type: 'POST',
                        url: ("/concursos/agregar").proto().parseURL(),
                        data: $("#add-form").serialize()
                    }).done(function () {
                        $("#add_competition_modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        datatable.competitions.reload();
                        form.create.clear();
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#add_form_msg").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#add_competition_modal");
                        $("#btn-create").removeLoader();
                    });
                }
            }),
            show: function () {
                $("#add_competition_modal").modal("toggle");
                $("#add_competition_modal").one("hidden.bs.modal",
                    function (e) {
                        form.create.clear();
                    });
            },
            clear: function () {
                $("#Add_StartDate").datepicker('update', '');
                $("#Add_EndDate").datepicker('update', '');
                form.create.object.resetForm();
            }
        },
        edit: {
            object: $("#edit-form").validate({
                rules: {
                    ExternalLink: {
                        url: true
                    }
                },
                submitHandler: function (formElements, e) {
                    e.preventDefault();
                    $("#btn-edit").addLoader();

                    mApp.block("#edit_competition_modal");
                    $.ajax({
                        type: 'POST',
                        url: ("/concursos/editar").proto().parseURL(),
                        data: $("#edit-form").serialize()
                    }).done(function () {
                        $("#edit_competition_modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.create, _app.constants.toastr.title.success);
                        datatable.competitions.reload();
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (error.responseText !== null && error.responseText !== "") $("#edit_form_msg_txt").html(error.responseText);
                        else $("#edit_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#edit_form_msg").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#edit_competition_modal");
                        $("#btn-edit").removeLoader();
                    });
                }
            }),
            load: function (id) {
                $.ajax({
                    url: `/concursos/${id}/get`.proto().parseURL(),
                    type: 'GET'
                }).done(function (data) {
                    $("#edit-form input[name='Id']").val(data.id);
                    $("#edit-form textarea[name='Title']").val(data.title);
                    $("#Edit_PublishDate").datepicker('update', data.publishDate);
                    $("#Edit_State").val(data.state).trigger("change");
                    $("#Edit_Type").val(data.type).trigger("change");     
                    $("#Edit_ExternalLink").val(data.externalLink);               
                });
            },
            show: function(id){
                $("#edit_competition_modal").modal("toggle");
                $("#edit_competition_modal").one("shown.bs.modal",
                    function (e) {
                        form.edit.load(id);
                    });
                $("#edit_competition_modal").one("hidden.bs.modal",
                    function (e) {
                        form.edit.clear();
                    });
            },
            clear: function(){
                form.edit.object.resetForm();
            }
        },
        delete: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "El concurso será eliminado.",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarlo",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: (`/concursos/eliminar`).proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "El concurso ha sido eliminada con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.competitions.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "El concurso tiene data relacionada"
                                });
                            }
                        });
                    });
                },
                allowOutsideClick: () => !swal.isLoading()
            });
        }
    };
    var datepicker = {
        init: function () {
            $("#Add_PublishDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            });       
            $("#Edit_PublishDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            });
        }
    };
    var select2 = {
        init: function () {
            this.competitionTypes.init();
            this.competitionStates.init();
        },
        competitionTypes: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: ("/tipo-concursos/get").proto().parseURL()
                }).done(function (result) {
                    $("#Add_Type").select2({
                        data: result,
                        dropdownParent: $("#add_competition_modal")
                    });
                    $("#Edit_Type").select2({
                        data: result,
                        dropdownParent: $("#edit_competition_modal")
                    });
                });
            }
        },
        competitionStates: {
            init: function () {
                this.load();
            },
            load: function () {
                $.ajax({
                    url: ("/estado-concursos/get").proto().parseURL()
                }).done(function (result) {
                    $("#Add_State").select2({
                        data: result,
                        dropdownParent: $("#add_competition_modal")
                    });
                    $("#Edit_State").select2({
                        data: result,
                        dropdownParent: $("#edit_competition_modal")
                    });
                });
            }
        }
    };
    return {
        init: function () {
            datepicker.init();
            datatable.init();
            select2.init();
        }
    }
}();

$(function () {
    InitApp.init();
});