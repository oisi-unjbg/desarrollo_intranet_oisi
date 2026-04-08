var teachercourse = function() {
    var datatable = {
        object: null,
        options: {
            ajax: {
                url: "/admin/asignar-carga/get-profesores",
                type: "GET",
                dataType: "JSON",
                data: function (data) {
                    data.academicDepartmentId = $("#select2_academic_department").val();
                    data.searchValue = $("#search").val();
                }
            },
            columns: [
                {
                    data: "userName",
                    title : "Código"
                }, 
                {
                    data: "fullName",
                    title: "Nombre"
                },
                {
                    data: "dedication",
                    title : "Dedicación"
                },
                {
                    data: "condition",
                    title: "Condición"
                },
                {
                    data: null,
                    title: "Opciones",
                    orderable: false,
                    render: function (row) {
                        var tmp = "";
                        tmp += '<button data-id="' +row.userId +'" class="btn btn-brand btn-sm m-btn m-btn--icon btn-assign" title="Asignar"><span><i class="la la-cog"></i><span>Asignar</span></span></button>';
                        return tmp;
                    }
                }
            ],
          
        },
        events: {
            reload: function () {
                datatable.object.ajax.reload();
            },
            search: function () {
                $("#search").doneTyping(function () {
                    datatable.events.reload();
                });
            },
            onAssign: function () {
                $("#table_teachers").on("click", ".btn-assign", function () {
                    var teacherId = $(this).data("id");
                    window.location.href = `/admin/asignar-carga/profesor/${teacherId}/secciones-asignadas`;
                });
            },
            init: function () {
                this.search();
                this.onAssign();
            }
        },
        init: function () {
            datatable.object = $("#table_teachers").DataTable(datatable.options);
            datatable.events.init();
        }
    };

    var select2 = {
        events: {
            load: function () {
                $.ajax({
                    url: "/get-departamentos-academicos/v2"
                })
                    .done(function (data) {
                        $("#select2_academic_department").select2({
                            data: data,
                            allowClear: true,
                            placeholder: "Seleccionar departamento académico."
                        });
                    });
            },
            onChange: function () {
                $("#select2_academic_department").on("change", function () {
                    datatable.events.reload();
                });
            },
            init: function () {
                this.load();
                this.onChange();
            }
        },
        init: function () {
            select2.events.init();
        }
    };

    return {
        init: function () {
            datatable.init();
            select2.init();
        }
    };

}();

$(function () {
    teachercourse.init();
});

