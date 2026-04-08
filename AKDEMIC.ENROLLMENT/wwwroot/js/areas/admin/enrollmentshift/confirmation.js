var InitApp = function () {

    var datatable = {
        object: null,
        options: {
            data: {
                source: {
                    read: {
                        method: "GET",
                        url: `/admin/turno-matricula/get/${$("#EnrollmentShiftId").val()}`.proto().parseURL()
                    }
                }
            },
            sortable: false,
            pagination: false,
            columns: [
                {
                    field: "faculty",
                    title: "Facultad"
                },
                {
                    field: "career",
                    title: "Escuela Profesional"
                },
                {
                    field: "students",
                    title: "Estudiantes",
                    textAlign: "center",
                    width: 100
                },
                {
                    field: "startDatetime",
                    title: "Inicio de matrícula",
                    template: function(row) {
                        return row.startDatetime != null ? row.startDatetime : "---";
                    }
                },
                {
                    field: "endDatetime",
                    title: "Fin de matrícula",
                    template: function (row) {
                        return row.endDatetime != null ? row.endDatetime : "---";
                    }
                }
            ]
        },
        init: function() {
            datatable.object = $(".m-datatable").mDatatable(datatable.options);
        }
    }

    var form = {
        init: function() {
            $("#confirmForm").validate({
                submitHandler: function(e) {
                    swal({
                        title: "Generación de turnos de matrícula",
                        text: "Se procederá a generar los turnos de matrícula en base a las fechas indicadas. Las fechas no podrán ser modificadas posteriormente.",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Generar turnos",
                        confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                e.submit();
                            });
                        },
                        allowOutsideClick: () => !swal.isLoading()
                    });
                }
            });
        }
    }

    return {
        init: function () {
            datatable.init();
            form.init();
        }
    }
}();

jQuery(document).ready(function () {
    InitApp.init();
});
