var enrolledStudents = function () {

    var datatable = {
        object: null,
        options: { //getSimpleDataTableConfiguration({
            ajax: {
                type: "GET",
                dataType: "JSON",
                url: `/admin/reporte_matriculados/getEnrolledByModality`.proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.termId = $("#term_select").val();
                    data.careerId = $("#career_select").val();
                    data.academicYear = $("#academicyear_select").val();
                }
            },
            serverSide:false,
            //url: `/admin/reporte_matriculados/getEnrolledByModality`.proto().parseURL(),
            //data: function (data) {
            //    delete data.columns;
            //    data.termId = $("#term_select").val();
            //    data.careerId = $("#career_select").val();
            //},
            orderable: false,
            pageLength: 20,
            columns: [
                {
                    data: "groupingName",
                    title: "group"
                },
                {
                    data: "courseCode",
                    orderable: false,
                    title: "Cod"
                },
                //{
                //    data: "academicYear",
                //    orderable: false,
                //    title: "Semestre"
                //},
                {
                    data: "courseName",
                    orderable: false,
                    title: "Nombre Curso"
                },
                {
                    data: "regular",
                    orderable: false,
                    title: "Reg"
                },
                {
                    data: "third",
                    orderable: false,
                    title: "3ra"
                },
                {
                    data: "fourth",
                    orderable: false,
                    title: "4ta"
                },
                {
                    data: "fifth",
                    orderable: false,
                    title: "5ta"
                },
                {
                    data: "sixth",
                    orderable: false,
                    title: "6ta"
                },
                {
                    data: "seventh",
                    orderable: false,
                    title: "7ma"
                },
                {
                    data: "eighth",
                    orderable: false,
                    title: "8va"
                },
                {
                    data: "observed",
                    orderable: false,
                    title: "Obs"
                },
                {
                    data: "dir",
                    orderable: false,
                    title: "Dir"
                },
                {
                    data: "esp",
                    orderable: false,
                    title: "Esp"
                },
                {
                    data: "total",
                    orderable: false,
                    title: "Total"
                },
            ],
            rowGroup: {
                dataSrc: 'groupingName'
            },
            columnDefs: [
                {
                    visible: false,
                    targets: 0
                }
            ],
        },
        reloadTable: function () {
            if (datatable.object === null) {
                datatable.object = $("#datatable_report").DataTable(datatable.options);
            } else {
                datatable.object.ajax.reload();
            }
        }
    };

    var select2 = {
        init: function () {
            this.terms.init();
            this.careers.init();
        },
        terms: {
            init: function () {
                select2.terms.events();
                select2.terms.load();
            },
            load: function () {
                $.ajax({
                    url: `/periodos/get`.proto().parseURL()
                }).done(function (result) {
                    $("#term_select").select2({
                        data: result.items
                    });
                    if (result.selected !== null) {
                        $("#term_select").val(result.selected).trigger('change', [true]);
                    }
                });
            },
            events: function () {
                $("#term_select").on('change', function (e, state) {
                    if (typeof state != 'undefined' && state) {
                        return false;
                    }
                });
            }
        },
        careers: {
            init: function () {
                select2.careers.events();
                select2.careers.load();
            },
            load: function () {
                $.ajax({
                    url: `/carreras/get`.proto().parseURL()
                }).done(function (result) {
                    $("#career_select").select2({
                        data: result.items
                    }).trigger('change');
                });
            },
            events: function () {
                $("#career_select").on('change', function (e, state) {
                    if (typeof state != 'undefined' && state) {
                        return false;
                    }
                    $("#curriculum_select").prop('disabled', false);
                });
            }
        },
    };

    return {
        init: function () {
            select2.init();
            $("#btn-apply").on('click', function () {
                var termId = $("#term_select").val();
                var careerId = $("#career_select").val();
                if (termId == null || careerId == null) {
                    toastr.error("Todos los campos son obligatorios", _app.constants.toastr.title.error);
                    return;
                } else {
                    datatable.reloadTable();
                }
            });
            $(".report").on('click', function () {
                var termId = $("#term_select").val();
                var careerId = $("#career_select").val();
                if (termId != null && careerId != null) {
                    $(this).addLoader();
                    var url = "/admin/reporte_matriculados/getEnrolledByModalityPDF?termId=" + termId + "&careerId=" + careerId;

                    window.open((url).proto().parseURL(), "_blank");
                    $(this).removeLoader();
                } else {
                    toastr.error("Todos los campos son obligatorios", _app.constants.toastr.title.error);
                }
            });
        }
    };
}();

$(function () {
    enrolledStudents.init();
});