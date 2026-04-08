var InitApp = function () {
    var dependencies = {};
    var datatable = {
        conceptdistribution: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/admin/distribucion-conceptos/datatable/get`.proto().parseURL(),
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Nombre",
                        data: "name"
                    },
                    {
                        title: "N° de Divisiones",
                        data: "divisions"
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
            }),
            init: function () {
                datatable.conceptdistribution.object = $("#data-table").DataTable(datatable.conceptdistribution.options);
                datatable.conceptdistribution.events();
            },
            reload: function () {
                datatable.conceptdistribution.object.ajax.reload();
            },
            events: function () {
                $("#data-table").on('click', '.btn-edit', function () {
                    var id = $(this).data("id");
                    form.edit.load(id);
                });
                $("#data-table").on('click', '.btn-delete', function () {
                    var id = $(this).data("id");
                    form.delete(id);
                });
            }
        },
        init: function () {
            this.conceptdistribution.init();
        }
    };
    var select2 = {
        init: function(){
            this.dependencies.init();
        },
        dependencies: {
            init: function () {
                select2.dependencies.load();
            },
            load: function () {
                $.ajax({
                    url: "/centros-costo/get".proto().parseURL()
                }).done(function (data) {
                    dependencies = data.items;
                    //$(".select2-dependencies").select2({
                    //    data: data.items,
                    //    minimumResultsForSearch: 10
                    //});
                });
            }
        }
    };
    var form = {
        create: {
            object: $("#add-form").validate({
                submitHandler: function (e) {
                    $("#btnSave").addLoader();
                    var lstDistributions = [];
                    var dependencies = document.getElementsByClassName("add_dependency");
                    var weights = document.getElementsByClassName("add_weight");
                    if (dependencies.length < 1) {
                        toastr.error("Agregue por lo menos una dependencia más a la inicial", _app.constants.toastr.title.error);
                        $("#btnSave").removeLoader();
                        return;
                    }
                    for (var i = 0; i < dependencies.length; i++) {
                        if (dependencies[i].value === "") {
                            toastr.error("Campos vacíos", _app.constants.toastr.title.error);
                            $("#btnSave").removeLoader();
                            return;
                        }
                        if (weights[i].value === "") {
                            toastr.error("Campos vacíos", _app.constants.toastr.title.error);
                            $("#btnSave").removeLoader();
                            return;
                        }
                        var distribution = { dependencyId: dependencies[i].value, weight: weights[i].value };
                        lstDistributions.push(distribution);

                    }
                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: {
                            name: $("#add_name").val(),
                            firstWeight : $("#add_first_weight").val(),
                            distributions: lstDistributions
                        }
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.conceptdistribution.reload();
                        form.create.clear();
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        $("#btnSave").removeLoader();
                        if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                        else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#add_form_msg").removeClass("m--hide").show();
                    });
                }
            }),
            show: function () {
                $("#btnSave").removeLoader();
                $("#add_modal").modal("toggle");
            },
            clear: function () {
                $("#add_form_msg").css("display", "none");
                $('#add_distributions').empty();
                form.create.object.resetForm(); 
            },
        },
        delete: function (id) {
            swal({
                title: "¿Está seguro?",
                text: "La Distribución se eliminará",
                type: "warning",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminarla",
                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                cancelButtonText: "Cancelar",
                showLoaderOnConfirm: true,
                preConfirm: () => {
                    return new Promise((resolve) => {
                        $.ajax({
                            url: ("/admin/distribucion-conceptos/eliminar").proto().parseURL(),
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function (result) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "La pregunta ha sido eliminada con exito",
                                    confirmButtonText: "Excelente"
                                }).then(datatable.conceptdistribution.reload());
                            },
                            error: function (errormessage) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Entendido",
                                    text: "La Pregunta presenta información relacionada"
                                });
                            }
                        });
                    });
                },
                allowOutsideClick: () => !swal.isLoading()
            });
        },
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (e) {
                    $("#btnEdit").addLoader();
                    var lstDistributions = [];
                    var dependencies = document.getElementsByClassName("edit_dependency");
                    var weights = document.getElementsByClassName("edit_weight");
                    if (dependencies.length < 1) {
                        toastr.error("Agregue por lo menos una dependencia más a la inicial", _app.constants.toastr.title.error);
                        $("#btnEdit").removeLoader();
                        return;
                    }
                    for (var i = 0; i < dependencies.length; i++) {
                        if (dependencies[i].value === "") {
                            toastr.error("Campos vacíos", _app.constants.toastr.title.error);
                            $("#btnEdit").removeLoader();
                            return;
                        }
                        if (weights[i].value === "") {
                            toastr.error("Campos vacíos", _app.constants.toastr.title.error);
                            $("#btnEdit").removeLoader();
                            return;
                        }
                        var distribution = { dependencyId: dependencies[i].value, weight: weights[i].value };
                        lstDistributions.push(distribution);
                    }

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: {
                            id : $("#edit_id").val(),
                            name: $("#edit_name").val(),
                            firstWeight: $("#edit_first_weight").val(),
                            distributions: lstDistributions
                        }
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.conceptdistribution.reload();
                        form.edit.clear();
                    }).fail(function (error) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        $("#btnEdit").removeLoader();
                        if (error.responseText !== null && error.responseText !== "") $("#edit_form_msg_txt").html(error.responseText);
                        else $("#edit_form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#edit_form_msg").removeClass("m--hide").show();
                    });
                }
            }),
            show: function(){
                $("#btnEdit").removeLoader();
                $("#edit_modal").modal("toggle");
            },
            load: function (id) {
                form.edit.show();
                $.ajax({
                    url: `/admin/distribucion-conceptos/${id}/detail`.proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#edit_name").val(result.name);
                    $("#edit_id").val(result.id);
                    $("#edit_first_weight").val(result.firstWeight);
                    for (var i = 0; i < result.distributions.length; i++) {
                        var htmldata =
                            '<div class="form-group row">' +
                               '<div class="col-7" style="display:flex;">' +
                                   '<select class="form-control m-select2 edit_dependency select2-dependencies" required></select>' +
                               '</div>' +
                               '<div class="col-4" style="display:flex;">' +
                                   `<input class="form-control m-input edit_weight" value="${result.distributions[i].weight}" type="number" placeholder="Peso" style="margin-right: 10px;" required>` +
                               '</div>' +
                               '<button class="btn btn-danger btn-sm m-btn--icon delete-distribution" style="margin-left:-15px" type="button" onclick="this.parentNode.outerHTML = \'\';"><span><i class="la la-trash"></i></span></button>' +
    '                       </div>';
                        $("#edit_distributions").append(htmldata);

                        $(".select2-dependencies").select2({
                            data: dependencies,
                            dropdownParent: $("#edit_modal"),
                            minimumResultsForSearch: 10
                        });
                        $("#edit-form .select2-dependencies").last().val(result.distributions[i].dependencyId).trigger("change");
                    }

                });
            },
            clear: function () {
                $("#edit_form_msg").css("display", "none");
                $('#edit_distributions').empty();
                form.edit.object.resetForm();
            }
        },
        init: function () {
            this.events();
        },
        events: function () {
            $("#add_modal").on("hidden.bs.modal", function (e) {
                form.create.clear();
            });
            $("#edit_modal").on("hidden.bs.modal", function (e) {
                form.edit.clear();
            });
            $("#btn-add").on('click', function () {
                form.create.show();
            });
            $("#add-form .add-distribution").on('click', function () {
                var htmldata =
                     '<div class="form-group row">' +
                        '<div class="col-7" style="display:flex;">' +
                            '<select class="form-control m-select2 add_dependency select2-dependencies" required></select>' +
                        '</div>' +
                        '<div class="col-4" style="display:flex;">' +
                            '<input class="form-control m-input add_weight" type="number" placeholder="Peso" style="margin-right: 10px;" required>' +
                        '</div>' +
                        '<button class="btn btn-danger btn-sm m-btn--icon delete-distribution" style="margin-left:-15px" type="button" onclick="this.parentNode.outerHTML = \'\';"><span><i class="la la-trash"></i></span></button>' +
                    '</div>';
                $("#add_distributions").append(htmldata);
                $(".select2-dependencies").select2({
                    data: dependencies,
                    dropdownParent: $("#add_modal"),
                    minimumResultsForSearch: 10
                });
            });
            $("#edit-form .add-distribution").on('click', function () {
                var htmldata =
                     '<div class="form-group row">' +
                        '<div class="col-7" style="display:flex;">' +
                            '<select class="form-control m-select2 edit_dependency select2-dependencies" required></select>' +
                        '</div>' +
                        '<div class="col-4" style="display:flex;">' +
                            '<input class="form-control m-input edit_weight" type="number" placeholder="Peso" style="margin-right: 10px;" required>' +
                        '</div>' +
                        '<button class="btn btn-danger btn-sm m-btn--icon delete-distribution" style="margin-left:-15px" type="button" onclick="this.parentNode.outerHTML = \'\';"><span><i class="la la-trash"></i></span></button>' +
                    '</div>';
                $("#edit_distributions").append(htmldata);
                $(".select2-dependencies").select2({
                    data: dependencies,
                    dropdownParent: $("#edit_modal"),
                    minimumResultsForSearch: 10
                });
            });
        }

    };
    return {
        init: function () {
            datatable.init();
            form.init();
            select2.init();
        }
    };
}();

$(function () {
    InitApp.init();
});