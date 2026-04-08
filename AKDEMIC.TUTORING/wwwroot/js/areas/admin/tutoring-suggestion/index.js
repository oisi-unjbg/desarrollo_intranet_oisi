var TutoringProblem = function () {

    var suggestionsDatatable = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/admin/sugerencias/get".proto().parseURL(),
            data: function (d) {
                d.role = $("#roles_filter").val();
                d.status = $("#status").val();
                d.search = $("#search").val().toUpperCase();
            }
        },
        order: [[2, 'desc']],
        columns: [
            { title: "Usuario", data: "user.fullName" },
            { title: "Título", data: "title" },
            { title: "Realizado", data: "createdAt" },
            { title: "Escuela Profesional", data: "career" },
            { title: "Estado", data: "status" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit">`;
                    tmp += `<span><i class="la la-eye"></i><span>Ver Detalle</span></span></button> `;
                    return tmp;
                }
            }
        ]
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.init();
            });
        }

    };
    var datatable = {
        init: function () {
            if (suggestionsDatatable === null) {
                suggestionsDatatable = $(".suggestions-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                suggestionsDatatable.ajax.reload();
            }
        },
        initEvents: function () {
            suggestionsDatatable.on("click", ".btn-edit", function () {
                let id = $(this).data("id");
                form.edit.load(id);
            });
        }
    };

    var form = {
        edit: {
            load: function (id) {
                mApp.blockPage();
                $.ajax({
                    url: `/admin/sugerencias/${id}/get`.proto().parseURL()
                }).always(function () {
                    mApp.unblockPage();
                })
                    .done(function (result) {
                        $("#Title").val(result.title);
                        $("#User").val(result.user.fullName);
                        $("#Message").val(result.message);
                        $("#add-modal").modal("show");
                        datatable.init();
                    })
                    .fail(function () {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    });
            }
        }
    };

    var select2 = {
        init: function () {
            this.roles.init();
            this.status.init();
        },
        roles: {
            init: function () {
                $(".select2-roles")
                    .on("change", function () {
                        datatable.init();
                    })
                    .select2({
                        placeholder: "Rol",
                        allowClear: true
                    })
                    .trigger("change");
            }
        },
        status: {
            init: function () {
                $(".select2-status")
                     .on("change", function () {
                         datatable.init();
                     })
                    .select2({
                        placeholder: "Estado",
                        allowClear: true
                    })
                    .trigger("change");
            }
        }
            
    }

    return {
        init: function () {
            select2.init();
            search.init();
        }
    }
}();

$(function () {
    TutoringProblem.init();
});