var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: {
                serverSide: false,
                ajax: {
                    url: `/admin/matricula-verano/${$('#SectionId').val()}/editar/get-alumnos`.proto().parseURL(),
                    type: "GET",
                    dataSrc: ""
                },
                columns: [
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "academicYear",
                        title: "Ciclo"
                    },
                    {
                        data: "name",
                        title: "Estudiante"
                    },
                    {
                        data: "program",
                        title: "Programa Académico"
                    },
                    {
                        data: "try",
                        title: "Intento"
                    },
                    {
                        data: null,
                        title: "Remover",
                        orderable: false,
                        width: "50",
                        render: function (data) {
                            return '<button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="' + data.id + '"><i class="la la-trash"></i></button>';
                        }
                    }
                ]
            },
            init: function () {
                datatable.students.object = $("#data-table").DataTable(datatable.students.options);

                datatable.students.object.on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    form.delete.confirmation(id);
                });
            },
            reload: function () {
                datatable.students.object.ajax.reload();
            }
        }
    };

    var print = {
        init: function () {
            $("#btn-imprimir").on("click", function () {
                $(this).addLoader();
                var url = `/reporte/matricula-alumnos/seccion/${$('#SectionId').val()}/matriculados/pdf`;

                window.open((url).proto().parseURL(), "_blank");
                $(this).removeLoader();
            });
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

                    }).done(function () {
                        $(".m-alert").addClass("m--hide");

                        $("#search").empty();

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        datatable.students.reload();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#create-form-alert-txt").html(error.responseText);
                        else $("#create-form-alert-txt").html(_app.constants.ajax.message.error);

                        $("#create-form-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#create-form");
                    });
                }
            })
        },
        delete: {
            confirmation: function (id) {
                swal({
                    title: "¿Está seguro?",
                    text: "El estudiante será removido de la sección",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Si, removerlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar"
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            url: "/admin/matricula-verano/editar/remover-alumno",
                            type: "POST",
                            data: {
                                id: id
                            },
                            success: function () {
                                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                datatable.students.reload();
                            },
                            error: function () {
                                toastr.error(_app.constants.toastr.message.error, _app.constants.toastr.title.error);
                            }
                        });
                    }
                });
            }
        }
    };

    return {
        init: function () {
            print.init();
            datatable.students.init();
        }
    };
}();

var Search = function () {
    var select = {
        search: {
            init: function () {
                $("#search").select2({
                    width: "100%",
                    placeholder: "Buscar...",
                    ajax: {
                        url: "/admin/matricula-verano/buscar-alumno".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                term: params.term,
                                sectionId: $('#SectionId').val(),
                                page: params.page
                            };
                        },
                        processResults: function (data, params) {
                            return {
                                results: data.items
                            };
                        },
                        cache: true
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                });

                //$("#search").on("change", function () {
                //    var id = $("#search").val();
                //    window.location.href = `/academico/alumnos/informacion/${id}`.proto().parseURL();
                //});

                //$('.select2-results__option').on('keydown', function (e) {
                //    console.log("entro");
                //    if (e.keyCode === 13) {
                //        alert('Enter key');
                //    }
                //});
            }
        }
    };

    return {
        init: function () {
            select.search.init();
        }
    };
}();


$(function () {
    InitApp.init();

    Search.init();
});