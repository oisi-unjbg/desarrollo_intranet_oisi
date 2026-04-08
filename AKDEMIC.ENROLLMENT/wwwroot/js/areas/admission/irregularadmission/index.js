var CareerTable = function () {
    var datatable;
    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: "/admision/no-regular/postulantes/get".proto().parseURL()
                }
            }
        },
        columns: [
            {
                field: "dni",
                title: "DNI"
            },
            {
                field: "name",
                title: "Postulante"
            },
            {
                field: "career",
                title: "Escuela Profesional"
            },
            {
                field: "admissionType",
                title: "Modalidad"
            },
            {
                field: "accepted",
                title: "Estado",
                template: function (row) {
                    if (row.accepted) return '<span class="m-badge m-badge--success m-badge--wide">Admitido</span>';
                    else return '<span class="m-badge m-badge--danger m-badge--wide">No admitido</span>';
                }
            },
            {
                field: "options",
                title: "Opciones",
                template: function (row) {
                    return '<button data-id="' + row.id + '" class="btn btn-success btn-sm m-btn m-btn--icon m-btn--icon-only m-btn--pill approve" title="Admitir"><i class="la la-check"></i></button> <button data-id="' + row.id + '" class="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only m-btn--pill disapprove" title="No admitir"><i class="la la-close"></i></button>';
                }
            }
        ]
    }

    var changeState = function (id, state) {

        mApp.block(".m-content");

        $.ajax({
            url: "/admision/no-regular/estado".proto().parseURL(),
            type: "POST",
            data: {
                id: id,
                state: state
            }
        }).done(function () {
            datatable.reload();
            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
        }).fail(function () {
            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
            }).always(function () {
                mApp.unblock(".m-content");
            });
    };

    var loadDatatable = function () {
        options.data.source.read.url = ("/admision/no-regular/postulantes/get/" + $("#career_list").val() + "/" + $("#admissiontype_list").val()).proto().parseURL();
        console.log("entro");
        if (datatable !== undefined) datatable.destroy();

        datatable = $(".m-datatable").mDatatable(options);

        $(".m-datatable")
            .on("click", ".approve", function () {
                var id = $(this).data("id");
                changeState(id, true);
            })
            .on("click", ".disapprove", function () {
                var id = $(this).data("id");
                changeState(id, false);
            });
    }

    var loadCareerSelect = function () {
        return $.ajax({
            url: "/admision/no-regular/carreras/get".proto().parseURL()
        }).done(function (data) {
            $("#career_list").select2({
                data: data.items,
                minimumResultsForSearch: 10
            }).on("change", function (e) {
                console.log("cambio 1");
                loadDatatable();
            });
        });
    }

    var loadAdmissionTypeSelect = function () {
        return $.ajax({
            url: "/admision/no-regular/modalidades/get".proto().parseURL()
        }).done(function (data) {
            $("#admissiontype_list").select2({
                data: data.items,
                minimumResultsForSearch: 10
            }).on("change", function (e) {
                console.log("cambio 2");
                loadDatatable();
            });
        });
    }

    var initializer = function () {
        $.when(loadCareerSelect(), loadAdmissionTypeSelect()).done(function () {
            loadDatatable();
        });
    }

    return {
        init: function () {
            initializer();
        }
    }
}();

jQuery(document).ready(function () {
    CareerTable.init();
});