const Datatable = function () {
    const id = "#users-datatable";
    let datatable;

    $.fn.dataTable.ext.errMode = function (settings, helpPage, message) {
        $("#users-datatable_wrapper").hide();
    };

    let options = {
        ajax: {
            url: `/usuario/evaluacion-desemepenio/get`.proto().parseURL(),
            data: function (data, settings) {
                data["searchValue"] = $("#search").val();
                data.roleId = $("#RoleId").val();
            },
            complete: function (e) {
                if (e.responseJSON.error != null) {
                    $("#datatable_msg_txt").html(e.responseJSON.error);
                    $("#datatable_msg").removeClass("m--hide").show();
                }
            }
        },
        ordering: false,
        pageLength: 10,
        lengthChange: true,
        columns: [         
            {
                data: "toUserName",
                title: "Cod. Docente"
            },
            {
                data: "toUserFullname",
                title: "Docente a Evaluar"
            },
            {
                data: "academicDepartment",
                title: "Departamento Académico"
            },
            //{
            //    data: "score",
            //    title: "Calificación",
            //    className: "text-center",
            //    orderable: false,
            //    render: function (data, type, row) {
            //        return row.evaluation != null ? row.evaluation.value : "No Calificado";
            //    }
            //},
            {
                data: "options",
                title: "Opciones",
                className: "text-center",
                orderable: false,
                render: function (data, type, row) {
                    if (row.evaluation != null) {
                        return "<button data-id='" + row.toUserId + "' class='btn btn-brand btn-sm m-btn m-btn--icon' disabled>Calificado</button>";
                    }
                    else {
                        return "<button data-touser='" + row.toUserId + "' class='btn btn-brand btn-sm m-btn m-btn--icon btn-qualify'>Calificar</button>";
                    }
                }
            }
        ]
    };

    var events = {
        init: function () {
            $(id).on("click", ".btn-qualify", function () {
                var dataFromRole = $("#RoleId").val();
                var dataToUser = $(this).data("touser");
                window.location.href = `/usuario/evaluacion-desemepenio/${dataFromRole}/encuesta/${dataToUser}`;
            });
        }
    };

    var loadSelect = function () {

        $.when(
            $.ajax({
                url: (`/usuario/evaluacion-desemepenio/get/roles`).proto().parseURL()
            })
        ).then(function (data) {
            $("#RoleId").select2({
                placeholder: "Seleccione una escuela",
                minimumResultsForSearch: -1,
                allowClear: false,
                data: data.items
            });
            datatable = $(id).DataTable(options);
            events.init();
            $("#RoleId").on("change", function (e) {
                datatable.ajax.reload();
                events.init();
            });
        });
    };

    return {
        init: function () {
            loadSelect();
        },
        reload: function () {
            datatable.ajax.reload();
        }
    };
}();

$(function () {
    Datatable.init();
});