var CareerTable = function () {

    var changeState = function (id, state) {

        mApp.block(".m-content");

        $.ajax({
            url: "/admision/no-ordinaria/estado".proto().parseURL(),
            type: "POST",
            data: {
                id: id,
                state: state
            }
        }).done(function () {
            datatable.postulants.reload();
            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
        }).fail(function (error) {
            toastr.error(error.responseText, _app.constants.toastr.title.error);
        }).always(function () {
            mApp.unblock(".m-content");
        });
    };

    var select = {
        career: {
            init: function () {
                $.ajax({
                    url: "/admision/no-ordinaria/carreras/get".proto().parseURL()
                }).done(function (data) {
                    $("#career_list").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    }).on("change", function (e) {
                        datatable.postulants.reload();
                    });
                });
            }
        },
        type: {
            init: function () {
                $.ajax({
                    url: "/admision/no-ordinaria/modalidades/get".proto().parseURL()
                }).done(function (data) {
                    $("#admissiontype_list").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    }).on("change", function (e) {
                        datatable.postulants.reload();

                    });
                });
            }
        },
        applicationterm: {
            init: function () {
                $.ajax({
                    url: ("/periodos-admision/get").proto().parseURL()
                }).done(function (data) {
                    $("#select_term").select2({
                        placeholder: "Procesos de admisión",
                        data: data.items,
                        selected: data.selected
                    })
                        .on("change", function () {
                            datatable.postulants.reload();
                        })
                        .val(data.selected)
                        .trigger("change");
                });
            }
        }
    };

    var datatable = {
        postulants: {
            object: null,
            options: {
                ajax: {
                    url: `/admision/no-ordinaria/postulantes/get`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        //delete data.columns;
                        data.careerId = $("#career_list").val();
                        data.typeId = $("#admissiontype_list").val();
                        data.search = $("#search").val();
                        data.applicationTermId = $("#select_term").val();
                    }
                },
                columns: [
                    {
                        data: "dni",
                        title: "Documento",
                        width: "70px"
                    },
                    {
                        data: "name",
                        title: "Postulante"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "admissionType",
                        title: "Modalidad"
                    },
                    {
                        data: null,
                        orderable: false,
                        title: "Estado",
                        width: "100px",
                        render: function (data) {
                            if (data.accepted) return '<span class="m-badge m-badge--success m-badge--wide">Admitido</span>';
                            else return '<span class="m-badge m-badge--danger m-badge--wide">No admitido</span>';
                        }
                    },
                    {
                        data: null,
                        orderable: false,
                        title: " ",
                        width: "80px",
                        render: function (data) {
                            return `<button data-id="${data.id}" class="btn btn-success btn-sm m-btn m-btn--icon m-btn--icon-only m-btn--pill approve" title="Admitir"><i class="la la-check"></i></button> `
                                + `<button data-id="${data.id}" class="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only m-btn--pill disapprove" title="No admitir"><i class="la la-close"></i></button>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $('#data-table')
                    .on('click', '.approve', function (e) {
                        var id = $(this).data("id");
                        changeState(id, true);
                    })
                    .on("click", ".disapprove", function () {
                        var id = $(this).data("id");
                        changeState(id, false);
                    });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.postulants.reload();
            });
        }
    };

    return {
        init: function () {
            select.career.init();
            select.type.init();
            select.applicationterm.init();
            datatable.postulants.init();
            search.init();
        }
    };
}();

$(function () {
    CareerTable.init();
});