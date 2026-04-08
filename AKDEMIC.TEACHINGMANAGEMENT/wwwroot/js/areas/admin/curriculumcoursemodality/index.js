var InitApp = function () {

    var datatable = {
        curriculum: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/modalidad-cursos/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search").val();
                        data.faculty = $("#faculty_select").val();
                        data.career = $("#career_select").val();
                        data.termId = $("#TermId").val();
                    }
                },
                columns: [
                    {
                        data: "faculty",
                        title: "Facultad"
                    },
                    {
                        data: "career",
                        title: "Escuela"
                    },
                    {
                        data: "year",
                        title: "Plan"
                    },
                    {
                        data: "creationresolution",
                        title: "Res. Creación",
                        orderable: false
                    },
                    {
                        data: "aproberesolution",
                        title: "Res. Aprobación",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Estado",
                        width: "70px",
                        orderable: false,
                        render: function (data) {

                            if (data.isNew) return "Nuevo";

                            if (data.isActive) return "Activo";

                            return "Inactivo";
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        width: "180px",
                        orderable: false,
                        render: function (data) {
                            var termId = $("#TermId").val();
                            var url = `/admin/modalidad-cursos/detalle/${data.id}/${termId}`.proto().parseURL();
                            return `<a href="${url}" class="btn btn-info btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Definir modalidades </span></span></a>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var select = {
        career: {
            init: function () {
                $("#career_select").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/carreras/get/v2`).proto().parseURL(),
                    },
                    allowClear: true,
                    disabled: false,
                    minimumInputLength: 0,
                    placeholder: "Seleccione escuela..."
                });

                select.career.events();
            },
            events: function () {
                $("#career_select").on("change", function () {
                    datatable.curriculum.reload();
                });
            }
        },
        init: function () {
            select.career.init();
        }
    };

    return {
        init: function () {
            datatable.curriculum.init();
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});