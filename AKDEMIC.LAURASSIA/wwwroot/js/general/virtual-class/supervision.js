var InitApp = function () {

    let datatable;
    const id = "#virtual-classes";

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
            url: "/web/conference/supervision-clases/listar",
            data: function (data) {
                data.careerId = $("#careerId").val();
                data.teacherId = $("#teacherId").val();
                data.course = $("#course").val();
                data.section = $("#section").val();
                data.state = $("#state").val();

                delete data.serach;
                for (var i = 0; i < data.columns.length; i++) {
                    delete data.columns[i].search;
                    delete data.columns[i].orderable;
                    delete data.columns[i].searchable;
                }
            }
        },
        columns: [
            { data: "career" },
            {
                "mRender": function (data, type, row) {
                    return `${row.courseCode} ${row.courseName}`;
                }
            },
            { data: "section" },
            { data: "teacher" },
            { data: "name" },
            { data: "start" },
            { data: "end" },
            {
                "mRender": function (data, type, row) {
                    switch (row.integration) {
                        case 0: return "Enlace externo";
                        case 1: return "Zoom Meetings";
                        case 2: return "Cisco Webex";
                        case 3: return "Google Meet";
                        case 4: return "BigBlueButton";
                    }
                }
            },
            {
                "mRender": function (data, type, row) {
                    if (row.started)
                        return `<a target="_blank" href="/web/conference/launchclass?s=${row.sectionId}&id=${row.id}" class="fa fa-sign-in" style="cursor: pointer;font-size:18px;margin-right: 5px;"></i></a>`;
                    else
                        return "En espera";
                }
            }
        ],
        "lengthMenu": [[10, 25, 50, 100], [10, 25, 50, 100]]
    };

    const select = {
        init: function () {
            this.careers();
            this.teachers();
            $("#state").select2();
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
        $("#state").on("change", function () {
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
