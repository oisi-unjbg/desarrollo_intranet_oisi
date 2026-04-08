var Tutor = function () {

    var tutorsDatatable = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        order: [1, 'asc'],
        ajax: {
            url: "/coordinador/tutores/get".proto().parseURL(),
            data: function (d) {
                d.type = $("#type-filter").val();
                d.hastutoring = $("#hastutoring-filter").val();
                d.termId = $("#select_term").val();
                d.search = $("#search").val().toUpperCase();
            }
        },
        columns: [
            {
                title: "Foto",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    if (row.picture)
                        tmp += `<img src="${"/imagenes/" + row.picture}" width="50px" />`;
                    else
                        tmp += `<img src="/images/demo/user.png" width="50px" />`;
                    return tmp;
                }
            },
            { title: "Nombre", data: "fullName" },
            { title: "DNI", data: "dni" },
            { title: "Escuela Profesional", data: "career" },
            { title: "Usuario", data: "userName" },
            { title: "Tipo", data: "type" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.userId}" class="btn btn-info btn-sm m-btn m-btn--icon btn-detail">`;
                    tmp += `<span><i class="la la-eye"></i><span>Ver Detalle</span></span></button> `;
                    tmp += `<button data-id="${row.userId}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete">`;
                    tmp += `<span><i class="la la-trash"></i><span>Eliminar</span></span></button>`;
                    return tmp;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            if (tutorsDatatable === null) {
                tutorsDatatable = $(".tutors-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                tutorsDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            tutorsDatatable.on("click", ".btn-detail", function () {
                var id = $(this).data("id");
                location.href = `/coordinador/tutores/${id}/detalle`.proto().parseURL();
            });

            tutorsDatatable.on("click", ".btn-delete", function () {
                var id = $(this).data("id");
                swal({
                    title: "¿Está seguro?",
                    text: "El tutor será eliminado permanentemente",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, eliminarlo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    cancelButtonText: "Cancelar",
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/coordinador/tutores/eliminar/post`.proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    tutorsDatatable.ajax.reload();
                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "El tutor ha sido eliminado con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: errormessage.responseText
                                    });
                                }
                            });
                        });
                    }
                });
            });
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.init();
            });
        }
    };

    var select = {
        init: function () {
            this.type.init();
            this.hastutoring.init();
            this.term.init();
        },
        type: {
            init: function () {
                $(".select2-type")
                    .select2({});
                $("#type-filter")
                    .on("change", function () {
                        datatable.init();
                    }).select2({
                    }).trigger("change");
            }
        },
        hastutoring: {
            init: function () {
                $(".select2-hastutoring")
                    .select2({});
                $("#hastutoring-filter")
                    .on("change", function () {
                        select.term.change();
                    }).select2({
                    });
            }
        },
        term: {
            init: function () {
                $("#select_term").select2({
                });
            },
            change: function () {
                $.ajax({
                    url: "/api/periodos/get".proto().parseURL()
                }).done(function (result) {
                    $("#select_term").select2({
                        data: result.items
                    });
                    if (result.selected !== null) $("#select_term").val(result.selected).trigger("change.select2");
                    $("#select_term").on("change", function () {
                        datatable.init();
                    }).trigger("change");
                });
            },
        }
    }
    return {
        init: function () {
            select.init();
            search.init();
            datatable.init();
        }
    }
}();

$(function () {
    Tutor.init();
});