var courses = function () {
    var datatable = {
        report: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/reportes/aulavirtual/get-cursos",
                    type: "GET",
                    data: function (data) {
                        data.course = $("#course").val();
                        data.careerId = $("#career_select").val();
                    }
                },
                ordering: false,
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
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "name",
                        title: "Nombre"
                    },
                    {
                        data: "cycle",
                        title: "Ciclo"
                    },
                    {
                        data: "sections",
                        title: "Secciones"
                    },
                    {
                        data: null,
                        orderable: false,
                        title: "Recursos",
                        render: function (data) {
                            return `<a href="/admin/reportes/aulavirtual/recursos/${data.id}" target="_blank" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only"><i class="la la-bars"></i></a>`;
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#courses_data").DataTable(this.options);
            }
        },
        init: function () {
            this.report.init();
        }
    };

    var select = {
        career: {
            load: function () {
                $.ajax({
                    url: `/admin/reportes/aulavirtual/escuelas`.proto().parseURL()
                }).then(function (data) {

                    $("#career_select").select2({
                        data: data.items,
                        allowClear: true
                    });

                    $("#career_select").on("change", function (e) {
                        datatable.report.reload();
                    });
                });
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            this.career.init();
        }
    };

    var events = {
        onSearchCourse: function () {
            $("#course").doneTyping(function () {
                datatable.report.reload();
            });
        },
        init: function () {
            this.onSearchCourse();
        }
    };

    return {
        init: function () {
            datatable.init();
            select.init();
            events.init();
        }
    };
}();

$(() => {
    courses.init();
});