var InitApp = function () {

    let datatable;
    const id = "#datatable";

    const options = {
        sPaginationType: "full_numbers",
        ordering: false,
        responsive: true,
        paging: true,
        processing: true,
        serverSide: true,
        language: language,
        "bProcessing": true,
        ajax: {
            url: "/reports/listConsolidated",
            data: function (data) {
                data.careerId = $("#careerId").val();
                data.teacherId = $("#teacherId").val();
                data.course = $("#course").val();
                data.section = $("#section").val();
                data.termId = $("#termId").val();

                delete data.serach;
                for (var i = 0; i < data.columns.length; i++) {
                    delete data.columns[i].search;
                    delete data.columns[i].orderable;
                    delete data.columns[i].searchable;
                }
            }
        },
        columns: [
            { data: "deparment" },
            { data: "courseCode" },
            { data: "courseName" },
            { data: "section" },
            { data: "teacher" },
            { data: "classes" },
            {
                "mRender": function (data, type, row) {
                    //$('.donwload-report').click(function () {
                    //    event.preventDefault();
                    //    var sectionId = $(this).data('id')
                    //    document.location.href = `/reports/VideoconferencesReport?sectionId=${sectionId}`;
                    //});
                    if (row.classes == 0)
                        return "";
                    return `<a target="_blank" href="/reports/VideoconferencesReport?sectionId=${row.sectionId}" class="fa fa-bars donwload-report" style="cursor: pointer;font-size:18px;margin-right: 5px;"></i></a>`;
                }
            }
        ],
        "lengthMenu": [[10, 25, 50, 100], [10, 25, 50, 100]]
    };

    const select = {
        init: function () {
            this.careers();
            this.teachers();
            this.terms();
        },
        careers: function () {
            $("#careerId").select2();
            $.ajax({
                url: "/carreras/get"
            }).done(function (data) {
                var option = new Option(_all, '', false, false);
                $('#careerId').append(option);
                $("#careerId").select2({
                    data: data
                });

                $("#careerId").on("change", function () {
                    $("#teacherId").empty();
                    var careerId = $("#careerId").val();
                    $.ajax({
                        url: `/carrera/docentes/${careerId}`
                    }).done(function (data) {
                        var option = new Option(_all, '', false, false);
                        $('#teacherId').append(option);
                        $("#teacherId").select2({
                            data: data
                        });
                    });
                });
            });
        },
        terms: function () {
            $("#termId").select2();
            $.ajax({
                url: `/periodos-academicos/get`
            }).done(function (data) {
                var option = new Option(_all, '', false, false);
                $('#termId').append(option);
                $("#termId").select2({
                    data: data
                });
            });
        },
        teachers: function () {
            $("#teacherId").select2();
            $.ajax({
                url: `/carrera/docentes`
            }).done(function (data) {
                var option = new Option(_all, '', false, false);
                $('#teacherId').append(option);
                $("#teacherId").select2({
                    data: data
                });
            });
        }
    };

    const search = function () {
        $("#careerId").on("change", function () {
            datatable.ajax.reload();
        });
        $("#teacherId").on("change", function () {
            datatable.ajax.reload();
        });
        $("#course").on("change", function () {
            datatable.ajax.reload();
        });
        $("#section").on("change", function () {
            datatable.ajax.reload();
        });
        $("#termId").on("change", function () {
            datatable.ajax.reload();
        });
    };

    return {
        init: function () {
            select.init();
            search();
            datatable = $(id).DataTable(options);
        }
    };
}();
$(function () {
    InitApp.init();
});
