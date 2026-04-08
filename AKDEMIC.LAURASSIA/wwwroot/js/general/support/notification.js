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
        bFilter: false,
        ajax: {
            url: "/web/support/list",
            data: function (data) {
                data.user = $("#user").val();
                data.role = $("#role").val();
                data.date = $("#date").val();
                data.subject = $("#subject").val();
                data.consultTypeId = $("#consultTypeId").val();
            }
        },
        columns: [
            { data: "subject" },
            { data: "user" },
            { data: "role" },
            { data: "date" },
            { data: "type" },
            {
                data: null,
                render: function (data) {
                    if(data.state == 'ACT')
                        return `<a href="/web/support/response?ct=${data.id}"><i class="fa fa-2x fa-mail-reply" style="font-size:18px;"></i></a>`;
                    else
                        return `<a href="/web/support/response?ct=${data.id}"><i class="fa fa-2x fa-eye" style="font-size:18px;"></i></a>`;
                }
            }
        ],
        "lengthMenu": [[10, 25, 50, 100], [10, 25, 50, 100]]
    };

    const select = {
        init: function () {
            this.role();
            this.date();
            this.consultTypes();
        },
        consultTypes: function () {
            $("#consultTypeId").select2();
            $.ajax({
                url: "/tipos-consulta/get"
            }).done(function (data) {
                var option = new Option(_all, '', false, false);
                $('#consultTypeId').append(option);
                $("#consultTypeId").select2({
                    data: data
                });
            });
        },
        date: function () {
            $("#date").select2();
        },
        role: function () {
            $("#role").select2();
        }
    };

    const search = function () {
        $("#subject").on("change", function () {
            datatable.ajax.reload();
        });
        $("#user").on("change", function () {
            datatable.ajax.reload();
        });
        $("#date").on("change", function () {
            datatable.ajax.reload();
        });
        $("#role").on("change", function () {
            datatable.ajax.reload();
        });
        $("#consultTypeId").on("change", function () {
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
