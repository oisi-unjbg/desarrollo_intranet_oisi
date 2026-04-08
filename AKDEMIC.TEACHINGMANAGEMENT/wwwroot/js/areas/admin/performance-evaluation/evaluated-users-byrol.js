const Datatable = function () {
    const id = "#users-datatable";
    const templateId = $("#templateId").val();
    const careerId = $("#careerId").val();
    var userId = $("#userId").val();

    let datatable;

    const options = {
        ajax: {
            data: function (data, settings) {
                data["searchValue"] = $("#search").val();
            },
            url: `/admin/evaluacion-desempenio/usuarios-evaluados/rol/${templateId}/usuario/${userId}/get`.proto().parseURL(),
            type: "GET"
        },
        ordering: false,
        pageLength: 10,
        lengthChange: true,
        columns: [
            {
                data: "toRoleName",
                title: "Rol"
            },
            {
                data: "toUserName",
                title: "Usuario"
            },
            {
                data: "options",
                title: "Opciones",
                className: "text-center",
                orderable: false,
                render: function (data, type, row) {
                    return "<button data-role='" + row.toRoleId + "' data-user='" + row.toUserId + "' class='btn btn-brand btn-sm m-btn m-btn--icon btn-result'>Resultado</button>";
                }
            }
        ]
    };

    var events = {
        init: function () {
            $(id).on("click", ".btn-result", function () {
                var role = $(this).data("role");
                var user = $(this).data("user");
                window.location.href = `/admin/evaluacion-desempenio/usuarios-evaluados/${templateId}/${role}/detalle/${user}/escuela/${careerId}`;
            });
        }
    };

    var loadDatatable = function () {
        $("#search").doneTyping(function () {
            datatable.ajax.reload();
        });
        datatable = $(id).DataTable(options);
        events.init();
    };

    return {
        init: function () {
            loadDatatable();
        },
        reload: function () {
            datatable.ajax.reload();
        }
    };
}();

$(function () {
    Datatable.init();
});